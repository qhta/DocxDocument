namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a chart, including title, formatting, 3D view and wall settings, plot area, legend, visibility, blank cell display, and data label options.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.BackWall</description></item>
/// <item><description>DocumentModel.Drawings.Charts.Floor</description></item>
/// <item><description>DocumentModel.Drawings.Charts.Legend</description></item>
/// <item><description>DocumentModel.Drawings.Charts.PivotFormats</description></item>
/// <item><description>DocumentModel.Drawings.Charts.PlotArea</description></item>
/// <item><description>DocumentModel.Drawings.Charts.SideWall</description></item>
/// <item><description>DocumentModel.Drawings.Charts.Title</description></item>
/// <item><description>DocumentModel.Drawings.Charts.View3D</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.Chart))]
[DataContract]
[XmlRoot("Chart", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(ChartSpace))]
public partial class Chart: ModelElement<DXDC.Chart>
{
  /// <summary>
  ///   Title data and formatting for the chart.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Chart.Title))]
  public Title? Title
  {
    get => GetProperty<Title>(ref _Title, GetBackstageObject()?.Title);
    set => SetProperty(ref _Title, value);
  }
  private Title? _Title;

  /// <summary>
  ///   Indicates if the chart automatic title has been deleted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Chart.AutoTitleDeleted))]
  public bool? AutoTitleDeleted
  {
    get => GetProperty<bool>(ref _AutoTitleDeleted, GetBackstageObject()?.AutoTitleDeleted);
    set => SetProperty(ref _AutoTitleDeleted, value);
  }
  private bool? _AutoTitleDeleted;

  /// <summary>
  ///   Pivot chart format persistence data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Chart.PivotFormats))]
  public PivotFormats? PivotFormats
  {
    get => GetProperty<PivotFormats>(ref _PivotFormats, GetBackstageObject()?.PivotFormats);
    set => SetProperty(ref _PivotFormats, value);
  }
  private PivotFormats? _PivotFormats;

  /// <summary>
  ///   3D view settings for the chart.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Chart.View3D))]
  public View3D? View3D
  {
    get => GetProperty<View3D>(ref _View3D, GetBackstageObject()?.View3D);
    set => SetProperty(ref _View3D, value);
  }
  private View3D? _View3D;

  /// <summary>
  ///   3D floor formatting for the chart.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Chart.Floor))]
  public Floor? Floor
  {
    get => GetProperty<Floor>(ref _Floor, GetBackstageObject()?.Floor);
    set => SetProperty(ref _Floor, value);
  }
  private Floor? _Floor;

  /// <summary>
  ///   3D side wall formatting for the chart.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Chart.SideWall))]
  public SideWall? SideWall
  {
    get => GetProperty<SideWall>(ref _SideWall, GetBackstageObject()?.SideWall);
    set => SetProperty(ref _SideWall, value);
  }
  private SideWall? _SideWall;

  /// <summary>
  ///   3D back wall formatting for the chart.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Chart.BackWall))]
  public BackWall? BackWall
  {
    get => GetProperty<BackWall>(ref _BackWall, GetBackstageObject()?.BackWall);
    set => SetProperty(ref _BackWall, value);
  }
  private BackWall? _BackWall;

  /// <summary>
  ///   Plot data and formatting for the chart.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Chart.PlotArea))]
  public PlotArea? PlotArea
  {
    get => GetProperty<PlotArea>(ref _PlotArea, GetBackstageObject()?.PlotArea);
    set => SetProperty(ref _PlotArea, value);
  }
  private PlotArea? _PlotArea;

  /// <summary>
  ///   Legend data and formatting for the chart.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Chart.Legend))]
  public Legend? Legend
  {
    get => GetProperty<Legend>(ref _Legend, GetBackstageObject()?.Legend);
    set => SetProperty(ref _Legend, value);
  }
  private Legend? _Legend;

  /// <summary>
  ///   Indicates if only visible cells are plotted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Chart.PlotVisibleOnly))]
  public bool? PlotVisibleOnly
  {
    get => GetProperty<bool>(ref _PlotVisibleOnly, GetBackstageObject()?.PlotVisibleOnly);
    set => SetProperty(ref _PlotVisibleOnly, value);
  }
  private bool? _PlotVisibleOnly;

  /// <summary>
  ///   Specifies how blank cells are plotted on the chart.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Chart.DisplayBlanksAs))]
  public DisplayBlanksAs? DisplayBlanksAs
  {
    get => GetProperty<DisplayBlanksAs>(ref _DisplayBlanksAs, GetBackstageObject()?.DisplayBlanksAs);
    set => SetProperty(ref _DisplayBlanksAs, value);
  }
  private DisplayBlanksAs? _DisplayBlanksAs;

  /// <summary>
  ///   Indicates if data labels should be rendered over the maximum scale.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Chart.ShowDataLabelsOverMaximum))]
  public bool? ShowDataLabelsOverMaximum
  {
    get => GetProperty<bool>(ref _ShowDataLabelsOverMaximum, GetBackstageObject()?.ShowDataLabelsOverMaximum);
    set => SetProperty(ref _ShowDataLabelsOverMaximum, value);
  }
  private bool? _ShowDataLabelsOverMaximum;
}
