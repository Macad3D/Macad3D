#include "ManagedPCH.h"

#include "AISX_AnnotationSet.h"

IMPLEMENT_STANDARD_RTTIEXT(AISX_AnnotationOwner, SelectMgr_EntityOwner)
IMPLEMENT_STANDARD_RTTIEXT(AISX_AnnotationSet, AIS_InteractiveObject)

//--------------------------------------------------------------------------------------------------

namespace
{
    // Where the leader of a block of text ends, from its centre: at the middle of the nearest one of the sides
    // facing the point, so the leader never crosses the block. The leader shader does the same.
    // Without a result, the block covers the point.
    bool _LeaderEndAtSide(const gp_XY& thePoint, const gp_XY& theHalfSize, gp_XY& theEnd)
    {
        const bool isBeside = std::abs(thePoint.X()) > theHalfSize.X();
        const bool isAboveOrBelow = std::abs(thePoint.Y()) > theHalfSize.Y();
        if (!isBeside && !isAboveOrBelow)
            return false;

        const gp_XY beside(std::copysign(theHalfSize.X(), thePoint.X()), 0);
        const gp_XY aboveOrBelow(0, std::copysign(theHalfSize.Y(), thePoint.Y()));
        const bool endsBeside = !isAboveOrBelow || (isBeside && (thePoint - beside).Modulus() <= (thePoint - aboveOrBelow).Modulus());
        theEnd = endsBeside ? beside : aboveOrBelow;
        return true;
    }
}

//--------------------------------------------------------------------------------------------------

// The leader of a block of text. Where it ends depends on the view, so its line is found when the mouse is
// tested against it, in the frame of its transform persistence: screen-aligned at the block, one unit is a pixel.
class AISX_SideLeaderSensitive : public Select3D_SensitiveEntity
{
public:
    AISX_SideLeaderSensitive(const Handle(SelectMgr_EntityOwner)& theOwner, const gp_Pnt& thePoint, const gp_Pnt& theAnchor, const gp_XY& theHalfSize)
        : Select3D_SensitiveEntity(theOwner)
        , _Point(thePoint)
        , _Anchor(theAnchor)
        , _HalfSize(theHalfSize)
    {
    }

    Standard_Integer NbSubElements() const override { return 1; }
    Standard_Boolean ToBuildBVH() const override { return Standard_False; }
    gp_Pnt CenterOfGeometry() const override { return gp_Pnt(0, 0, 0); }

    Select3D_BndBox3d BoundingBox() override
    {
        return Select3D_BndBox3d(SelectMgr_Vec3(-_HalfSize.X(), -_HalfSize.Y(), 0), SelectMgr_Vec3(_HalfSize.X(), _HalfSize.Y(), 0));
    }

    Handle(Select3D_SensitiveEntity) GetConnected() override
    {
        Handle(Select3D_SensitiveEntity) copy = new AISX_SideLeaderSensitive(myOwnerId, _Point, _Anchor, _HalfSize);
        copy->SetTransformPersistence(myTrsfPers);
        return copy;
    }

    Standard_Boolean Matches(SelectBasics_SelectingVolumeManager& theMgr, SelectBasics_PickResult& thePickResult) override
    {
        auto manager = dynamic_cast<SelectMgr_SelectingVolumeManager*>(&theMgr);
        if (manager == nullptr || manager->Camera().IsNull() || myTrsfPers.IsNull())
            return false;

        const Handle(Graphic3d_Camera)& camera = manager->Camera();
        Standard_Integer width = 0, height = 0;
        if (!_FindWindowSize(camera, width, height))
            return false;

        const gp_Vec up(camera->Up());
        const gp_Vec direction(camera->Direction());
        const gp_Vec toPoint(_Anchor, _Point);
        const double scale = myTrsfPers->persistentScale(camera, width, height);
        const gp_Pnt point(toPoint.Dot(direction.Crossed(up)) / scale, toPoint.Dot(up) / scale, -toPoint.Dot(direction) / scale);

        gp_XY end;
        return _LeaderEndAtSide(gp_XY(point.X(), point.Y()), _HalfSize, end)
               && theMgr.OverlapsSegment(point, gp_Pnt(end.X(), end.Y(), 0), thePickResult);
    }

private:
    // The transformed volume an entity is tested with has the camera, but asking it for the size of the window crashes.
    bool _FindWindowSize(const Handle(Graphic3d_Camera)& theCamera, Standard_Integer& theWidth, Standard_Integer& theHeight) const
    {
        Handle(AIS_InteractiveObject) object = Handle(AIS_InteractiveObject)::DownCast(myOwnerId->Selectable());
        if (object.IsNull() || object->GetContext().IsNull())
            return false;

        for (V3d_ListOfView::Iterator it(object->GetContext()->CurrentViewer()->DefinedViews()); it.More(); it.Next())
        {
            const Handle(V3d_View)& view = it.Value();
            if (view->Camera() == theCamera && !view->Window().IsNull())
            {
                view->Window()->Size(theWidth, theHeight);
                return theHeight > 0;
            }
        }
        return false;
    }

    gp_Pnt _Point;
    gp_Pnt _Anchor;
    gp_XY _HalfSize;
};

//--------------------------------------------------------------------------------------------------

namespace
{
    // Sizes in pixels at a DPI scale of 1
    const float LineWidth = 1.3f;
    const float SelectedLineWidth = 2.2f;
    const float HoverLineWidth = 1.9f;
    const float ExtensionLineWidth = 1.0f;
    const float DotRadius = 2.8f;
    const float TextHeight = 12.0f;
    const float LabelHeight = 19.0f;
    const float LabelPadding = 7.0f;
    const float UnderlineOffset = 7.0f;
    const float TextRaise = 1.0f;          // Centres the digits, the font's line box sits low

    const uint16_t HiddenLinePattern = 0xF0F0;   // 4 on, 4 off
    const uint16_t BrokenLinePattern = 0xFFC0;   // 10 on, 6 off
    const uint16_t UnderlineDotPattern = 0x9249; // 1 on, 2 off
    const uint16_t OutlinePattern = 0xE739;      // 3 on, 2 off
    const uint16_t ConstructionPattern = 0xFF00; // 8 on, 8 off

    // The dashes of a cross, whose lines are too short for the patterns above: the end of the middle one and the
    // start of the outer one, relative to half the length of a line
    const double CrossDashEnd = 0.3;
    const double CrossDashStart = 0.57;

    const char* FontName = "Segoe UI";
    const char* SymbolFontName = "Segoe UI Symbol";
    const Standard_Utf32Char WarningSymbol = 0x26A0;
    const float SymbolGap = 3.0f;

    // An element covering its own point turns see-through while it is hovered
    const float SeeThroughAlpha = 0.35f;
    const float SeeThroughTextAlpha = 0.8f; // Blocks of text stay readable

    // What the dark halo of strokes without a border adds to their width, both sides together
    const float HaloWidth = 2.6f;

    // Warning triangle of a Broken element, relative to the inset upper right corner of its outline
    const float WarningInset = 1.0f;
    const float WarningTop = 7.0f;
    const float WarningBottom = -5.0f;
    const float WarningHalfWidth = 7.0f;

    //--------------------------------------------------------------------------------------------------

    Handle(Graphic3d_AspectLine3d) _LineAspect(const Quantity_Color& theColor, float theAlpha, float theWidth, uint16_t thePattern, double theDpiScale)
    {
        Handle(Graphic3d_AspectLine3d) aspect = new Graphic3d_AspectLine3d(theColor, Aspect_TOL_SOLID, theWidth);
        aspect->SetInteriorColor(Quantity_ColorRGBA(theColor, theAlpha));
        if (thePattern != 0xFFFF)
        {
            aspect->SetLinePattern(thePattern);
            aspect->SetLineStippleFactor((uint16_t)std::max(1, (int)std::lround(theDpiScale)));
        }
        return aspect;
    }

    //--------------------------------------------------------------------------------------------------

    Handle(Graphic3d_AspectFillArea3d) _FillAspect(const Quantity_Color& theColor, float theAlpha)
    {
        Handle(Graphic3d_AspectFillArea3d) aspect = new Graphic3d_AspectFillArea3d();
        aspect->SetInteriorStyle(Aspect_IS_SOLID);
        aspect->SetShadingModel(Graphic3d_TypeOfShadingModel_Unlit);
        aspect->SetInteriorColor(Quantity_ColorRGBA(theColor, theAlpha));
        aspect->SetFaceCulling(Graphic3d_TypeOfBackfacingModel_DoubleSided);
        aspect->SetDrawEdges(false);
        return aspect;
    }

    //--------------------------------------------------------------------------------------------------

    Handle(Graphic3d_AspectFillArea3d) _BlendedFillAspect(const Quantity_Color& theColor, float theAlpha)
    {
        Handle(Graphic3d_AspectFillArea3d) aspect = _FillAspect(theColor, theAlpha);
        if (theAlpha < 1.0f)
        {
            aspect->SetAlphaMode(Graphic3d_AlphaMode_Blend); // Not found out from the interior colour
        }
        return aspect;
    }

    //--------------------------------------------------------------------------------------------------

    // Rounded rectangle around the origin, in pixels, as an outline from the first to the last point.
    std::vector<gp_Pnt> _RoundedRect(float theWidth, float theHeight, float theZ)
    {
        const int cornerSegments = 6;
        const float radius = theHeight * 0.5f;
        const float halfStraight = std::max(0.0f, theWidth * 0.5f - radius);
        std::vector<gp_Pnt> points;
        // Right half circle from bottom to top, then left half circle from top to bottom
        for (int side = 0; side < 2; side++)
        {
            float centerX = side == 0 ? halfStraight : -halfStraight;
            for (int i = 0; i <= cornerSegments * 2; i++)
            {
                double angle = -(M_PI * 0.5) + side * M_PI + M_PI * i / (cornerSegments * 2);
                points.emplace_back(centerX + radius * cos(angle), radius * sin(angle), theZ);
            }
        }
        return points;
    }
}

//--------------------------------------------------------------------------------------------------

namespace
{
    float _TextWidth(const Handle(Font_FTFont)& theFont, const NCollection_String& theText)
    {
        if (theFont.IsNull() || theText.IsEmpty())
            return 0.0f;

        Font_TextFormatter formatter;
        formatter.SetupAlignment(Graphic3d_HTA_LEFT, Graphic3d_VTA_TOP);
        formatter.Append(theText, *theFont);
        formatter.Format();
        return formatter.ResultWidth();
    }

    //--------------------------------------------------------------------------------------------------

    Handle(Graphic3d_Text) _Text(const NCollection_String& theText, float theHeight, const gp_Pnt& thePosition)
    {
        Handle(Graphic3d_Text) text = new Graphic3d_Text((Standard_ShortReal)theHeight);
        text->SetText(theText);
        text->SetPosition(thePosition);
        text->SetHorizontalAlignment(Graphic3d_HTA_CENTER);
        text->SetVerticalAlignment(Graphic3d_VTA_CENTER);
        return text;
    }
}

//--------------------------------------------------------------------------------------------------

namespace
{
    // Draws lines up to an element without a border. Such an element has no background covering the end of its
    // leader, and where the leader meets its outline depends on the view. So the lines run to the anchor, and
    // the fragments inside of the outline are left out. The vertices carry the anchor as normal and half the
    // size of the element in pixels as texture coordinates. Dashes are made like in the shader of OCCT.
    // The leader of a block of text ends at the middle of a side instead, which depends on the view too. Its
    // vertex at the anchor is moved there. It has a negative width and carries the point as normal.
    Handle(Graphic3d_ShaderProgram) _CreateLeaderProgram()
    {
        const char* vertexShader = R"(
uniform vec4 occViewport;
THE_SHADER_OUT vec2 ScreenSpaceCoord;
THE_SHADER_OUT vec2 ElementCoord;
THE_SHADER_OUT vec2 ElementSize;

vec2 toScreen (in vec4 thePosition)
{
  return (thePosition.xy / thePosition.w * 0.5 + 0.5) * occViewport.zw + occViewport.xy;
}

void main()
{
  mat4 aMatrix = occProjectionMatrix * occWorldViewMatrix * occModelWorldMatrix;
  gl_Position = aMatrix * occVertex;
  vec4 anOther = aMatrix * vec4 (occNormal, 1.0);
  ElementCoord = toScreen (anOther);
  ElementSize = abs (occTexCoord.xy);
  if (occTexCoord.x < 0.0)
  {
    // Like _LeaderEndAtSide
    ElementCoord = toScreen (gl_Position);
    vec2 aPoint = toScreen (anOther) - ElementCoord;
    vec2 aBeside = vec2 (sign (aPoint.x) * ElementSize.x, 0.0);
    vec2 anAbove = vec2 (0.0, sign (aPoint.y) * ElementSize.y);
    bool isBeside = abs (aPoint.x) > ElementSize.x;
    bool isAbove = abs (aPoint.y) > ElementSize.y;
    if (!isBeside && !isAbove)
    {
      gl_Position = anOther;
    }
    else
    {
      bool toBeside = !isAbove || (isBeside && distance (aPoint, aBeside) <= distance (aPoint, anAbove));
      gl_Position.xy += (toBeside ? aBeside : anAbove) * 2.0 / occViewport.zw * gl_Position.w;
    }
  }
  ScreenSpaceCoord = toScreen (gl_Position);
}
)";
        const char* fragmentShader = R"(
uniform int occStipplePattern;
uniform float occStippleFactor;
THE_SHADER_IN vec2 ScreenSpaceCoord;
THE_SHADER_IN vec2 ElementCoord;
THE_SHADER_IN vec2 ElementSize;

void main()
{
  vec2 aDistance = abs (gl_FragCoord.xy - ElementCoord);
  if (aDistance.x < ElementSize.x && aDistance.y < ElementSize.y) discard;

  if (occStipplePattern != 0 && occStipplePattern != 0xFFFF)
  {
    vec2 anAxis = vec2 (0.0, 1.0);
    if (abs (dFdx (ScreenSpaceCoord.x)) - abs (dFdy (ScreenSpaceCoord.y)) > 0.001) anAxis = vec2 (1.0, 0.0);
    uint aBit = uint (floor (dot (gl_FragCoord.xy, anAxis) / occStippleFactor + 0.5)) & 15U;
    if ((uint (occStipplePattern) & (1U << aBit)) == 0U) discard;
  }
  occSetFragColor (occColor);
}
)";
        Handle(Graphic3d_ShaderProgram) program = new Graphic3d_ShaderProgram();
        program->SetId("AISX_AnnotationSet_Leader"); // One for all sets
        program->SetHeader("#version 130"); // The first with unsigned integers, which the dashes need
        program->AttachShader(Graphic3d_ShaderObject::CreateFromSource(Graphic3d_TOS_VERTEX, vertexShader));
        program->AttachShader(Graphic3d_ShaderObject::CreateFromSource(Graphic3d_TOS_FRAGMENT, fragmentShader));
        return program;
    }

    //--------------------------------------------------------------------------------------------------

    // Draws lines lying in a face. Only their depth is moved towards the viewer, by the first texture coordinate
    // in the units of the vertices. So neither the face itself nor its facets, which are in front of the points of
    // a hollow face, cut them, and they stay at their place on the screen.
    Handle(Graphic3d_ShaderProgram) _CreateCrossProgram()
    {
        const char* vertexShader = R"(
void main()
{
  mat4 aMatrix = occWorldViewMatrix * occModelWorldMatrix;
  vec4 aPosition = aMatrix * occVertex;
  gl_Position = occProjectionMatrix * aPosition;
  aPosition.z += occTexCoord.x * length (aMatrix[0].xyz) * aPosition.w;
  vec4 aLifted = occProjectionMatrix * aPosition;
  gl_Position.z = max (aLifted.z / aLifted.w, -1.0) * gl_Position.w; // At most at the near plane, where the model can begin too
}
)";
        const char* fragmentShader = R"(
void main()
{
  occSetFragColor (occColor);
}
)";
        Handle(Graphic3d_ShaderProgram) program = new Graphic3d_ShaderProgram();
        program->SetId("AISX_AnnotationSet_Cross"); // One for all sets
        program->AttachShader(Graphic3d_ShaderObject::CreateFromSource(Graphic3d_TOS_VERTEX, vertexShader));
        program->AttachShader(Graphic3d_ShaderObject::CreateFromSource(Graphic3d_TOS_FRAGMENT, fragmentShader));
        return program;
    }

    //--------------------------------------------------------------------------------------------------

    // Wide lines with round joins and ends, as triangles. Lines of OpenGL have open corners, which shows at
    // the width of a halo or with a large DPI scale.
    Handle(Graphic3d_ArrayOfTriangles) _StrokeTriangles(const std::vector<std::vector<gp_XY>>& theStrokes, double theWidth, double theScale)
    {
        const int discSegments = 8;
        const double smoothCosine = 0.86; // Up to about 30 degrees the gap between two lines is not visible
        const double radius = theWidth * 0.5;

        int pointCount = 0;
        for (const auto& stroke : theStrokes)
        {
            pointCount += (int)stroke.size();
        }
        Handle(Graphic3d_ArrayOfTriangles) triangles = new Graphic3d_ArrayOfTriangles(pointCount * (4 + discSegments), pointCount * (6 + (discSegments - 2) * 3));

        auto addDisc = [&](const gp_XY& theCenter)
        {
            const int first = triangles->VertexNumber() + 1;
            for (int i = 0; i < discSegments; i++)
            {
                const double angle = 2.0 * M_PI * i / discSegments;
                triangles->AddVertex(gp_Pnt(theCenter.X() + radius * cos(angle), theCenter.Y() + radius * sin(angle), 0));
            }
            for (int i = 1; i < discSegments - 1; i++)
            {
                triangles->AddEdges(first, first + i, first + i + 1);
            }
        };

        for (const auto& stroke : theStrokes)
        {
            gp_XY previousDirection(0, 0); // So the start gets a round end
            for (size_t i = 1; i < stroke.size(); i++)
            {
                const gp_XY start = stroke[i - 1] * theScale, end = stroke[i] * theScale;
                gp_XY direction = end - start;
                if (direction.Modulus() < Precision::Confusion())
                    continue;

                direction.Normalize();
                if (direction.Dot(previousDirection) < smoothCosine)
                {
                    addDisc(start);
                }
                previousDirection = direction;

                const gp_XY side(-direction.Y() * radius, direction.X() * radius);
                const int first = triangles->VertexNumber() + 1;
                for (const gp_XY& corner : {start - side, end - side, end + side, start + side})
                {
                    triangles->AddVertex(gp_Pnt(corner.X(), corner.Y(), 0));
                }
                triangles->AddEdges(first, first + 1, first + 2);
                triangles->AddEdges(first, first + 2, first + 3);
            }
            if (!stroke.empty())
            {
                addDisc(stroke.back() * theScale);
            }
        }
        return triangles;
    }

    //--------------------------------------------------------------------------------------------------

    // A wide line along a closed and convex outline, as triangles. The neighbours share their corners where the outline
    // is smooth; sharp corners are round. Lines of OpenGL would leave a notch where their direction passes 45 degrees.
    Handle(Graphic3d_ArrayOfTriangles) _OutlineTriangles(const std::vector<gp_XY>& theOutline, double theWidth, double theScale)
    {
        const int arcSegments = 4;
        const double smoothCosine = 0.86;
        const double radius = theWidth * 0.5;
        const int count = (int)theOutline.size();

        // To the outside, whichever way the outline runs
        double area = 0;
        for (int i = 0; i < count; i++)
        {
            area += theOutline[i].Crossed(theOutline[(i + 1) % count]);
        }
        const double sense = area < 0 ? -1.0 : 1.0;
        auto normalOf = [&](int theIndex)
        {
            const gp_XY direction = (theOutline[(theIndex + 1) % count] - theOutline[theIndex % count]).Normalized();
            return gp_XY(direction.Y() * sense, -direction.X() * sense);
        };

        // Pairs of an inner and an outer point around the outline
        std::vector<gp_XY> points;
        for (int i = 0; i < count; i++)
        {
            const gp_XY corner = theOutline[i] * theScale;
            const gp_XY before = normalOf(i + count - 1), after = normalOf(i);
            const gp_XY middle = (before + after).Normalized();
            const gp_XY miter = middle * (radius / middle.Dot(after));
            if (before.Dot(after) >= smoothCosine)
            {
                points.push_back(corner - miter);
                points.push_back(corner + miter);
                continue;
            }

            const double angle = atan2(before.Crossed(after), before.Dot(after));
            for (int j = 0; j <= arcSegments; j++)
            {
                const double turn = angle * j / arcSegments;
                points.push_back(corner - miter);
                points.push_back(corner + gp_XY(before.X() * cos(turn) - before.Y() * sin(turn), before.X() * sin(turn) + before.Y() * cos(turn)) * radius);
            }
        }

        const int pointCount = (int)points.size();
        Handle(Graphic3d_ArrayOfTriangles) triangles = new Graphic3d_ArrayOfTriangles(pointCount, pointCount * 3);
        for (const auto& point : points)
        {
            triangles->AddVertex(gp_Pnt(point.X(), point.Y(), 0));
        }
        for (int i = 0; i < pointCount; i += 2)
        {
            const int inner = i + 1, outer = i + 2, nextInner = (i + 2) % pointCount + 1, nextOuter = nextInner + 1;
            triangles->AddEdges(inner, outer, nextOuter);
            triangles->AddEdges(inner, nextOuter, nextInner);
        }
        return triangles;
    }
}

//--------------------------------------------------------------------------------------------------

// A child of the set drawing one of its passes on another layer.
class AISX_AnnotationSetPass : public AIS_InteractiveObject
{
public:
    AISX_AnnotationSetPass(AISX_AnnotationSet::Pass thePass, Graphic3d_ZLayerId theLayer)
        : _Pass(thePass)
    {
        SetZLayer(theLayer);
        SetAutoHilight(false);

        // Never culled, like the parent: The culling takes the pixels of the screen-sized parts for coordinates in the
        // world, and hides them if the origin is out of view. Only presentations with a text are safe from that.
        SetMutable(true);
    }

    void Recompute()
    {
        UpdatePresentations();
    }

    void Compute(const Handle(PrsMgr_PresentationManager)&, const Handle(Prs3d_Presentation)& thePrs, const Standard_Integer theMode) override
    {
        auto parent = dynamic_cast<AISX_AnnotationSet*>(Parent());
        if (parent != nullptr && theMode == 0)
        {
            parent->_ComputePass(thePrs, _Pass);
        }
    }

    void ComputeSelection(const Handle(SelectMgr_Selection)&, const Standard_Integer) override
    {
        // Not selectable, the parent holds the owners
    }

    Standard_Boolean AcceptDisplayMode(const Standard_Integer theMode) const override
    {
        return theMode == 0;
    }

    // Highlighting is drawn by the parent
    void HilightOwnerWithColor(const Handle(PrsMgr_PresentationManager)&, const Handle(Prs3d_Drawer)&,
                               const Handle(SelectMgr_EntityOwner)&) override {}
    void HilightSelected(const Handle(PrsMgr_PresentationManager)&, const SelectMgr_SequenceOfOwner&) override {}

private:
    AISX_AnnotationSet::Pass _Pass;
};

//--------------------------------------------------------------------------------------------------

AISX_AnnotationSet::AISX_AnnotationSet()
    : _ElementZLayer(Graphic3d_ZLayerId_Topmost)
    , _SelectionColor(1.0, 0.945, 0.463, Quantity_TOC_sRGB)
    , _BrokenColor(1.0, 0.322, 0.322, Quantity_TOC_sRGB)
    , _TextColor(0.082, 0.090, 0.106, Quantity_TOC_sRGB)
    , _IsItalic(false)
    , _DpiScale(1.0)
    , _FocusedIndex(-1)
    , _IsSetSelected(false)
{
    myDrawer->SetColor(Quantity_Color(1.0, 0.655, 0.149, Quantity_TOC_sRGB));
    SetAutoHilight(false);
    SetZLayer(Graphic3d_ZLayerId_Topmost);
    SetMutable(true);

    _SolidPass = new AISX_AnnotationSetPass(Pass::Solid, Graphic3d_ZLayerId_Top);
    AddChild(_SolidPass);
    for (Pass pass : {Pass::Elements, Pass::SelectedElements, Pass::HoveredElements})
    {
        _ElementPasses.push_back(new AISX_AnnotationSetPass(pass, _ElementZLayer));
        AddChild(_ElementPasses.back());
    }
}

//--------------------------------------------------------------------------------------------------

void AISX_AnnotationSet::ClearAnnotations()
{
    _Annotations.clear();
    _Invalidate();
}

//--------------------------------------------------------------------------------------------------

int AISX_AnnotationSet::AddAnnotation()
{
    // Keep the selection while the annotations are rebuilt
    size_t index = _Annotations.size();
    _Annotations.emplace_back();
    _Annotations.back().IsSelected = index < _SelectedFlags.size() && _SelectedFlags[index];
    _Invalidate();
    return (int)_Annotations.size() - 1;
}

//--------------------------------------------------------------------------------------------------

void AISX_AnnotationSet::AddSegment(int theIndex, const gp_Pnt& theStart, const gp_Pnt& theEnd, LineKind theKind)
{
    Standard_OutOfRange_Raise_if(theIndex < 0 || theIndex >= AnnotationCount(), "AISX_AnnotationSet::AddSegment");
    _Annotations[theIndex].Segments.push_back({theStart, theEnd, theKind});
    _Invalidate();
}

//--------------------------------------------------------------------------------------------------

void AISX_AnnotationSet::AddDot(int theIndex, const gp_Pnt& thePoint)
{
    Standard_OutOfRange_Raise_if(theIndex < 0 || theIndex >= AnnotationCount(), "AISX_AnnotationSet::AddDot");
    _Annotations[theIndex].Dots.push_back(thePoint);
    _Invalidate();
}

//--------------------------------------------------------------------------------------------------

void AISX_AnnotationSet::AddPolyline(int theIndex, const std::vector<gp_Pnt>& thePoints, LineKind theKind)
{
    Standard_OutOfRange_Raise_if(theIndex < 0 || theIndex >= AnnotationCount(), "AISX_AnnotationSet::AddPolyline");
    if (thePoints.size() < 2)
        return;
    _Annotations[theIndex].Polylines.push_back({thePoints, theKind});
    _Invalidate();
}

//--------------------------------------------------------------------------------------------------

void AISX_AnnotationSet::SetLabel(int theIndex, const gp_Pnt& theAnchor, const TCollection_ExtendedString& theText, bool theIsOriginalSize, bool theIsOverridden)
{
    Standard_OutOfRange_Raise_if(theIndex < 0 || theIndex >= AnnotationCount(), "AISX_AnnotationSet::SetLabel");
    auto& annotation = _Annotations[theIndex];
    annotation.LabelAnchor = theAnchor;
    annotation.LabelText = NCollection_String(theText.ToExtString());
    annotation.IsOriginalSize = theIsOriginalSize;
    annotation.IsOverridden = theIsOverridden;
    _Invalidate();
}

//--------------------------------------------------------------------------------------------------

void AISX_AnnotationSet::SetBroken(int theIndex, bool theIsBroken)
{
    Standard_OutOfRange_Raise_if(theIndex < 0 || theIndex >= AnnotationCount(), "AISX_AnnotationSet::SetBroken");
    _Annotations[theIndex].IsBroken = theIsBroken;
    _Invalidate();
}

//--------------------------------------------------------------------------------------------------

void AISX_AnnotationSet::SetWarning(int theIndex, bool theHasWarning)
{
    Standard_OutOfRange_Raise_if(theIndex < 0 || theIndex >= AnnotationCount(), "AISX_AnnotationSet::SetWarning");
    _Annotations[theIndex].HasWarning = theHasWarning;
    _Invalidate();
}

//--------------------------------------------------------------------------------------------------

void AISX_AnnotationSet::SetLabelSymbol(int theIndex, const TCollection_ExtendedString& theSymbol)
{
    Standard_OutOfRange_Raise_if(theIndex < 0 || theIndex >= AnnotationCount(), "AISX_AnnotationSet::SetLabelSymbol");
    _Annotations[theIndex].LabelSymbol = NCollection_String(theSymbol.ToExtString());
    _Invalidate();
}

//--------------------------------------------------------------------------------------------------

void AISX_AnnotationSet::SetElement(int theIndex, const gp_Pnt& theAnchor, const TCollection_ExtendedString& theText, const std::vector<gp_XY>& theOutline)
{
    Standard_OutOfRange_Raise_if(theIndex < 0 || theIndex >= AnnotationCount(), "AISX_AnnotationSet::SetElement");
    if (theOutline.size() < 3)
        return;

    auto& annotation = _Annotations[theIndex];
    annotation.LabelAnchor = theAnchor;
    annotation.LabelText = NCollection_String(theText.ToExtString());
    annotation.ElementOutline = theOutline;
    annotation.HasBorder = true;
    _Invalidate();
}

//--------------------------------------------------------------------------------------------------

void AISX_AnnotationSet::SetElement(int theIndex, const gp_Pnt& theAnchor, const std::vector<std::vector<gp_XY>>& theStrokes, const std::vector<gp_XY>& theOutline, bool theHasBorder)
{
    Standard_OutOfRange_Raise_if(theIndex < 0 || theIndex >= AnnotationCount(), "AISX_AnnotationSet::SetElement");
    if (theOutline.size() < 3)
        return;

    auto& annotation = _Annotations[theIndex];
    annotation.LabelAnchor = theAnchor;
    annotation.ElementStrokes = theStrokes;
    annotation.ElementOutline = theOutline;
    annotation.HasBorder = theHasBorder;
    _Invalidate();
}

//--------------------------------------------------------------------------------------------------

void AISX_AnnotationSet::SetTextElement(int theIndex, const gp_Pnt& theAnchor, const std::vector<TCollection_ExtendedString>& theLines, double theLineHeight,
                                        const std::vector<gp_XY>& theOutline, bool theHasBorder)
{
    Standard_OutOfRange_Raise_if(theIndex < 0 || theIndex >= AnnotationCount(), "AISX_AnnotationSet::SetTextElement");
    if (theOutline.size() < 3)
        return;

    auto& annotation = _Annotations[theIndex];
    annotation.LabelAnchor = theAnchor;
    annotation.ElementLines.clear();
    for (const auto& line : theLines)
    {
        annotation.ElementLines.emplace_back(line.ToExtString());
    }
    annotation.ElementLineHeight = theLineHeight;
    annotation.ElementOutline = theOutline;
    annotation.HasBorder = theHasBorder;
    annotation.IsLeaderToSide = true;
    _Invalidate();
}

//--------------------------------------------------------------------------------------------------

void AISX_AnnotationSet::SetCross(int theIndex, const gp_Pnt& thePoint, const gp_Dir& theFirst, const gp_Dir& theSecond, double theSize)
{
    Standard_OutOfRange_Raise_if(theIndex < 0 || theIndex >= AnnotationCount(), "AISX_AnnotationSet::SetCross");
    auto& annotation = _Annotations[theIndex];
    annotation.LabelAnchor = thePoint;
    annotation.CrossSize = theSize;
    annotation.CrossFirst = theFirst;
    annotation.CrossSecond = theSecond;
    annotation.IsCrossInFace = true;
    _Invalidate();
}

//--------------------------------------------------------------------------------------------------

void AISX_AnnotationSet::SetCross(int theIndex, const gp_Pnt& thePoint, double theSize)
{
    SetCross(theIndex, thePoint, gp::DX(), gp::DY(), theSize);
    _Annotations[theIndex].IsCrossInFace = false;
}

//--------------------------------------------------------------------------------------------------

float AISX_AnnotationSet::ElementTextWidth(const TCollection_ExtendedString& theText)
{
    _EnsureFont();
    const NCollection_String text(theText.ToExtString());
    return _Font.IsNull() ? text.Length() * TextHeight * 0.6f : (float)(_TextWidth(_Font, text) / _DpiScale);
}

//--------------------------------------------------------------------------------------------------

void AISX_AnnotationSet::SetColor(const Quantity_Color& theColor)
{
    __super::SetColor(theColor);
    myDrawer->SetColor(theColor);
    SetToUpdate();
    _SetPassesToUpdate();
}

//--------------------------------------------------------------------------------------------------

void AISX_AnnotationSet::SetZLayer(const Graphic3d_ZLayerId theLayerId)
{
    __super::SetZLayer(theLayerId);

    // The solid pass must stay depth-tested against the model, and the elements above both
    if (!_SolidPass.IsNull())
    {
        _SolidPass->SetZLayer(Graphic3d_ZLayerId_Top);
    }
    for (const auto& pass : _ElementPasses)
    {
        pass->SetZLayer(_ElementZLayer);
    }
}

//--------------------------------------------------------------------------------------------------

void AISX_AnnotationSet::SetElementZLayer(const Graphic3d_ZLayerId theLayerId)
{
    _ElementZLayer = theLayerId;
    for (const auto& pass : _ElementPasses)
    {
        pass->SetZLayer(theLayerId);
    }
}

//--------------------------------------------------------------------------------------------------

void AISX_AnnotationSet::SetSelectionColor(const Quantity_Color& theColor)
{
    _SelectionColor = theColor;
    SetToUpdate();
    _SetPassesToUpdate();
}

//--------------------------------------------------------------------------------------------------

void AISX_AnnotationSet::SetBrokenColor(const Quantity_Color& theColor)
{
    _BrokenColor = theColor;
    SetToUpdate();
    _SetPassesToUpdate();
}

//--------------------------------------------------------------------------------------------------

void AISX_AnnotationSet::SetTextColor(const Quantity_Color& theColor)
{
    _TextColor = theColor;
    SetToUpdate();
    _SetPassesToUpdate();
}

//--------------------------------------------------------------------------------------------------

void AISX_AnnotationSet::SetItalic(bool theIsItalic)
{
    _IsItalic = theIsItalic;
    _Font.Nullify();
    _SymbolFont.Nullify();
    _Invalidate();
}

//--------------------------------------------------------------------------------------------------

void AISX_AnnotationSet::SetDpiScale(double theScale)
{
    _DpiScale = theScale > 0 ? theScale : 1.0;
    _Font.Nullify();
    _SymbolFont.Nullify();
    _Invalidate();
}

//--------------------------------------------------------------------------------------------------

int AISX_AnnotationSet::GetAnnotationIndex(const Handle(SelectMgr_EntityOwner)& theOwner)
{
    Handle(AISX_AnnotationOwner) owner = Handle(AISX_AnnotationOwner)::DownCast(theOwner);
    return owner.IsNull() ? -1 : owner->Index();
}

//--------------------------------------------------------------------------------------------------

void AISX_AnnotationSet::_SetPassesToUpdate()
{
    _SolidPass->SetToUpdate();
    for (const auto& pass : _ElementPasses)
    {
        pass->SetToUpdate();
    }
}

//--------------------------------------------------------------------------------------------------

void AISX_AnnotationSet::_Invalidate()
{
    SetToUpdate();
    _SetPassesToUpdate();
    UpdateSelection();
}

//--------------------------------------------------------------------------------------------------

void AISX_AnnotationSet::_Recompute()
{
    SetToUpdate();
    _SetPassesToUpdate();
    UpdatePresentations();
}

//--------------------------------------------------------------------------------------------------

#pragma region Presentation

void AISX_AnnotationSet::Compute(const Handle(PrsMgr_PresentationManager)&, const Handle(Prs3d_Presentation)& thePrs, const Standard_Integer theMode)
{
    if (theMode != 0)
        return;

    _ComputePass(thePrs, Pass::Hidden);

    // The other passes draw the same data, keep them in step
    static_cast<AISX_AnnotationSetPass*>(_SolidPass.get())->Recompute();
    for (const auto& pass : _ElementPasses)
    {
        static_cast<AISX_AnnotationSetPass*>(pass.get())->Recompute();
    }
}

//--------------------------------------------------------------------------------------------------

void AISX_AnnotationSet::_ComputePass(const Handle(Prs3d_Presentation)& thePrs, Pass thePass)
{
    if (thePass == Pass::Elements || thePass == Pass::SelectedElements || thePass == Pass::HoveredElements)
    {
        // In the order of the set, the selected ones on top. A set with a selected one is above the other sets, and
        // the hovered ones are above all. The priority of a presentation never changes: this would move it behind the
        // others of the same priority. Instead, the elements move to another presentation.
        thePrs->SetDisplayPriority(thePass == Pass::HoveredElements ? Graphic3d_DisplayPriority_Above2
                                   : thePass == Pass::SelectedElements ? Graphic3d_DisplayPriority_Above1 : Graphic3d_DisplayPriority_Normal);
        const bool hasSelected = std::any_of(_Annotations.begin(), _Annotations.end(), [](const Annotation& theItem) { return theItem.IsSelected; });
        for (bool selected : {false, true})
        {
            for (const auto& annotation : _Annotations)
            {
                const Pass pass = annotation.IsHovered ? Pass::HoveredElements : hasSelected ? Pass::SelectedElements : Pass::Elements;
                if (annotation.IsSelected != selected || annotation.ElementOutline.empty() || pass != thePass)
                    continue;
                const bool isHover = annotation.IsSeeThrough && !selected;
                _ComputeElement(thePrs, annotation, isHover ? _HoverColor : _ColorOf(annotation),
                                selected ? SelectedLineWidth : isHover ? HoverLineWidth : LineWidth, annotation.IsSeeThrough);
            }
        }
        return;
    }

    for (const auto& annotation : _Annotations)
    {
        _ComputeAnnotation(thePrs, annotation, thePass == Pass::Solid, nullptr);
        if (!annotation.LabelText.IsEmpty() && annotation.ElementOutline.empty())
        {
            _ComputeLabel(thePrs, annotation, _ColorOf(annotation));
        }
        else if (thePass == Pass::Hidden && !annotation.ElementOutline.empty())
        {
            // The selector tests the mouse against the box of this presentation first, so it must have room
            // for the elements, although a child draws them
            const Graphic3d_BndBox3d box = _ScreenBox(annotation);
            Handle(Graphic3d_Group) group = thePrs->NewGroup();
            group->SetTransformPersistence(_ScreenPers(annotation.LabelAnchor));
            group->SetMinMaxValues(box.CornerMin().x(), box.CornerMin().y(), 0, box.CornerMax().x(), box.CornerMax().y(), 0);
        }
    }
}

//--------------------------------------------------------------------------------------------------

void AISX_AnnotationSet::_ComputeAnnotation(const Handle(Prs3d_Presentation)& thePrs, const Annotation& theAnnotation, bool theIsSolidPass, const Quantity_Color* theHoverColor)
{
    const bool isHover = theHoverColor != nullptr;
    const Quantity_Color color = isHover ? *theHoverColor : _ColorOf(theAnnotation);
    uint16_t pattern = 0xFFFF;
    if (!theIsSolidPass)
        pattern = HiddenLinePattern;
    else if (theAnnotation.IsBroken && !isHover)
        pattern = BrokenLinePattern;

    float lineWidth = theAnnotation.IsSelected ? SelectedLineWidth : isHover ? HoverLineWidth : LineWidth;
    float extensionWidth = isHover ? HoverLineWidth : ExtensionLineWidth;

    // Without a background the element does not cover the end of its leader and the dot at its point
    const bool isOpenElement = !theAnnotation.ElementOutline.empty() && !theAnnotation.HasBorder;
    const bool isLeaderToSide = theAnnotation.IsLeaderToSide;
    const bool useLeaderProgram = isOpenElement || isLeaderToSide;
    const gp_XY elementSize = _ElementHalfSize(theAnnotation);

    // Lines in three groups: extension lines thin, construction lines thin and dashed, the others wide
    for (int group = 0; group < 3; group++)
    {
        auto inGroup = [group](LineKind theKind)
        {
            switch (group)
            {
                case 0: return theKind == Extension;
                case 1: return theKind == Construction;
                default: return theKind == Dimension || theKind == Leader;
            }
        };

        int segmentCount = 0;
        for (const auto& segment : theAnnotation.Segments)
        {
            if (inGroup(segment.Kind))
                segmentCount++;
        }
        int polylineCount = 0, polylineVertices = 0;
        for (const auto& polyline : theAnnotation.Polylines)
        {
            if (inGroup(polyline.Kind))
            {
                polylineCount++;
                polylineVertices += (int)polyline.Points.size();
            }
        }
        if (segmentCount == 0 && polylineCount == 0)
            continue;

        const float width = group == 2 ? lineWidth : extensionWidth;
        uint16_t groupPattern = pattern;
        if (group == 1 && pattern == 0xFFFF)
            groupPattern = ConstructionPattern;
        Handle(Graphic3d_AspectLine3d) aspect = _LineAspect(color, 1.0f, (float)(width * _DpiScale), groupPattern, _DpiScale);

        if (segmentCount > 0)
        {
            Handle(Graphic3d_ArrayOfSegments) segments = new Graphic3d_ArrayOfSegments(segmentCount * 2, 0,
                useLeaderProgram ? Graphic3d_ArrayFlags_VertexNormal | Graphic3d_ArrayFlags_VertexTexel : Graphic3d_ArrayFlags_None);
            for (const auto& segment : theAnnotation.Segments)
            {
                if (!inGroup(segment.Kind))
                    continue;
                for (bool isEnd : {false, true})
                {
                    const int vertex = segments->AddVertex(isEnd ? segment.End : segment.Start);
                    if (useLeaderProgram)
                    {
                        const bool movesToSide = isLeaderToSide && isEnd;
                        const gp_Pnt& other = movesToSide ? segment.Start : theAnnotation.LabelAnchor;
                        segments->SetVertexNormal(vertex, other.X(), other.Y(), other.Z());
                        segments->SetVertexTexel(vertex, movesToSide ? -elementSize.X() : elementSize.X(), elementSize.Y());
                    }
                }
            }
            if (useLeaderProgram)
            {
                static const Handle(Graphic3d_ShaderProgram) leaderProgram = _CreateLeaderProgram();
                aspect->SetShaderProgram(leaderProgram);
            }

            Handle(Graphic3d_Group) prsGroup = thePrs->NewGroup();
            prsGroup->SetGroupPrimitivesAspect(aspect);
            prsGroup->AddPrimitiveArray(segments);
        }

        if (polylineCount > 0)
        {
            // One strip per polyline, so the dash pattern runs on along it
            Handle(Graphic3d_ArrayOfPolylines) polylines = new Graphic3d_ArrayOfPolylines(polylineVertices, polylineCount);
            for (const auto& polyline : theAnnotation.Polylines)
            {
                if (!inGroup(polyline.Kind))
                    continue;
                polylines->AddBound((int)polyline.Points.size());
                for (const auto& point : polyline.Points)
                {
                    polylines->AddVertex(point);
                }
            }

            Handle(Graphic3d_Group) prsGroup = thePrs->NewGroup();
            prsGroup->SetGroupPrimitivesAspect(aspect);
            prsGroup->AddPrimitiveArray(polylines);
        }
    }

    if (theAnnotation.CrossSize > 0)
    {
        _ComputeCross(thePrs, theAnnotation, color, lineWidth, pattern != 0xFFFF);
    }

    if (isHover)
        return;

    // Dots, as screen-sized discs
    const float radius = (float)(DotRadius * _DpiScale);
    for (const auto& dot : theAnnotation.Dots)
    {
        if (isOpenElement && dot.Distance(theAnnotation.LabelAnchor) < Precision::Confusion())
            continue; // The element covers its point

        _ComputeDisc(thePrs, dot, radius, color);
    }
}

//--------------------------------------------------------------------------------------------------

void AISX_AnnotationSet::_ComputeCross(const Handle(Prs3d_Presentation)& thePrs, const Annotation& theAnnotation, const Quantity_Color& theColor, float theLineWidth, bool theIsDashed)
{
    // Towards the viewer by half its size, like the dots and labels
    const double lift = theAnnotation.CrossSize * 0.5 * _DpiScale;
    const std::vector<gp_Pnt> points = _CrossLines(theAnnotation, theIsDashed);
    Handle(Graphic3d_ArrayOfSegments) segments = new Graphic3d_ArrayOfSegments((int)points.size(), 0, Graphic3d_ArrayFlags_VertexTexel);
    for (const gp_Pnt& point : points)
    {
        segments->SetVertexTexel(segments->AddVertex(point), lift, 0);
    }

    static const Handle(Graphic3d_ShaderProgram) crossProgram = _CreateCrossProgram();
    Handle(Graphic3d_AspectLine3d) aspect = _LineAspect(theColor, 1.0f, (float)(theLineWidth * _DpiScale), 0xFFFF, _DpiScale);
    aspect->SetShaderProgram(crossProgram);

    Handle(Graphic3d_Group) group = thePrs->NewGroup();
    group->SetTransformPersistence(_CrossPers(theAnnotation));
    group->SetGroupPrimitivesAspect(aspect);
    group->AddPrimitiveArray(segments);
}

//--------------------------------------------------------------------------------------------------

void AISX_AnnotationSet::_ComputeDisc(const Handle(Prs3d_Presentation)& thePrs, const gp_Pnt& thePoint, float theRadius, const Quantity_Color& theColor)
{
    const int discSegments = 12;
    Handle(Graphic3d_ArrayOfTriangles) disc = new Graphic3d_ArrayOfTriangles(discSegments + 1, discSegments * 3);
    // Towards the viewer by its radius, like the labels
    disc->AddVertex(gp_Pnt(0, 0, theRadius));
    for (int i = 0; i < discSegments; i++)
    {
        double angle = 2.0 * M_PI * i / discSegments;
        disc->AddVertex(gp_Pnt(theRadius * cos(angle), theRadius * sin(angle), theRadius));
    }
    for (int i = 0; i < discSegments; i++)
    {
        disc->AddEdges(1, 2 + i, 2 + (i + 1) % discSegments);
    }

    Handle(Graphic3d_Group) group = thePrs->NewGroup();
    group->SetTransformPersistence(_ScreenPers(thePoint));
    group->SetGroupPrimitivesAspect(_FillAspect(theColor, 1.0f));
    group->AddPrimitiveArray(disc);
}

//--------------------------------------------------------------------------------------------------

void AISX_AnnotationSet::_ComputeElement(const Handle(Prs3d_Presentation)& thePrs, const Annotation& theAnnotation, const Quantity_Color& theColor, float theLineWidth, bool theIsSeeThrough)
{
    // Drawn in a screen-aligned frame at its anchor, one unit is one pixel. The layer has no depth test,
    // so what is added later is on top.
    const Handle(Graphic3d_TransformPers) pers = _ScreenPers(theAnnotation.LabelAnchor);
    const float alpha = theIsSeeThrough ? SeeThroughAlpha : 1.0f;
    const float textAlpha = theIsSeeThrough ? SeeThroughTextAlpha : 1.0f;

    if (theAnnotation.HasBorder)
    {
        _ComputeElementBorder(thePrs, theAnnotation, theColor, alpha, theLineWidth);
        _ComputeStrokes(thePrs, theAnnotation, _TextColor, alpha, theLineWidth);
        _ComputeElementText(thePrs, theAnnotation, _TextColor, textAlpha, 0);
    }
    else
    {
        _ComputeStrokes(thePrs, theAnnotation, _TextColor, alpha, theLineWidth + HaloWidth);
        _ComputeStrokes(thePrs, theAnnotation, theColor, alpha, theLineWidth);
        // The copies of the halo cover each other, so they add up to more than the opacity of one
        _ComputeElementText(thePrs, theAnnotation, _TextColor, alpha, std::max(1, (int)std::lround(HaloWidth * 0.5 * _DpiScale)));
        _ComputeElementText(thePrs, theAnnotation, theColor, textAlpha, 0);
    }

    if (!theAnnotation.LabelText.IsEmpty())
    {
        Handle(Graphic3d_AspectText3d) textAspect = new Graphic3d_AspectText3d();
        textAspect->SetColor(Quantity_ColorRGBA(_TextColor, alpha));
        textAspect->SetFont(FontName);
        textAspect->SetTextFontAspect(_FontAspect());
        Handle(Graphic3d_Group) textGroup = thePrs->NewGroup();
        textGroup->SetTransformPersistence(pers);
        textGroup->SetGroupPrimitivesAspect(textAspect);
        textGroup->AddText(_Text(theAnnotation.LabelText, (float)(TextHeight * _DpiScale), gp_Pnt(0, TextRaise * _DpiScale, 0)));
    }

    if (theAnnotation.IsBroken)
    {
        _ComputeElementWarning(thePrs, theAnnotation, alpha);
    }

    // The point below the element
    if (theIsSeeThrough)
    {
        for (const auto& dot : theAnnotation.Dots)
        {
            _ComputeDisc(thePrs, dot, (float)((DotRadius + 1.0f) * _DpiScale), _TextColor);
            _ComputeDisc(thePrs, dot, (float)(DotRadius * _DpiScale), Quantity_NOC_WHITE);
        }
    }
}

//--------------------------------------------------------------------------------------------------

// The filled outline of an element.
void AISX_AnnotationSet::_ComputeElementBorder(const Handle(Prs3d_Presentation)& thePrs, const Annotation& theAnnotation, const Quantity_Color& theColor, float theAlpha, float theLineWidth)
{
    const Handle(Graphic3d_TransformPers) pers = _ScreenPers(theAnnotation.LabelAnchor);
    const int count = (int)theAnnotation.ElementOutline.size();

    Handle(Graphic3d_ArrayOfTriangles) fill = new Graphic3d_ArrayOfTriangles(count + 1, count * 3);
    fill->AddVertex(gp_Pnt(0, 0, 0));
    for (const auto& point : theAnnotation.ElementOutline)
    {
        fill->AddVertex(gp_Pnt(point.X() * _DpiScale, point.Y() * _DpiScale, 0));
    }
    for (int i = 0; i < count; i++)
    {
        fill->AddEdges(1, 2 + i, 2 + (i + 1) % count);
    }
    Handle(Graphic3d_Group) fillGroup = thePrs->NewGroup();
    fillGroup->SetTransformPersistence(pers);
    fillGroup->SetGroupPrimitivesAspect(_BlendedFillAspect(theColor, theAlpha));
    fillGroup->AddPrimitiveArray(fill);

    // Outline in the same colour, it makes the element larger when hovered or selected. Always opaque.
    if (!theAnnotation.IsBroken)
    {
        Handle(Graphic3d_Group) borderGroup = thePrs->NewGroup();
        borderGroup->SetTransformPersistence(pers);
        borderGroup->SetGroupPrimitivesAspect(_FillAspect(theColor, 1.0f));
        borderGroup->AddPrimitiveArray(_OutlineTriangles(theAnnotation.ElementOutline, theLineWidth * _DpiScale, _DpiScale));
        return;
    }

    // Broken: dashed white
    Handle(Graphic3d_ArrayOfPolylines) outline = new Graphic3d_ArrayOfPolylines(count + 1);
    for (int i = 0; i <= count; i++)
    {
        const auto& point = theAnnotation.ElementOutline[i % count];
        outline->AddVertex(gp_Pnt(point.X() * _DpiScale, point.Y() * _DpiScale, 0));
    }
    Handle(Graphic3d_Group) outlineGroup = thePrs->NewGroup();
    outlineGroup->SetTransformPersistence(pers);
    outlineGroup->SetGroupPrimitivesAspect(_LineAspect(Quantity_NOC_WHITE, theAlpha, (float)(theLineWidth * _DpiScale), OutlinePattern, _DpiScale));
    outlineGroup->AddPrimitiveArray(outline);
}

//--------------------------------------------------------------------------------------------------

// All strokes of an element in one primitive array.
void AISX_AnnotationSet::_ComputeStrokes(const Handle(Prs3d_Presentation)& thePrs, const Annotation& theAnnotation, const Quantity_Color& theColor, float theAlpha, float theLineWidth)
{
    if (theAnnotation.ElementStrokes.empty())
        return;

    Handle(Graphic3d_Group) group = thePrs->NewGroup();
    group->SetTransformPersistence(_ScreenPers(theAnnotation.LabelAnchor));
    group->SetGroupPrimitivesAspect(_BlendedFillAspect(theColor, theAlpha));
    group->AddPrimitiveArray(_StrokeTriangles(theAnnotation.ElementStrokes, theLineWidth * _DpiScale, _DpiScale));
}

//--------------------------------------------------------------------------------------------------

// The lines of a block of text. A halo is made of copies moved by its width in pixels to all sides.
void AISX_AnnotationSet::_ComputeElementText(const Handle(Prs3d_Presentation)& thePrs, const Annotation& theAnnotation, const Quantity_Color& theColor, float theAlpha, int theHaloWidth)
{
    if (theAnnotation.ElementLines.empty())
        return;

    _EnsureFont();
    float width = 0;
    for (const auto& line : theAnnotation.ElementLines)
    {
        width = std::max(width, _TextWidth(_Font, line));
    }

    Handle(Graphic3d_AspectText3d) aspect = new Graphic3d_AspectText3d();
    aspect->SetColor(Quantity_ColorRGBA(theColor, theAlpha));
    aspect->SetFont(FontName);
    aspect->SetTextFontAspect(_FontAspect());
    Handle(Graphic3d_Group) group = thePrs->NewGroup();
    group->SetTransformPersistence(_ScreenPers(theAnnotation.LabelAnchor));
    group->SetGroupPrimitivesAspect(aspect);

    // Whole pixels, since texts are drawn at whole pixels: other distances would make the halo uneven
    std::vector<gp_XY> offsets;
    if (theHaloWidth > 0)
    {
        const double straight = theHaloWidth;
        const double diagonal = std::max(1.0, std::round(theHaloWidth * M_SQRT1_2));
        offsets = {{straight, 0}, {-straight, 0}, {0, straight}, {0, -straight},
                   {diagonal, diagonal}, {-diagonal, diagonal}, {diagonal, -diagonal}, {-diagonal, -diagonal}};
    }
    else
    {
        offsets = {{0, 0}};
    }

    // The anchor is often in the middle of a pixel, where it depends on the sign how a position is rounded
    const double rounding = 0.1;
    const double left = -width * 0.5 + rounding;
    const double top = (theAnnotation.ElementLines.size() - 1) * 0.5 * theAnnotation.ElementLineHeight + TextRaise;
    for (size_t i = 0; i < theAnnotation.ElementLines.size(); i++)
    {
        const auto& line = theAnnotation.ElementLines[i];
        if (line.IsEmpty())
            continue;

        const double y = (top - i * theAnnotation.ElementLineHeight) * _DpiScale + rounding;
        for (const auto& offset : offsets)
        {
            Handle(Graphic3d_Text) text = _Text(line, (float)(TextHeight * _DpiScale), gp_Pnt(left + offset.X(), y + offset.Y(), 0));
            text->SetHorizontalAlignment(Graphic3d_HTA_LEFT);
            group->AddText(text);
        }
    }
}

//--------------------------------------------------------------------------------------------------

// Half the size of the rectangle around the outline of the element, in pixels.
gp_XY AISX_AnnotationSet::_ElementHalfSize(const Annotation& theAnnotation) const
{
    gp_XY size(0, 0);
    for (const auto& point : theAnnotation.ElementOutline)
    {
        size.SetX(std::max(size.X(), std::abs(point.X()) * _DpiScale));
        size.SetY(std::max(size.Y(), std::abs(point.Y()) * _DpiScale));
    }
    return size;
}

//--------------------------------------------------------------------------------------------------

// A small warning triangle at the upper right corner, so the content is not shifted.
void AISX_AnnotationSet::_ComputeElementWarning(const Handle(Prs3d_Presentation)& thePrs, const Annotation& theAnnotation, float theAlpha)
{
    double x = 0, y = 0;
    for (const auto& point : theAnnotation.ElementOutline)
    {
        x = std::max(x, point.X());
        y = std::max(y, point.Y());
    }
    x -= WarningInset;
    y -= WarningInset;

    const Handle(Graphic3d_TransformPers) pers = _ScreenPers(theAnnotation.LabelAnchor);
    auto at = [&](double theX, double theY) { return gp_Pnt((x + theX) * _DpiScale, (y + theY) * _DpiScale, 0); };
    auto addFill = [&](const Handle(Graphic3d_ArrayOfTriangles)& theTriangles, const Quantity_Color& theColor)
    {
        Handle(Graphic3d_Group) group = thePrs->NewGroup();
        group->SetTransformPersistence(pers);
        group->SetGroupPrimitivesAspect(_FillAspect(theColor, theAlpha));
        group->AddPrimitiveArray(theTriangles);
    };

    // Dark triangle with a smaller one in the broken colour on it
    Handle(Graphic3d_ArrayOfTriangles) border = new Graphic3d_ArrayOfTriangles(3);
    border->AddVertex(at(0, WarningTop + 1.5));
    border->AddVertex(at(-WarningHalfWidth - 1.2, WarningBottom - 0.7));
    border->AddVertex(at(WarningHalfWidth + 1.2, WarningBottom - 0.7));
    addFill(border, _TextColor);

    Handle(Graphic3d_ArrayOfTriangles) triangle = new Graphic3d_ArrayOfTriangles(3);
    triangle->AddVertex(at(0, WarningTop));
    triangle->AddVertex(at(-WarningHalfWidth, WarningBottom));
    triangle->AddVertex(at(WarningHalfWidth, WarningBottom));
    addFill(triangle, _BrokenColor);

    // Exclamation mark: a bar and a dot
    Handle(Graphic3d_ArrayOfTriangles) mark = new Graphic3d_ArrayOfTriangles(8, 12);
    const double halfWidth = 0.75;
    const double bars[2][2] = {{3.2, -1.2}, {-2.3, -3.8}};
    for (int i = 0; i < 2; i++)
    {
        mark->AddVertex(at(-halfWidth, bars[i][0]));
        mark->AddVertex(at(-halfWidth, bars[i][1]));
        mark->AddVertex(at(halfWidth, bars[i][1]));
        mark->AddVertex(at(halfWidth, bars[i][0]));
        mark->AddEdges(1 + i * 4, 2 + i * 4, 3 + i * 4);
        mark->AddEdges(1 + i * 4, 3 + i * 4, 4 + i * 4);
    }
    addFill(mark, _TextColor);
}

//--------------------------------------------------------------------------------------------------

void AISX_AnnotationSet::_ComputeLabel(const Handle(Prs3d_Presentation)& thePrs, const Annotation& theAnnotation, const Quantity_Color& theColor)
{
    const LabelLayout layout = _LabelLayout(theAnnotation);
    const Graphic3d_Vec2 size(layout.Width, layout.Height);
    const Handle(Graphic3d_TransformPers) pers = _ScreenPers(theAnnotation.LabelAnchor);

    // The label is drawn in a screen-aligned frame at its anchor, one unit is one pixel and z points
    // to the viewer. It is moved towards the viewer by about half its size, so a face crossing the
    // depth of the anchor does not cut it; it is hidden only if the model is clearly in front of it.
    const float z = std::max(size.x(), size.y()) * 0.5f + 4.0f;

    // Pill, slightly behind the text
    std::vector<gp_Pnt> outline = _RoundedRect(size.x(), size.y(), z - 2.0f);
    Handle(Graphic3d_ArrayOfTriangles) pill = new Graphic3d_ArrayOfTriangles((int)outline.size() + 1, (int)outline.size() * 3);
    pill->AddVertex(gp_Pnt(0, 0, z - 2.0));
    for (const auto& point : outline)
    {
        pill->AddVertex(point);
    }
    for (int i = 0; i < (int)outline.size(); i++)
    {
        pill->AddEdges(1, 2 + i, 2 + (i + 1) % (int)outline.size());
    }

    Handle(Graphic3d_Group) pillGroup = thePrs->NewGroup();
    pillGroup->SetTransformPersistence(pers);
    pillGroup->SetGroupPrimitivesAspect(_FillAspect(theColor, 1.0f));
    pillGroup->AddPrimitiveArray(pill);

    // Broken: dashed white outline
    if (theAnnotation.IsBroken)
    {
        Handle(Graphic3d_ArrayOfPolylines) border = new Graphic3d_ArrayOfPolylines((int)outline.size() + 1);
        for (const auto& point : outline)
        {
            border->AddVertex(point.X(), point.Y(), z - 1.0);
        }
        border->AddVertex(outline[0].X(), outline[0].Y(), z - 1.0);

        Handle(Graphic3d_Group) borderGroup = thePrs->NewGroup();
        borderGroup->SetTransformPersistence(pers);
        borderGroup->SetGroupPrimitivesAspect(_LineAspect(Quantity_NOC_WHITE, 1.0f, (float)_DpiScale, OutlinePattern, _DpiScale));
        borderGroup->AddPrimitiveArray(border);
    }

    // Underline: solid for an overridden value, dotted for Original size
    if (theAnnotation.IsOverridden || theAnnotation.IsOriginalSize)
    {
        const float padding = (float)(LabelPadding * _DpiScale);
        const float y = (float)(-UnderlineOffset * _DpiScale);
        Handle(Graphic3d_ArrayOfSegments) underline = new Graphic3d_ArrayOfSegments(2);
        underline->AddVertex(gp_Pnt(-size.x() * 0.5 + padding, y, z - 1.0));
        underline->AddVertex(gp_Pnt(size.x() * 0.5 - padding, y, z - 1.0));

        Handle(Graphic3d_Group) underlineGroup = thePrs->NewGroup();
        underlineGroup->SetTransformPersistence(pers);
        underlineGroup->SetGroupPrimitivesAspect(_LineAspect(_TextColor, 1.0f, (float)_DpiScale,
                                                             theAnnotation.IsOverridden ? 0xFFFF : UnderlineDotPattern, _DpiScale));
        underlineGroup->AddPrimitiveArray(underline);
    }

    // Warning symbol of a Broken annotation, in its own font, left of the value
    const float textHeight = (float)(TextHeight * _DpiScale);
    const float textY = (float)(TextRaise * _DpiScale);
    const float left = -size.x() * 0.5f + (float)(LabelPadding * _DpiScale);
    float valueLeft = left;
    if (layout.SymbolWidth > 0)
    {
        Handle(Graphic3d_AspectText3d) symbolAspect = new Graphic3d_AspectText3d();
        symbolAspect->SetColor(Quantity_ColorRGBA(_TextColor, 1.0f));
        symbolAspect->SetFont(SymbolFontName);
        symbolAspect->SetTextFontAspect(Font_FontAspect_Regular);

        Handle(Graphic3d_Group) symbolGroup = thePrs->NewGroup();
        symbolGroup->SetTransformPersistence(pers);
        symbolGroup->SetGroupPrimitivesAspect(symbolAspect);
        symbolGroup->AddText(_Text(NCollection_String(&WarningSymbol, 1), textHeight, gp_Pnt(left + layout.SymbolWidth * 0.5, textY, z)));
        valueLeft += layout.SymbolWidth + (float)(SymbolGap * _DpiScale);
    }

    // Symbol of the value, like the parallel sign, in the symbol font
    if (layout.LabelSymbolWidth > 0)
    {
        Handle(Graphic3d_AspectText3d) symbolAspect = new Graphic3d_AspectText3d();
        symbolAspect->SetColor(Quantity_ColorRGBA(_TextColor, 1.0f));
        symbolAspect->SetFont(SymbolFontName);
        symbolAspect->SetTextFontAspect(Font_FontAspect_Regular);

        Handle(Graphic3d_Group) symbolGroup = thePrs->NewGroup();
        symbolGroup->SetTransformPersistence(pers);
        symbolGroup->SetGroupPrimitivesAspect(symbolAspect);
        symbolGroup->AddText(_Text(theAnnotation.LabelSymbol, textHeight, gp_Pnt(valueLeft + layout.LabelSymbolWidth * 0.5, textY, z)));
        valueLeft += layout.LabelSymbolWidth + (float)(SymbolGap * _DpiScale);
    }

    // Value
    Handle(Graphic3d_AspectText3d) textAspect = new Graphic3d_AspectText3d();
    textAspect->SetColor(Quantity_ColorRGBA(_TextColor, 1.0f));
    textAspect->SetFont(FontName);
    textAspect->SetTextFontAspect(_FontAspect());

    Handle(Graphic3d_Group) textGroup = thePrs->NewGroup();
    textGroup->SetTransformPersistence(pers);
    textGroup->SetGroupPrimitivesAspect(textAspect);
    textGroup->AddText(_Text(theAnnotation.LabelText, textHeight, gp_Pnt(valueLeft + layout.TextWidth * 0.5, textY, z)));
}

//--------------------------------------------------------------------------------------------------

void AISX_AnnotationSet::_EnsureFont()
{
    if (_Font.IsNull())
    {
        const unsigned int pixelSize = (unsigned int)std::lround(TextHeight * _DpiScale);
        _Font = Font_FTFont::FindAndCreate(FontName, _FontAspect(), Font_FTFontParams(pixelSize, 72));
    }
}

//--------------------------------------------------------------------------------------------------

AISX_AnnotationSet::LabelLayout AISX_AnnotationSet::_LabelLayout(const Annotation& theAnnotation)
{
    const float height = (float)(LabelHeight * _DpiScale);
    const float padding = (float)(LabelPadding * _DpiScale);
    const unsigned int pixelSize = (unsigned int)std::lround(TextHeight * _DpiScale);
    _EnsureFont();

    LabelLayout layout;
    layout.Height = height;
    layout.TextWidth = _Font.IsNull() ? theAnnotation.LabelText.Length() * TextHeight * 0.6f * (float)_DpiScale
                                      : _TextWidth(_Font, theAnnotation.LabelText);

    if ((theAnnotation.IsBroken || theAnnotation.HasWarning || !theAnnotation.LabelSymbol.IsEmpty()) && _SymbolFont.IsNull())
    {
        _SymbolFont = Font_FTFont::FindAndCreate(SymbolFontName, Font_FontAspect_Regular, Font_FTFontParams(pixelSize, 72), Font_StrictLevel_Strict);
    }
    if (theAnnotation.IsBroken || theAnnotation.HasWarning)
    {
        layout.SymbolWidth = _TextWidth(_SymbolFont, NCollection_String(&WarningSymbol, 1));
    }
    if (!theAnnotation.LabelSymbol.IsEmpty())
    {
        layout.LabelSymbolWidth = _TextWidth(_SymbolFont, theAnnotation.LabelSymbol);
    }

    const float gap = (float)(SymbolGap * _DpiScale);
    float contentWidth = layout.TextWidth + (layout.SymbolWidth > 0 ? layout.SymbolWidth + gap : 0.0f)
                         + (layout.LabelSymbolWidth > 0 ? layout.LabelSymbolWidth + gap : 0.0f);
    layout.Width = std::max(contentWidth + 2 * padding, height);
    return layout;
}

//--------------------------------------------------------------------------------------------------

// The extent of the label or the element around its anchor, in pixels.
Graphic3d_BndBox3d AISX_AnnotationSet::_ScreenBox(const Annotation& theAnnotation)
{
    Graphic3d_BndBox3d box;
    if (theAnnotation.ElementOutline.empty())
    {
        const LabelLayout layout = _LabelLayout(theAnnotation);
        box.Add(Graphic3d_Vec3d(-layout.Width * 0.5, -layout.Height * 0.5, 0));
        box.Add(Graphic3d_Vec3d(layout.Width * 0.5, layout.Height * 0.5, 0));
        return box;
    }

    for (const auto& point : theAnnotation.ElementOutline)
    {
        box.Add(Graphic3d_Vec3d(point.X(), point.Y(), 0) * _DpiScale);
    }
    if (theAnnotation.IsBroken)
    {
        // The warning triangle sticks out
        box.Add(box.CornerMax() + Graphic3d_Vec3d(WarningHalfWidth, WarningTop, 0) * _DpiScale);
    }
    return box;
}

//--------------------------------------------------------------------------------------------------

void AISX_AnnotationSet::AddLabelsToBox(Bnd_Box& theBox, const Handle(V3d_View)& theView)
{
    if (theView.IsNull() || theView->Window().IsNull())
        return;

    Standard_Integer width = 0, height = 0;
    theView->Window()->Size(width, height);
    const Handle(Graphic3d_Camera)& camera = theView->Camera();
    const gp_Vec up(camera->Up());
    const gp_Vec right = gp_Vec(camera->Direction()).Crossed(up);

    for (const auto& annotation : _Annotations)
    {
        if (annotation.CrossSize > 0)
        {
            const gp_Ax3 frame = annotation.IsCrossInFace ? gp_Ax3() : gp_Ax3(gp::Origin(), camera->Direction().Reversed(), right);
            const double scale = _CrossPers(annotation)->persistentScale(camera, width, height);
            for (const gp_Pnt& end : _CrossLines(annotation, false))
            {
                const gp_Vec offset = gp_Vec(frame.XDirection()) * end.X() + gp_Vec(frame.YDirection()) * end.Y() + gp_Vec(frame.Direction()) * end.Z();
                theBox.Add(annotation.LabelAnchor.Translated(offset * scale));
            }
        }

        if (annotation.LabelText.IsEmpty() && annotation.ElementOutline.empty())
            continue;

        const Graphic3d_BndBox3d box = _ScreenBox(annotation);
        const double scale = _ScreenPers(annotation.LabelAnchor)->persistentScale(camera, width, height);
        for (double x : {box.CornerMin().x(), box.CornerMax().x()})
        {
            for (double y : {box.CornerMin().y(), box.CornerMax().y()})
            {
                theBox.Add(annotation.LabelAnchor.Translated(right * (x * scale) + up * (y * scale)));
            }
        }
    }
}

//--------------------------------------------------------------------------------------------------

Handle(Graphic3d_TransformPers) AISX_AnnotationSet::_ScreenPers(const gp_Pnt& theAnchor) const
{
    // Screen-aligned and constant size: one unit is one pixel
    return new Graphic3d_TransformPers(Graphic3d_TMF_ZoomRotatePers, theAnchor);
}

//--------------------------------------------------------------------------------------------------

Handle(Graphic3d_TransformPers) AISX_AnnotationSet::_CrossPers(const Annotation& theAnnotation) const
{
    // In a face the lines keep their directions in the world, only their size is the one on the screen
    return theAnnotation.IsCrossInFace ? new Graphic3d_TransformPers(Graphic3d_TMF_ZoomPers, theAnnotation.LabelAnchor)
                                       : _ScreenPers(theAnnotation.LabelAnchor);
}

//--------------------------------------------------------------------------------------------------

// The starts and ends of the lines, in the frame of the transform persistence. A dashed line has one dash at its
// middle and one at each end, so the cross can be recognized from every side; a pattern on the screen would cut it
// at random places.
std::vector<gp_Pnt> AISX_AnnotationSet::_CrossLines(const Annotation& theAnnotation, bool theIsDashed) const
{
    const double length = theAnnotation.CrossSize * 0.5 * _DpiScale;
    std::vector<double> positions = {-1.0, 1.0};
    if (theIsDashed)
    {
        positions = {-1.0, -CrossDashStart, -CrossDashEnd, CrossDashEnd, CrossDashStart, 1.0};
    }

    std::vector<gp_Pnt> points;
    for (const gp_Dir& direction : {theAnnotation.CrossFirst, theAnnotation.CrossSecond})
    {
        for (double position : positions)
        {
            points.emplace_back(direction.XYZ() * (position * length));
        }
    }
    return points;
}

//--------------------------------------------------------------------------------------------------

Quantity_Color AISX_AnnotationSet::_ColorOf(const Annotation& theAnnotation) const
{
    if (theAnnotation.IsSelected)
        return _SelectionColor;
    if (theAnnotation.IsBroken)
        return _BrokenColor;
    return myDrawer->Color();
}

//--------------------------------------------------------------------------------------------------

Font_FontAspect AISX_AnnotationSet::_FontAspect() const
{
    return _IsItalic ? Font_FontAspect_BoldItalic : Font_FontAspect_Bold;
}

#pragma endregion

//--------------------------------------------------------------------------------------------------

#pragma region Selection

void AISX_AnnotationSet::ComputeSelection(const Handle(SelectMgr_Selection)& theSelection, const Standard_Integer theMode)
{
    theSelection->Clear();
    if (theMode != 0 && theMode != 1)
        return;

    Handle(SelectMgr_EntityOwner) setOwner;
    if (theMode == 0)
    {
        setOwner = new SelectMgr_EntityOwner(this, 6);
    }

    for (int index = 0; index < AnnotationCount(); index++)
    {
        const auto& annotation = _Annotations[index];
        Handle(SelectMgr_EntityOwner) owner = theMode == 0 ? setOwner : new AISX_AnnotationOwner(this, index, 7);

        for (const auto& segment : annotation.Segments)
        {
            if (segment.Start.Distance(segment.End) <= Precision::Confusion())
                continue;

            if (annotation.IsLeaderToSide)
            {
                Handle(Select3D_SensitiveEntity) leader = new AISX_SideLeaderSensitive(owner, segment.Start, segment.End, _ElementHalfSize(annotation));
                leader->SetTransformPersistence(_ScreenPers(annotation.LabelAnchor));
                theSelection->Add(leader);
            }
            else
            {
                theSelection->Add(new Select3D_SensitiveSegment(owner, segment.Start, segment.End));
            }
        }

        for (const auto& polyline : annotation.Polylines)
        {
            for (size_t i = 1; i < polyline.Points.size(); i++)
            {
                if (polyline.Points[i - 1].Distance(polyline.Points[i]) > Precision::Confusion())
                {
                    theSelection->Add(new Select3D_SensitiveSegment(owner, polyline.Points[i - 1], polyline.Points[i]));
                }
            }
        }

        if (annotation.CrossSize > 0)
        {
            const std::vector<gp_Pnt> ends = _CrossLines(annotation, false);
            for (size_t i = 0; i < ends.size(); i += 2)
            {
                Handle(Select3D_SensitiveSegment) line = new Select3D_SensitiveSegment(owner, ends[i], ends[i + 1]);
                line->SetTransformPersistence(_CrossPers(annotation));
                theSelection->Add(line);
            }
        }

        if (!annotation.ElementOutline.empty())
        {
            const int count = (int)annotation.ElementOutline.size();
            TColgp_Array1OfPnt outline(1, count + 1);
            for (int i = 0; i <= count; i++)
            {
                const auto& point = annotation.ElementOutline[i % count];
                outline.SetValue(i + 1, gp_Pnt(point.X() * _DpiScale, point.Y() * _DpiScale, 0));
            }
            Handle(Select3D_SensitiveFace) element = new Select3D_SensitiveFace(owner, outline, Select3D_TOS_INTERIOR);
            element->SetTransformPersistence(_ScreenPers(annotation.LabelAnchor));
            theSelection->Add(element);
        }
        else if (!annotation.LabelText.IsEmpty())
        {
            const LabelLayout layout = _LabelLayout(annotation);
            const Graphic3d_Vec2 size(layout.Width, layout.Height);
            TColgp_Array1OfPnt rectangle(1, 5);
            rectangle.SetValue(1, gp_Pnt(-size.x() * 0.5, -size.y() * 0.5, 0));
            rectangle.SetValue(2, gp_Pnt( size.x() * 0.5, -size.y() * 0.5, 0));
            rectangle.SetValue(3, gp_Pnt( size.x() * 0.5,  size.y() * 0.5, 0));
            rectangle.SetValue(4, gp_Pnt(-size.x() * 0.5,  size.y() * 0.5, 0));
            rectangle.SetValue(5, gp_Pnt(-size.x() * 0.5, -size.y() * 0.5, 0));
            Handle(Select3D_SensitiveFace) label = new Select3D_SensitiveFace(owner, rectangle, Select3D_TOS_INTERIOR);
            label->SetTransformPersistence(_ScreenPers(annotation.LabelAnchor));
            theSelection->Add(label);
        }
    }
}

//--------------------------------------------------------------------------------------------------

void AISX_AnnotationSet::HilightOwnerWithColor(const Handle(PrsMgr_PresentationManager)& thePrsMgr, const Handle(Prs3d_Drawer)& theStyle,
                                               const Handle(SelectMgr_EntityOwner)& theOwner)
{
    // Hover: draw the annotation, or all annotations, with wider lines in the highlight colour of the
    // style. The modern highlighter draws into a layer of its own and outlines what it finds there;
    // the classic one is drawn on top, like the annotations themselves. What is selected keeps its
    // selection look: the selected set when it is hovered as a whole, the selected annotation in it.
    Handle(Prs3d_Presentation) prs = GetHilightPresentation(thePrsMgr);
    prs->Clear();
    const Graphic3d_ZLayerId styleLayer = theStyle.IsNull() ? Graphic3d_ZLayerId_Topmost : theStyle->ZLayer();
    prs->SetZLayer(styleLayer > 0 ? styleLayer : Graphic3d_ZLayerId_Topmost);
    const Quantity_Color hoverColor = theStyle.IsNull() ? myDrawer->Color() : theStyle->Color();

    int index = GetAnnotationIndex(theOwner);
    std::vector<bool> hovered(_Annotations.size(), false);
    std::vector<bool> seeThrough(_Annotations.size(), false);
    for (int i = 0; i < AnnotationCount(); i++)
    {
        const auto& annotation = _Annotations[i];
        if (index >= 0 && index != i)
            continue;

        const bool keepsSelection = _IsSetSelected && (index < 0 || i == _FocusedIndex);
        hovered[i] = true;
        seeThrough[i] = _CoversItsPoint(annotation, thePrsMgr);
        if (keepsSelection)
            continue;

        _ComputeAnnotation(prs, annotation, true, &hoverColor);
        if (!annotation.ElementOutline.empty())
        {
            // The modern highlighter only outlines it; the classic highlight would cover the point again
            if (!seeThrough[i] || styleLayer > 0)
            {
                _ComputeElement(prs, annotation, hoverColor, HoverLineWidth, false);
            }
        }
        else if (!annotation.LabelText.IsEmpty())
        {
            // Keep the label above the wider lines
            _ComputeLabel(prs, annotation, hoverColor);
        }
    }
    _HoverColor = hoverColor;
    _SetHovered(hovered, seeThrough);

    if (thePrsMgr->IsImmediateModeOn())
    {
        thePrsMgr->AddToImmediateList(prs);
    }
    else
    {
        prs->Display();
    }
}

//--------------------------------------------------------------------------------------------------

void AISX_AnnotationSet::ClearDynamicHighlight(const Handle(PrsMgr_PresentationManager)& thePrsMgr)
{
    __super::ClearDynamicHighlight(thePrsMgr);
    const std::vector<bool> none(_Annotations.size(), false);
    _SetHovered(none, none);
}

//--------------------------------------------------------------------------------------------------

// Whether the element lies on its point in a view, because it has no leader or points to the viewer.
bool AISX_AnnotationSet::_CoversItsPoint(const Annotation& theAnnotation, const Handle(PrsMgr_PresentationManager)& thePrsMgr) const
{
    if (theAnnotation.ElementOutline.empty() || theAnnotation.Dots.empty())
        return false;

    const gp_Vec toPoint(theAnnotation.LabelAnchor, theAnnotation.Dots.front());
    if (toPoint.Magnitude() < Precision::Confusion())
        return true;

    for (Graphic3d_IndexedMapOfView::Iterator it(thePrsMgr->StructureManager()->DefinedViews()); it.More(); it.Next())
    {
        const Graphic3d_CView* view = it.Value();
        if (!view->IsActive() || view->Window().IsNull() || view->IsSubviewComposer())
            continue; // The composer only shows the views of the viewports

        Standard_Integer width = 0, height = 0;
        view->Window()->Size(width, height);
        const Handle(Graphic3d_Camera)& camera = view->Camera();
        const gp_Vec up(camera->Up());
        const gp_Vec right = gp_Vec(camera->Direction()).Crossed(up);
        const double scale = _ScreenPers(theAnnotation.LabelAnchor)->persistentScale(camera, width, height) * _DpiScale;
        const gp_XY point(toPoint.Dot(right) / scale, toPoint.Dot(up) / scale);

        // Inside of the convex outline the point is on the same side of all its edges
        bool anyLeft = false, anyRight = false;
        const auto& outline = theAnnotation.ElementOutline;
        for (size_t i = 0; i < outline.size(); i++)
        {
            const gp_XY& start = outline[i];
            const double side = (outline[(i + 1) % outline.size()] - start).Crossed(point - start);
            (side > 0 ? anyLeft : anyRight) = true;
        }
        if (anyLeft != anyRight)
            return true;
    }
    return false;
}

//--------------------------------------------------------------------------------------------------

// The highlight is drawn over the normal presentation or only outlines it, so an element can only turn see-through
// or come to the top if it is drawn so in the normal one. The elements are on an immediate layer, so the main scene is not drawn again.
void AISX_AnnotationSet::_SetHovered(const std::vector<bool>& theHovered, const std::vector<bool>& theSeeThrough)
{
    bool changed = false;
    for (size_t i = 0; i < _Annotations.size() && i < theHovered.size(); i++)
    {
        if (_Annotations[i].IsHovered != theHovered[i] || _Annotations[i].IsSeeThrough != theSeeThrough[i])
        {
            _Annotations[i].IsHovered = theHovered[i];
            _Annotations[i].IsSeeThrough = theSeeThrough[i];
            changed = true;
        }
    }

    if (changed)
    {
        for (const auto& pass : _ElementPasses)
        {
            pass->SetToUpdate();
            static_cast<AISX_AnnotationSetPass*>(pass.get())->Recompute();
        }
    }
}

//--------------------------------------------------------------------------------------------------

void AISX_AnnotationSet::HilightSelected(const Handle(PrsMgr_PresentationManager)&, const SelectMgr_SequenceOfOwner& theSeq)
{
    std::vector<bool> selected(_Annotations.size(), false);
    _IsSetSelected = false;
    for (SelectMgr_SequenceOfOwner::Iterator it(theSeq); it.More(); it.Next())
    {
        int index = GetAnnotationIndex(it.Value());
        if (index < 0)
        {
            _IsSetSelected = true;
        }
        else if (index < (int)selected.size())
        {
            selected[index] = true;
        }
    }
    _UpdateSetSelection(selected);
    _SetSelected(selected);
}

//--------------------------------------------------------------------------------------------------

void AISX_AnnotationSet::ClearSelected()
{
    __super::ClearSelected();
    _IsSetSelected = false;
    _SetSelected(std::vector<bool>(_Annotations.size(), false));
}

//--------------------------------------------------------------------------------------------------

void AISX_AnnotationSet::SetFocusedAnnotation(int theIndex)
{
    if (_FocusedIndex == theIndex)
        return;

    _FocusedIndex = theIndex;
    if (_IsSetSelected)
    {
        std::vector<bool> selected(_Annotations.size(), false);
        _UpdateSetSelection(selected);
        _SetSelected(selected);
    }
}

//--------------------------------------------------------------------------------------------------

// While the whole set is selected, marks the focused annotation, or all if none is focused.
void AISX_AnnotationSet::_UpdateSetSelection(std::vector<bool>& theSelected) const
{
    if (!_IsSetSelected)
        return;

    if (_FocusedIndex >= 0 && _FocusedIndex < (int)theSelected.size())
    {
        theSelected[_FocusedIndex] = true;
    }
    else
    {
        std::fill(theSelected.begin(), theSelected.end(), true);
    }
}

//--------------------------------------------------------------------------------------------------

void AISX_AnnotationSet::_SetSelected(const std::vector<bool>& theSelected)
{
    _SelectedFlags = theSelected;
    bool changed = false;
    for (size_t i = 0; i < _Annotations.size() && i < theSelected.size(); i++)
    {
        if (_Annotations[i].IsSelected != theSelected[i])
        {
            _Annotations[i].IsSelected = theSelected[i];
            changed = true;
        }
    }

    if (changed)
    {
        _Recompute();
    }
}

#pragma endregion
