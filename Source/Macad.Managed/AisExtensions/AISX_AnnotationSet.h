#pragma once

#include <vector>

//--------------------------------------------------------------------------------------------------

// Selection owner of a single annotation (selection mode 1).
class AISX_AnnotationOwner : public SelectMgr_EntityOwner
{
public:
    AISX_AnnotationOwner(const Handle(SelectMgr_SelectableObject)& theSelObj, int theIndex, int thePriority)
        : SelectMgr_EntityOwner(theSelObj, thePriority)
        , _Index(theIndex)
    {}

    int Index() const { return _Index; }

    DEFINE_STANDARD_RTTIEXT(AISX_AnnotationOwner, SelectMgr_EntityOwner)

private:
    int _Index;
};

//--------------------------------------------------------------------------------------------------

// Draws the geometry of all annotations of an annotation set, always on top of the model.
// The object itself draws everything with dashed lines, on a layer without depth test that is drawn
// after the model; its Z layer is set with SetZLayer, Topmost by default. A child draws everything
// solid on the Top layer, which is drawn later and depth-tested against the model. Where both are
// drawn, the solid part covers the dashed one, so only the lines hidden behind the model stay dashed.
// The elements, like a Number in its border, are drawn by other children, once and always opaque, on a
// layer that is drawn after both; their layer is set with SetElementZLayer. So a leader ends at the outline
// of its element from every side. The hovered elements and those of a set with a selected one have a child of
// their own, drawn after the others of all sets.
class AISX_AnnotationSet : public AIS_InteractiveObject
{
public:
    enum LineKind
    {
        Extension = 0,
        Dimension = 1,
        Leader = 2,
        Construction = 3
    };

    AISX_AnnotationSet();

    //--------------------------------------------------------------------------------------------------

    void ClearAnnotations();
    int AddAnnotation();
    void AddSegment(int theIndex, const gp_Pnt& theStart, const gp_Pnt& theEnd, LineKind theKind);
    void AddDot(int theIndex, const gp_Pnt& thePoint);
    void AddPolyline(int theIndex, const std::vector<gp_Pnt>& thePoints, LineKind theKind);
    void SetLabel(int theIndex, const gp_Pnt& theAnchor, const TCollection_ExtendedString& theText, bool theIsOriginalSize, bool theIsOverridden);
    void SetBroken(int theIndex, bool theIsBroken);
    void SetWarning(int theIndex, bool theHasWarning);
    void SetLabelSymbol(int theIndex, const TCollection_ExtendedString& theSymbol);
    //! Sets a text in a filled border, drawn at the end of the leader or on the point.
    //! The outline is closed, convex and around the origin, in pixels at a DPI scale of 1, y up.
    void SetElement(int theIndex, const gp_Pnt& theAnchor, const TCollection_ExtendedString& theText, const std::vector<gp_XY>& theOutline);
    //! Sets strokes, like those of a Symbol, drawn at the end of the leader or on the point. All of them are in
    //! pixels at a DPI scale of 1, y up. The outline is a filled border as for a text. Without a border, the strokes
    //! have a halo, and the outline is only where the leader ends and what can be picked.
    void SetElement(int theIndex, const gp_Pnt& theAnchor, const std::vector<std::vector<gp_XY>>& theStrokes, const std::vector<gp_XY>& theOutline, bool theHasBorder);
    //! Sets lines of text, like those of a Note, left-aligned in a block around the anchor. The outline is a
    //! rectangle around the origin, in the same units as for the strokes, and a border or not as for them. The
    //! leader ends at the middle of the side of this rectangle that is nearer to its point.
    void SetTextElement(int theIndex, const gp_Pnt& theAnchor, const std::vector<TCollection_ExtendedString>& theLines, double theLineHeight,
                        const std::vector<gp_XY>& theOutline, bool theHasBorder);
    //! Sets a cross of two lines at a point, along two directions in world coordinates, like a Point reference lying
    //! in a face. Its size is the length of a line in pixels at a DPI scale of 1, seen from the front.
    void SetCross(int theIndex, const gp_Pnt& thePoint, const gp_Dir& theFirst, const gp_Dir& theSecond, double theSize);
    //! Sets a cross of two lines at a point that faces the viewer.
    void SetCross(int theIndex, const gp_Pnt& thePoint, double theSize);
    //! The width of an element's text in pixels at a DPI scale of 1.
    float ElementTextWidth(const TCollection_ExtendedString& theText);
    int AnnotationCount() const { return (int)_Annotations.size(); }

    void SetColor(const Quantity_Color& theColor) override;
    void SetZLayer(const Graphic3d_ZLayerId theLayerId) override;
    //! The layer of the elements. An immediate layer without depth test, drawn after the Top layer.
    void SetElementZLayer(const Graphic3d_ZLayerId theLayerId);
    void SetSelectionColor(const Quantity_Color& theColor);
    void SetBrokenColor(const Quantity_Color& theColor);
    void SetTextColor(const Quantity_Color& theColor);
    void SetItalic(bool theIsItalic);
    void SetDpiScale(double theScale);

    //! While the whole set is selected, only this annotation is drawn selected; -1 draws all selected.
    void SetFocusedAnnotation(int theIndex);
    int FocusedAnnotation() const { return _FocusedIndex; }

    static int GetAnnotationIndex(const Handle(SelectMgr_EntityOwner)& theOwner);

    //! Adds the corners of the labels and elements to a box. They have a constant size in pixels,
    //! their size in world units is taken at the current scale of the view.
    void AddLabelsToBox(Bnd_Box& theBox, const Handle(V3d_View)& theView);

    //--------------------------------------------------------------------------------------------------

    void Compute(const Handle(PrsMgr_PresentationManager)& thePrsMgr,
                 const Handle(Prs3d_Presentation)& thePrs, const Standard_Integer theMode) override;
    void ComputeSelection(const Handle(SelectMgr_Selection)& theSelection, const Standard_Integer theMode) override;
    void HilightOwnerWithColor(const Handle(PrsMgr_PresentationManager)& thePrsMgr, const Handle(Prs3d_Drawer)& theStyle,
                               const Handle(SelectMgr_EntityOwner)& theOwner) override;
    void HilightSelected(const Handle(PrsMgr_PresentationManager)& thePrsMgr, const SelectMgr_SequenceOfOwner& theSeq) override;
    void ClearSelected() override;
    void ClearDynamicHighlight(const Handle(PrsMgr_PresentationManager)& thePrsMgr) override;

    Standard_Boolean AcceptDisplayMode(const Standard_Integer theMode) const override
    {
        return theMode == 0;
    }

    Standard_Integer Signature() const override
    {
        return 1; /* Annotation set */
    }

    AIS_KindOfInteractive Type() const override
    {
        return AIS_KOI_Dimension;
    }

    //--------------------------------------------------------------------------------------------------

    DEFINE_STANDARD_RTTIEXT(AISX_AnnotationSet, AIS_InteractiveObject)

    //--------------------------------------------------------------------------------------------------

private:
    friend class AISX_AnnotationSetPass;

    enum class Pass
    {
        Hidden,
        Solid,
        Elements,
        SelectedElements,
        HoveredElements
    };

    struct Segment
    {
        gp_Pnt Start;
        gp_Pnt End;
        LineKind Kind;
    };

    struct Polyline
    {
        std::vector<gp_Pnt> Points;
        LineKind Kind;
    };

    struct Annotation
    {
        std::vector<Segment> Segments;
        std::vector<Polyline> Polylines;
        std::vector<gp_Pnt> Dots;
        gp_Pnt LabelAnchor;
        NCollection_String LabelText;
        NCollection_String LabelSymbol;
        bool IsOriginalSize = false;
        bool IsOverridden = false;
        bool IsBroken = false;
        bool HasWarning = false;
        bool IsSelected = false;
        std::vector<gp_XY> ElementOutline; // Empty without an element
        std::vector<std::vector<gp_XY>> ElementStrokes;
        std::vector<NCollection_String> ElementLines; // Of a block of text
        double ElementLineHeight = 0;
        bool IsLeaderToSide = false; // Whether the leader ends at the middle of a side, not towards the anchor
        bool HasBorder = false; // Whether the outline of the element is drawn and filled
        double CrossSize = 0; // Zero without a cross
        bool IsCrossInFace = false; // Whether the directions of the cross are in the world, not on the screen
        gp_Dir CrossFirst;
        gp_Dir CrossSecond;
        bool IsHovered = false;
        bool IsSeeThrough = false; // The element, while it is hovered and covers its point
    };

    struct LabelLayout
    {
        float Width = 0;
        float Height = 0;
        float TextWidth = 0;
        float SymbolWidth = 0;
        float LabelSymbolWidth = 0;
    };

    void _ComputePass(const Handle(Prs3d_Presentation)& thePrs, Pass thePass);
    void _ComputeAnnotation(const Handle(Prs3d_Presentation)& thePrs, const Annotation& theAnnotation, bool theIsSolidPass, const Quantity_Color* theHoverColor);
    void _ComputeCross(const Handle(Prs3d_Presentation)& thePrs, const Annotation& theAnnotation, const Quantity_Color& theColor, float theLineWidth, bool theIsDashed);
    void _ComputeLabel(const Handle(Prs3d_Presentation)& thePrs, const Annotation& theAnnotation, const Quantity_Color& theColor);
    void _ComputeElement(const Handle(Prs3d_Presentation)& thePrs, const Annotation& theAnnotation, const Quantity_Color& theColor, float theLineWidth, bool theIsSeeThrough);
    void _ComputeElementBorder(const Handle(Prs3d_Presentation)& thePrs, const Annotation& theAnnotation, const Quantity_Color& theColor, float theAlpha, float theLineWidth);
    void _ComputeStrokes(const Handle(Prs3d_Presentation)& thePrs, const Annotation& theAnnotation, const Quantity_Color& theColor, float theAlpha, float theLineWidth);
    void _ComputeElementText(const Handle(Prs3d_Presentation)& thePrs, const Annotation& theAnnotation, const Quantity_Color& theColor, float theAlpha, int theHaloWidth);
    void _ComputeElementWarning(const Handle(Prs3d_Presentation)& thePrs, const Annotation& theAnnotation, float theAlpha);
    void _ComputeDisc(const Handle(Prs3d_Presentation)& thePrs, const gp_Pnt& thePoint, float theRadius, const Quantity_Color& theColor);
    bool _CoversItsPoint(const Annotation& theAnnotation, const Handle(PrsMgr_PresentationManager)& thePrsMgr) const;
    void _SetHovered(const std::vector<bool>& theHovered, const std::vector<bool>& theSeeThrough);
    gp_XY _ElementHalfSize(const Annotation& theAnnotation) const;
    void _EnsureFont();
    LabelLayout _LabelLayout(const Annotation& theAnnotation);
    Graphic3d_BndBox3d _ScreenBox(const Annotation& theAnnotation);
    Handle(Graphic3d_TransformPers) _ScreenPers(const gp_Pnt& theAnchor) const;
    Handle(Graphic3d_TransformPers) _CrossPers(const Annotation& theAnnotation) const;
    std::vector<gp_Pnt> _CrossLines(const Annotation& theAnnotation, bool theIsDashed) const;
    Quantity_Color _ColorOf(const Annotation& theAnnotation) const;
    Font_FontAspect _FontAspect() const;
    void _SetSelected(const std::vector<bool>& theSelected);
    void _UpdateSetSelection(std::vector<bool>& theSelected) const;
    void _SetPassesToUpdate();
    void _Invalidate();
    void _Recompute();

    std::vector<Annotation> _Annotations;
    std::vector<bool> _SelectedFlags;
    Handle(AIS_InteractiveObject) _SolidPass;
    std::vector<Handle(AIS_InteractiveObject)> _ElementPasses;
    Graphic3d_ZLayerId _ElementZLayer;
    Handle(Font_FTFont) _Font;
    Handle(Font_FTFont) _SymbolFont;
    Quantity_Color _SelectionColor;
    Quantity_Color _BrokenColor;
    Quantity_Color _TextColor;
    Quantity_Color _HoverColor;
    bool _IsItalic;
    double _DpiScale;
    int _FocusedIndex;
    bool _IsSetSelected;
};
