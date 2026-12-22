#include "ManagedPCH.h"

#include "AISX_MeasurementSet.h"

IMPLEMENT_STANDARD_RTTIEXT(AISX_MeasurementOwner, SelectMgr_EntityOwner)
IMPLEMENT_STANDARD_RTTIEXT(AISX_MeasurementSet, AIS_InteractiveObject)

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

    // Opacity of the lines and dots hidden behind the model, labels stay opaque to be readable
    const float HiddenLineAlpha = 0.32f;
    const float HiddenDotAlpha = 0.35f;

    const uint16_t HiddenLinePattern = 0xF0F0;   // 4 on, 4 off
    const uint16_t BrokenLinePattern = 0xFFC0;   // 10 on, 6 off
    const uint16_t UnderlineDotPattern = 0x9249; // 1 on, 2 off
    const uint16_t OutlinePattern = 0xE739;      // 3 on, 2 off
    const uint16_t ConstructionPattern = 0xFF00; // 8 on, 8 off

    const char* FontName = "Segoe UI";
    const char* SymbolFontName = "Segoe UI Symbol";
    const Standard_Utf32Char WarningSymbol = 0x26A0;
    const float SymbolGap = 3.0f;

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

class AISX_MeasurementSetSolidPass : public AIS_InteractiveObject
{
public:
    AISX_MeasurementSetSolidPass()
    {
        SetZLayer(Graphic3d_ZLayerId_Top);
        SetAutoHilight(false);
    }

    void Recompute()
    {
        UpdatePresentations();
    }

    void Compute(const Handle(PrsMgr_PresentationManager)&, const Handle(Prs3d_Presentation)& thePrs, const Standard_Integer theMode) override
    {
        auto parent = dynamic_cast<AISX_MeasurementSet*>(Parent());
        if (parent != nullptr && theMode == 0)
        {
            parent->_ComputePass(thePrs, true);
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
};

//--------------------------------------------------------------------------------------------------

AISX_MeasurementSet::AISX_MeasurementSet()
    : _SelectionColor(1.0, 0.945, 0.463, Quantity_TOC_sRGB)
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

    _SolidPass = new AISX_MeasurementSetSolidPass();
    AddChild(_SolidPass);
}

//--------------------------------------------------------------------------------------------------

void AISX_MeasurementSet::ClearMeasurements()
{
    _Measurements.clear();
    _Invalidate();
}

//--------------------------------------------------------------------------------------------------

int AISX_MeasurementSet::AddMeasurement()
{
    // Keep the selection while the measurements are rebuilt
    size_t index = _Measurements.size();
    _Measurements.emplace_back();
    _Measurements.back().IsSelected = index < _SelectedFlags.size() && _SelectedFlags[index];
    _Invalidate();
    return (int)_Measurements.size() - 1;
}

//--------------------------------------------------------------------------------------------------

void AISX_MeasurementSet::AddSegment(int theIndex, const gp_Pnt& theStart, const gp_Pnt& theEnd, LineKind theKind)
{
    Standard_OutOfRange_Raise_if(theIndex < 0 || theIndex >= MeasurementCount(), "AISX_MeasurementSet::AddSegment");
    _Measurements[theIndex].Segments.push_back({theStart, theEnd, theKind});
    _Invalidate();
}

//--------------------------------------------------------------------------------------------------

void AISX_MeasurementSet::AddDot(int theIndex, const gp_Pnt& thePoint)
{
    Standard_OutOfRange_Raise_if(theIndex < 0 || theIndex >= MeasurementCount(), "AISX_MeasurementSet::AddDot");
    _Measurements[theIndex].Dots.push_back(thePoint);
    _Invalidate();
}

//--------------------------------------------------------------------------------------------------

void AISX_MeasurementSet::AddPolyline(int theIndex, const std::vector<gp_Pnt>& thePoints, LineKind theKind)
{
    Standard_OutOfRange_Raise_if(theIndex < 0 || theIndex >= MeasurementCount(), "AISX_MeasurementSet::AddPolyline");
    if (thePoints.size() < 2)
        return;
    _Measurements[theIndex].Polylines.push_back({thePoints, theKind});
    _Invalidate();
}

//--------------------------------------------------------------------------------------------------

void AISX_MeasurementSet::SetLabel(int theIndex, const gp_Pnt& theAnchor, const TCollection_ExtendedString& theText, bool theIsOriginalSize, bool theIsOverridden)
{
    Standard_OutOfRange_Raise_if(theIndex < 0 || theIndex >= MeasurementCount(), "AISX_MeasurementSet::SetLabel");
    auto& measurement = _Measurements[theIndex];
    measurement.LabelAnchor = theAnchor;
    measurement.LabelText = NCollection_String(theText.ToExtString());
    measurement.IsOriginalSize = theIsOriginalSize;
    measurement.IsOverridden = theIsOverridden;
    _Invalidate();
}

//--------------------------------------------------------------------------------------------------

void AISX_MeasurementSet::SetBroken(int theIndex, bool theIsBroken)
{
    Standard_OutOfRange_Raise_if(theIndex < 0 || theIndex >= MeasurementCount(), "AISX_MeasurementSet::SetBroken");
    _Measurements[theIndex].IsBroken = theIsBroken;
    _Invalidate();
}

//--------------------------------------------------------------------------------------------------

void AISX_MeasurementSet::SetWarning(int theIndex, bool theHasWarning)
{
    Standard_OutOfRange_Raise_if(theIndex < 0 || theIndex >= MeasurementCount(), "AISX_MeasurementSet::SetWarning");
    _Measurements[theIndex].HasWarning = theHasWarning;
    _Invalidate();
}

//--------------------------------------------------------------------------------------------------

void AISX_MeasurementSet::SetLabelSymbol(int theIndex, const TCollection_ExtendedString& theSymbol)
{
    Standard_OutOfRange_Raise_if(theIndex < 0 || theIndex >= MeasurementCount(), "AISX_MeasurementSet::SetLabelSymbol");
    _Measurements[theIndex].LabelSymbol = NCollection_String(theSymbol.ToExtString());
    _Invalidate();
}

//--------------------------------------------------------------------------------------------------

void AISX_MeasurementSet::SetColor(const Quantity_Color& theColor)
{
    __super::SetColor(theColor);
    myDrawer->SetColor(theColor);
    SetToUpdate();
    _SolidPass->SetToUpdate();
}

//--------------------------------------------------------------------------------------------------

void AISX_MeasurementSet::SetZLayer(const Graphic3d_ZLayerId theLayerId)
{
    __super::SetZLayer(theLayerId);

    // The solid pass must stay depth-tested against the model
    if (!_SolidPass.IsNull())
    {
        _SolidPass->SetZLayer(Graphic3d_ZLayerId_Top);
    }
}

//--------------------------------------------------------------------------------------------------

void AISX_MeasurementSet::SetSelectionColor(const Quantity_Color& theColor)
{
    _SelectionColor = theColor;
    SetToUpdate();
    _SolidPass->SetToUpdate();
}

//--------------------------------------------------------------------------------------------------

void AISX_MeasurementSet::SetBrokenColor(const Quantity_Color& theColor)
{
    _BrokenColor = theColor;
    SetToUpdate();
    _SolidPass->SetToUpdate();
}

//--------------------------------------------------------------------------------------------------

void AISX_MeasurementSet::SetTextColor(const Quantity_Color& theColor)
{
    _TextColor = theColor;
    SetToUpdate();
    _SolidPass->SetToUpdate();
}

//--------------------------------------------------------------------------------------------------

void AISX_MeasurementSet::SetItalic(bool theIsItalic)
{
    _IsItalic = theIsItalic;
    _Font.Nullify();
    _SymbolFont.Nullify();
    _Invalidate();
}

//--------------------------------------------------------------------------------------------------

void AISX_MeasurementSet::SetDpiScale(double theScale)
{
    _DpiScale = theScale > 0 ? theScale : 1.0;
    _Font.Nullify();
    _SymbolFont.Nullify();
    _Invalidate();
}

//--------------------------------------------------------------------------------------------------

int AISX_MeasurementSet::GetMeasurementIndex(const Handle(SelectMgr_EntityOwner)& theOwner)
{
    Handle(AISX_MeasurementOwner) owner = Handle(AISX_MeasurementOwner)::DownCast(theOwner);
    return owner.IsNull() ? -1 : owner->Index();
}

//--------------------------------------------------------------------------------------------------

void AISX_MeasurementSet::_Invalidate()
{
    SetToUpdate();
    _SolidPass->SetToUpdate();
    UpdateSelection();
}

//--------------------------------------------------------------------------------------------------

void AISX_MeasurementSet::_Recompute()
{
    SetToUpdate();
    _SolidPass->SetToUpdate();
    UpdatePresentations();
}

//--------------------------------------------------------------------------------------------------

#pragma region Presentation

void AISX_MeasurementSet::Compute(const Handle(PrsMgr_PresentationManager)&, const Handle(Prs3d_Presentation)& thePrs, const Standard_Integer theMode)
{
    if (theMode != 0)
        return;

    _ComputePass(thePrs, false);

    // The solid pass draws the same data, keep it in step
    static_cast<AISX_MeasurementSetSolidPass*>(_SolidPass.get())->Recompute();
}

//--------------------------------------------------------------------------------------------------

void AISX_MeasurementSet::_ComputePass(const Handle(Prs3d_Presentation)& thePrs, bool theIsSolidPass)
{
    for (const auto& measurement : _Measurements)
    {
        _ComputeMeasurement(thePrs, measurement, theIsSolidPass, nullptr);
        if (!measurement.LabelText.IsEmpty())
        {
            _ComputeLabel(thePrs, measurement, _ColorOf(measurement));
        }
    }
}

//--------------------------------------------------------------------------------------------------

void AISX_MeasurementSet::_ComputeMeasurement(const Handle(Prs3d_Presentation)& thePrs, const Measurement& theMeasurement, bool theIsSolidPass, const Quantity_Color* theHoverColor)
{
    const bool isHover = theHoverColor != nullptr;
    const Quantity_Color color = isHover ? *theHoverColor : _ColorOf(theMeasurement);
    const float lineAlpha = theIsSolidPass ? 1.0f : HiddenLineAlpha;
    uint16_t pattern = 0xFFFF;
    if (!theIsSolidPass)
        pattern = HiddenLinePattern;
    else if (theMeasurement.IsBroken && !isHover)
        pattern = BrokenLinePattern;

    float lineWidth = theMeasurement.IsSelected ? SelectedLineWidth : isHover ? HoverLineWidth : LineWidth;
    float extensionWidth = isHover ? HoverLineWidth : ExtensionLineWidth;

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
        for (const auto& segment : theMeasurement.Segments)
        {
            if (inGroup(segment.Kind))
                segmentCount++;
        }
        int polylineCount = 0, polylineVertices = 0;
        for (const auto& polyline : theMeasurement.Polylines)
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
        Handle(Graphic3d_AspectLine3d) aspect = _LineAspect(color, lineAlpha, (float)(width * _DpiScale), groupPattern, _DpiScale);

        if (segmentCount > 0)
        {
            Handle(Graphic3d_ArrayOfSegments) segments = new Graphic3d_ArrayOfSegments(segmentCount * 2);
            for (const auto& segment : theMeasurement.Segments)
            {
                if (!inGroup(segment.Kind))
                    continue;
                segments->AddVertex(segment.Start);
                segments->AddVertex(segment.End);
            }

            Handle(Graphic3d_Group) prsGroup = thePrs->NewGroup();
            prsGroup->SetGroupPrimitivesAspect(aspect);
            prsGroup->AddPrimitiveArray(segments);
        }

        if (polylineCount > 0)
        {
            // One strip per polyline, so the dash pattern runs on along it
            Handle(Graphic3d_ArrayOfPolylines) polylines = new Graphic3d_ArrayOfPolylines(polylineVertices, polylineCount);
            for (const auto& polyline : theMeasurement.Polylines)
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

    if (isHover)
        return;

    // Dots, as screen-sized discs
    const float dotAlpha = theIsSolidPass ? 1.0f : HiddenDotAlpha;
    const float radius = (float)(DotRadius * _DpiScale);
    const int discSegments = 12;
    for (const auto& dot : theMeasurement.Dots)
    {
        Handle(Graphic3d_ArrayOfTriangles) disc = new Graphic3d_ArrayOfTriangles(discSegments + 1, discSegments * 3);
        // Towards the viewer by its radius, like the labels
        disc->AddVertex(gp_Pnt(0, 0, radius));
        for (int i = 0; i < discSegments; i++)
        {
            double angle = 2.0 * M_PI * i / discSegments;
            disc->AddVertex(gp_Pnt(radius * cos(angle), radius * sin(angle), radius));
        }
        for (int i = 0; i < discSegments; i++)
        {
            disc->AddEdges(1, 2 + i, 2 + (i + 1) % discSegments);
        }

        Handle(Graphic3d_Group) group = thePrs->NewGroup();
        group->SetTransformPersistence(_ScreenPers(dot));
        group->SetGroupPrimitivesAspect(_FillAspect(color, dotAlpha));
        group->AddPrimitiveArray(disc);
    }
}

//--------------------------------------------------------------------------------------------------

void AISX_MeasurementSet::_ComputeLabel(const Handle(Prs3d_Presentation)& thePrs, const Measurement& theMeasurement, const Quantity_Color& theColor)
{
    const LabelLayout layout = _LabelLayout(theMeasurement);
    const Graphic3d_Vec2 size(layout.Width, layout.Height);
    const Handle(Graphic3d_TransformPers) pers = _ScreenPers(theMeasurement.LabelAnchor);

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
    if (theMeasurement.IsBroken)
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
    if (theMeasurement.IsOverridden || theMeasurement.IsOriginalSize)
    {
        const float padding = (float)(LabelPadding * _DpiScale);
        const float y = (float)(-UnderlineOffset * _DpiScale);
        Handle(Graphic3d_ArrayOfSegments) underline = new Graphic3d_ArrayOfSegments(2);
        underline->AddVertex(gp_Pnt(-size.x() * 0.5 + padding, y, z - 1.0));
        underline->AddVertex(gp_Pnt(size.x() * 0.5 - padding, y, z - 1.0));

        Handle(Graphic3d_Group) underlineGroup = thePrs->NewGroup();
        underlineGroup->SetTransformPersistence(pers);
        underlineGroup->SetGroupPrimitivesAspect(_LineAspect(_TextColor, 1.0f, (float)_DpiScale,
                                                             theMeasurement.IsOverridden ? 0xFFFF : UnderlineDotPattern, _DpiScale));
        underlineGroup->AddPrimitiveArray(underline);
    }

    // Warning symbol of a Broken measurement, in its own font, left of the value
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
        symbolGroup->AddText(_Text(theMeasurement.LabelSymbol, textHeight, gp_Pnt(valueLeft + layout.LabelSymbolWidth * 0.5, textY, z)));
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
    textGroup->AddText(_Text(theMeasurement.LabelText, textHeight, gp_Pnt(valueLeft + layout.TextWidth * 0.5, textY, z)));
}

//--------------------------------------------------------------------------------------------------

AISX_MeasurementSet::LabelLayout AISX_MeasurementSet::_LabelLayout(const Measurement& theMeasurement)
{
    const float height = (float)(LabelHeight * _DpiScale);
    const float padding = (float)(LabelPadding * _DpiScale);
    const unsigned int pixelSize = (unsigned int)std::lround(TextHeight * _DpiScale);

    if (_Font.IsNull())
    {
        _Font = Font_FTFont::FindAndCreate(FontName, _FontAspect(), Font_FTFontParams(pixelSize, 72));
    }

    LabelLayout layout;
    layout.Height = height;
    layout.TextWidth = _Font.IsNull() ? theMeasurement.LabelText.Length() * TextHeight * 0.6f * (float)_DpiScale
                                      : _TextWidth(_Font, theMeasurement.LabelText);

    if ((theMeasurement.IsBroken || theMeasurement.HasWarning || !theMeasurement.LabelSymbol.IsEmpty()) && _SymbolFont.IsNull())
    {
        _SymbolFont = Font_FTFont::FindAndCreate(SymbolFontName, Font_FontAspect_Regular, Font_FTFontParams(pixelSize, 72), Font_StrictLevel_Strict);
    }
    if (theMeasurement.IsBroken || theMeasurement.HasWarning)
    {
        layout.SymbolWidth = _TextWidth(_SymbolFont, NCollection_String(&WarningSymbol, 1));
    }
    if (!theMeasurement.LabelSymbol.IsEmpty())
    {
        layout.LabelSymbolWidth = _TextWidth(_SymbolFont, theMeasurement.LabelSymbol);
    }

    const float gap = (float)(SymbolGap * _DpiScale);
    float contentWidth = layout.TextWidth + (layout.SymbolWidth > 0 ? layout.SymbolWidth + gap : 0.0f)
                         + (layout.LabelSymbolWidth > 0 ? layout.LabelSymbolWidth + gap : 0.0f);
    layout.Width = std::max(contentWidth + 2 * padding, height);
    return layout;
}

//--------------------------------------------------------------------------------------------------

void AISX_MeasurementSet::AddLabelsToBox(Bnd_Box& theBox, const Handle(V3d_View)& theView)
{
    if (theView.IsNull() || theView->Window().IsNull())
        return;

    Standard_Integer width = 0, height = 0;
    theView->Window()->Size(width, height);
    const Handle(Graphic3d_Camera)& camera = theView->Camera();
    const gp_Vec up(camera->Up());
    const gp_Vec right = gp_Vec(camera->Direction()).Crossed(up);

    for (const auto& measurement : _Measurements)
    {
        if (measurement.LabelText.IsEmpty())
            continue;

        const LabelLayout layout = _LabelLayout(measurement);
        const double scale = _ScreenPers(measurement.LabelAnchor)->persistentScale(camera, width, height);
        const gp_Vec halfWidth = right * (layout.Width * 0.5 * scale);
        const gp_Vec halfHeight = up * (layout.Height * 0.5 * scale);
        theBox.Add(measurement.LabelAnchor.Translated(halfWidth + halfHeight));
        theBox.Add(measurement.LabelAnchor.Translated(halfWidth - halfHeight));
        theBox.Add(measurement.LabelAnchor.Translated(-halfWidth + halfHeight));
        theBox.Add(measurement.LabelAnchor.Translated(-halfWidth - halfHeight));
    }
}

//--------------------------------------------------------------------------------------------------

Handle(Graphic3d_TransformPers) AISX_MeasurementSet::_ScreenPers(const gp_Pnt& theAnchor) const
{
    // Screen-aligned and constant size: one unit is one pixel
    return new Graphic3d_TransformPers(Graphic3d_TMF_ZoomRotatePers, theAnchor);
}

//--------------------------------------------------------------------------------------------------

Quantity_Color AISX_MeasurementSet::_ColorOf(const Measurement& theMeasurement) const
{
    if (theMeasurement.IsSelected)
        return _SelectionColor;
    if (theMeasurement.IsBroken)
        return _BrokenColor;
    return myDrawer->Color();
}

//--------------------------------------------------------------------------------------------------

Font_FontAspect AISX_MeasurementSet::_FontAspect() const
{
    return _IsItalic ? Font_FontAspect_BoldItalic : Font_FontAspect_Bold;
}

#pragma endregion

//--------------------------------------------------------------------------------------------------

#pragma region Selection

void AISX_MeasurementSet::ComputeSelection(const Handle(SelectMgr_Selection)& theSelection, const Standard_Integer theMode)
{
    theSelection->Clear();
    if (theMode != 0 && theMode != 1)
        return;

    Handle(SelectMgr_EntityOwner) setOwner;
    if (theMode == 0)
    {
        setOwner = new SelectMgr_EntityOwner(this, 6);
    }

    for (int index = 0; index < MeasurementCount(); index++)
    {
        const auto& measurement = _Measurements[index];
        Handle(SelectMgr_EntityOwner) owner = theMode == 0 ? setOwner : new AISX_MeasurementOwner(this, index, 7);

        for (const auto& segment : measurement.Segments)
        {
            if (segment.Start.Distance(segment.End) > Precision::Confusion())
            {
                theSelection->Add(new Select3D_SensitiveSegment(owner, segment.Start, segment.End));
            }
        }

        for (const auto& polyline : measurement.Polylines)
        {
            for (size_t i = 1; i < polyline.Points.size(); i++)
            {
                if (polyline.Points[i - 1].Distance(polyline.Points[i]) > Precision::Confusion())
                {
                    theSelection->Add(new Select3D_SensitiveSegment(owner, polyline.Points[i - 1], polyline.Points[i]));
                }
            }
        }

        if (!measurement.LabelText.IsEmpty())
        {
            const LabelLayout layout = _LabelLayout(measurement);
            const Graphic3d_Vec2 size(layout.Width, layout.Height);
            TColgp_Array1OfPnt rectangle(1, 5);
            rectangle.SetValue(1, gp_Pnt(-size.x() * 0.5, -size.y() * 0.5, 0));
            rectangle.SetValue(2, gp_Pnt( size.x() * 0.5, -size.y() * 0.5, 0));
            rectangle.SetValue(3, gp_Pnt( size.x() * 0.5,  size.y() * 0.5, 0));
            rectangle.SetValue(4, gp_Pnt(-size.x() * 0.5,  size.y() * 0.5, 0));
            rectangle.SetValue(5, gp_Pnt(-size.x() * 0.5, -size.y() * 0.5, 0));
            Handle(Select3D_SensitiveFace) label = new Select3D_SensitiveFace(owner, rectangle, Select3D_TOS_INTERIOR);
            label->SetTransformPersistence(_ScreenPers(measurement.LabelAnchor));
            theSelection->Add(label);
        }
    }
}

//--------------------------------------------------------------------------------------------------

void AISX_MeasurementSet::HilightOwnerWithColor(const Handle(PrsMgr_PresentationManager)& thePrsMgr, const Handle(Prs3d_Drawer)& theStyle,
                                                const Handle(SelectMgr_EntityOwner)& theOwner)
{
    // Hover: draw the measurement, or all measurements, with wider lines in the highlight colour of the
    // style. The modern highlighter draws into a layer of its own and outlines what it finds there;
    // the classic one is drawn on top, like the measurements themselves. What is selected keeps its
    // selection look: the selected set when it is hovered as a whole, the selected measurement in it.
    Handle(Prs3d_Presentation) prs = GetHilightPresentation(thePrsMgr);
    prs->Clear();
    const Graphic3d_ZLayerId styleLayer = theStyle.IsNull() ? Graphic3d_ZLayerId_Topmost : theStyle->ZLayer();
    prs->SetZLayer(styleLayer > 0 ? styleLayer : Graphic3d_ZLayerId_Topmost);
    const Quantity_Color hoverColor = theStyle.IsNull() ? myDrawer->Color() : theStyle->Color();

    int index = GetMeasurementIndex(theOwner);
    for (int i = 0; i < MeasurementCount(); i++)
    {
        const auto& measurement = _Measurements[i];
        bool keepsSelection = _IsSetSelected && (index < 0 || i == _FocusedIndex);
        if ((index < 0 || index == i) && !keepsSelection)
        {
            _ComputeMeasurement(prs, measurement, true, &hoverColor);
            if (!measurement.LabelText.IsEmpty())
            {
                // Keep the label above the wider lines
                _ComputeLabel(prs, measurement, hoverColor);
            }
        }
    }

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

void AISX_MeasurementSet::HilightSelected(const Handle(PrsMgr_PresentationManager)&, const SelectMgr_SequenceOfOwner& theSeq)
{
    std::vector<bool> selected(_Measurements.size(), false);
    _IsSetSelected = false;
    for (SelectMgr_SequenceOfOwner::Iterator it(theSeq); it.More(); it.Next())
    {
        int index = GetMeasurementIndex(it.Value());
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

void AISX_MeasurementSet::ClearSelected()
{
    __super::ClearSelected();
    _IsSetSelected = false;
    _SetSelected(std::vector<bool>(_Measurements.size(), false));
}

//--------------------------------------------------------------------------------------------------

void AISX_MeasurementSet::SetFocusedMeasurement(int theIndex)
{
    if (_FocusedIndex == theIndex)
        return;

    _FocusedIndex = theIndex;
    if (_IsSetSelected)
    {
        std::vector<bool> selected(_Measurements.size(), false);
        _UpdateSetSelection(selected);
        _SetSelected(selected);
    }
}

//--------------------------------------------------------------------------------------------------

// While the whole set is selected, marks the focused measurement, or all if none is focused.
void AISX_MeasurementSet::_UpdateSetSelection(std::vector<bool>& theSelected) const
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

void AISX_MeasurementSet::_SetSelected(const std::vector<bool>& theSelected)
{
    _SelectedFlags = theSelected;
    bool changed = false;
    for (size_t i = 0; i < _Measurements.size() && i < theSelected.size(); i++)
    {
        if (_Measurements[i].IsSelected != theSelected[i])
        {
            _Measurements[i].IsSelected = theSelected[i];
            changed = true;
        }
    }

    if (changed)
    {
        _Recompute();
    }
}

#pragma endregion
