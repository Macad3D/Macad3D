using Macad.Occt;

namespace Macad.Exchange.Svg;

internal abstract class SvgExporterBase
{
    #region Helper

    bool _AreEqual(Pnt2d first, Pnt2d second)
    {
        return first.IsEqual(second, 0.0001);
    }

    //--------------------------------------------------------------------------------------------------
        
    public static double DotsPerInch { get; set; } = 96.0;
    public static bool TagGroupsAsLayers { get; set; } = false;

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Paths

    protected void InitPathExport()
    {
        CurrentPath = new SvgDomPath() {Style = CurrentStyle};
        _IsSubPathOpen = false;
        _SubPathStartIndex = 0;
    }

    //--------------------------------------------------------------------------------------------------

    protected void AddToPath(SvgPathSegment segment)
    {
        if (CurrentPath == null)
        {
            InitPathExport();
        }

        // If Segment-Start does not match current subpath end...
        if (!_IsSubPathOpen || !_AreEqual(_PathPosition, segment.Start))
        {
            if (_IsSubPathOpen && _AreEqual(_PathStart, segment.End))
            {
                // Segment-End matches path start, but Segment-Start
                // not to current subpath end, so insert on top
                CurrentPath.Segments.Insert(_SubPathStartIndex + 1, segment);
                CurrentPath.Segments[_SubPathStartIndex] = new SvgPathSegMoveto(segment.Start);
                _PathStart = segment.Start;
                return;
            }

            // No subpath is open, or both Segment-Points do not match
            // to any side of it. Start new subpath
            ClosePath();
            _SubPathStartIndex = CurrentPath.Segments.Count;
            CurrentPath.Segments.Add(new SvgPathSegMoveto(segment.Start));
            _PathStart = segment.Start;
            _IsSubPathOpen = true;
        }

        // Append to current / just created subpath
        _PathPosition = segment.End;
        CurrentPath.Segments.Add(segment);
    }

    //--------------------------------------------------------------------------------------------------

    protected void ClosePath()
    {
        if (_IsSubPathOpen && _AreEqual(_PathStart, _PathPosition))
        {
            CurrentPath.Segments.Add(new SvgPathSegClosePath());
        }
        _IsSubPathOpen = false;
    }

    //--------------------------------------------------------------------------------------------------

    protected SvgDomPath FinalizePath()
    {
        ClosePath();

        SvgDomPath path = CurrentPath;
        if (path?.Segments.Count > 0)
        {
            CurrentDomGroup.Children.Add(path);
        }
        CurrentPath = null;
        return path;
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Members

    protected SvgDomGroup CurrentDomGroup;
    protected SvgDomPath CurrentPath;
    protected SvgStyle CurrentStyle;
    bool _IsSubPathOpen;
    Pnt2d _PathStart;       // Only valid if subpath is open
    Pnt2d _PathPosition;    // Only valid if subpath is open
    int _SubPathStartIndex;

    #endregion
}