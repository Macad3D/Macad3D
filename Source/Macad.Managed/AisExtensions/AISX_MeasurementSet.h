#pragma once

#include <vector>

//--------------------------------------------------------------------------------------------------

// Selection owner of a single measurement (selection mode 1).
class AISX_MeasurementOwner : public SelectMgr_EntityOwner
{
public:
    AISX_MeasurementOwner(const Handle(SelectMgr_SelectableObject)& theSelObj, int theIndex, int thePriority)
        : SelectMgr_EntityOwner(theSelObj, thePriority)
        , _Index(theIndex)
    {}

    int Index() const { return _Index; }

    DEFINE_STANDARD_RTTIEXT(AISX_MeasurementOwner, SelectMgr_EntityOwner)

private:
    int _Index;
};

//--------------------------------------------------------------------------------------------------

// Draws the dimension geometry of all measurements of a measurement set, always on top of the model.
// The object itself draws everything faded and dashed, on a layer without depth test that is drawn
// after the model; its Z layer is set with SetZLayer, Topmost by default. Its child draws everything
// solid on the Top layer, which is drawn later and depth-tested against the model. Where both are
// drawn, the solid part covers the faded one, so only the parts hidden behind the model stay faded.
class AISX_MeasurementSet : public AIS_InteractiveObject
{
public:
    enum LineKind
    {
        Extension = 0,
        Dimension = 1,
        Leader = 2,
        Construction = 3
    };

    AISX_MeasurementSet();

    //--------------------------------------------------------------------------------------------------

    void ClearMeasurements();
    int AddMeasurement();
    void AddSegment(int theIndex, const gp_Pnt& theStart, const gp_Pnt& theEnd, LineKind theKind);
    void AddDot(int theIndex, const gp_Pnt& thePoint);
    void AddPolyline(int theIndex, const std::vector<gp_Pnt>& thePoints, LineKind theKind);
    void SetLabel(int theIndex, const gp_Pnt& theAnchor, const TCollection_ExtendedString& theText, bool theIsOriginalSize, bool theIsOverridden);
    void SetBroken(int theIndex, bool theIsBroken);
    void SetWarning(int theIndex, bool theHasWarning);
    void SetLabelSymbol(int theIndex, const TCollection_ExtendedString& theSymbol);
    int MeasurementCount() const { return (int)_Measurements.size(); }

    void SetColor(const Quantity_Color& theColor) override;
    void SetZLayer(const Graphic3d_ZLayerId theLayerId) override;
    void SetSelectionColor(const Quantity_Color& theColor);
    void SetBrokenColor(const Quantity_Color& theColor);
    void SetTextColor(const Quantity_Color& theColor);
    void SetItalic(bool theIsItalic);
    void SetDpiScale(double theScale);

    //! While the whole set is selected, only this measurement is drawn selected; -1 draws all selected.
    void SetFocusedMeasurement(int theIndex);
    int FocusedMeasurement() const { return _FocusedIndex; }

    static int GetMeasurementIndex(const Handle(SelectMgr_EntityOwner)& theOwner);

    //! Adds the corners of the labels to a box. The labels have a constant size in pixels,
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

    Standard_Boolean AcceptDisplayMode(const Standard_Integer theMode) const override
    {
        return theMode == 0;
    }

    Standard_Integer Signature() const override
    {
        return 1; /* Measurement set */
    }

    AIS_KindOfInteractive Type() const override
    {
        return AIS_KOI_Dimension;
    }

    //--------------------------------------------------------------------------------------------------

    DEFINE_STANDARD_RTTIEXT(AISX_MeasurementSet, AIS_InteractiveObject)

    //--------------------------------------------------------------------------------------------------

private:
    friend class AISX_MeasurementSetSolidPass;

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

    struct Measurement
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
    };

    struct LabelLayout
    {
        float Width = 0;
        float Height = 0;
        float TextWidth = 0;
        float SymbolWidth = 0;
        float LabelSymbolWidth = 0;
    };

    void _ComputePass(const Handle(Prs3d_Presentation)& thePrs, bool theIsSolidPass);
    void _ComputeMeasurement(const Handle(Prs3d_Presentation)& thePrs, const Measurement& theMeasurement, bool theIsSolidPass, const Quantity_Color* theHoverColor);
    void _ComputeLabel(const Handle(Prs3d_Presentation)& thePrs, const Measurement& theMeasurement, const Quantity_Color& theColor);
    LabelLayout _LabelLayout(const Measurement& theMeasurement);
    Handle(Graphic3d_TransformPers) _ScreenPers(const gp_Pnt& theAnchor) const;
    Quantity_Color _ColorOf(const Measurement& theMeasurement) const;
    Font_FontAspect _FontAspect() const;
    void _SetSelected(const std::vector<bool>& theSelected);
    void _UpdateSetSelection(std::vector<bool>& theSelected) const;
    void _Invalidate();
    void _Recompute();

    std::vector<Measurement> _Measurements;
    std::vector<bool> _SelectedFlags;
    Handle(AIS_InteractiveObject) _SolidPass;
    Handle(Font_FTFont) _Font;
    Handle(Font_FTFont) _SymbolFont;
    Quantity_Color _SelectionColor;
    Quantity_Color _BrokenColor;
    Quantity_Color _TextColor;
    bool _IsItalic;
    double _DpiScale;
    int _FocusedIndex;
    bool _IsSetSelected;
};
