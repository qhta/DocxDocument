namespace DocumentModel.Drawings.ChartsStyle;
/// <summary>
/// Represents the overall style configuration for a chart, including axes, areas, data points, labels, and other chart elements.
/// </summary>
[DataContract]
[XmlRoot("ChartStyle", Namespace = "DocumentModel.Drawings.ChartsStyle")]
public partial class ChartStyle: ModelElement<DXO13DCS.ChartStyle>
{
  /// <summary>
  /// Unique identifier for the chart style.
  /// </summary>
  public UInt32? Id
  {
    get => GetProperty(ref _Id);
    set => SetProperty(ref _Id, value);
  }
  private UInt32? _Id;
  /// <summary>
  /// GroupStyle settings for the chart's axis title.
  /// </summary>
  public AxisTitle? AxisTitle
  {
    get => GetProperty(ref _AxisTitle);
    set => SetProperty(ref _AxisTitle, value);
  }
  private AxisTitle? _AxisTitle;
  /// <summary>
  /// GroupStyle settings for the category axis.
  /// </summary>
  public CategoryAxis? CategoryAxis
  {
    get => GetProperty(ref _CategoryAxis);
    set => SetProperty(ref _CategoryAxis, value);
  }
  private CategoryAxis? _CategoryAxis;
  /// <summary>
  /// GroupStyle settings for the chart area background and border.
  /// </summary>
  public ChartArea? ChartArea
  {
    get => GetProperty(ref _ChartArea);
    set => SetProperty(ref _ChartArea, value);
  }
  private ChartArea? _ChartArea;
  /// <summary>
  /// GroupStyle settings for data labels.
  /// </summary>
  public DataLabel? DataLabel
  {
    get => GetProperty(ref _DataLabel);
    set => SetProperty(ref _DataLabel, value);
  }
  private DataLabel? _DataLabel;
  /// <summary>
  /// GroupStyle settings for data label callouts.
  /// </summary>
  public DataLabelCallout? DataLabelCallout
  {
    get => GetProperty(ref _DataLabelCallout);
    set => SetProperty(ref _DataLabelCallout, value);
  }
  private DataLabelCallout? _DataLabelCallout;
  /// <summary>
  /// GroupStyle settings for individual data points.
  /// </summary>
  public DataPoint? DataPoint
  {
    get => GetProperty(ref _DataPoint);
    set => SetProperty(ref _DataPoint, value);
  }
  private DataPoint? _DataPoint;
  /// <summary>
  /// GroupStyle settings for 3D data points.
  /// </summary>
  public DataPoint3D? DataPoint3D
  {
    get => GetProperty(ref _DataPoint3D);
    set => SetProperty(ref _DataPoint3D, value);
  }
  private DataPoint3D? _DataPoint3D;
  /// <summary>
  /// GroupStyle settings for lines connecting data points.
  /// </summary>
  public DataPointLine? DataPointLine
  {
    get => GetProperty(ref _DataPointLine);
    set => SetProperty(ref _DataPointLine, value);
  }
  private DataPointLine? _DataPointLine;
  /// <summary>
  /// GroupStyle settings for data point markers.
  /// </summary>
  public DataPointMarker? DataPointMarker
  {
    get => GetProperty(ref _DataPointMarker);
    set => SetProperty(ref _DataPointMarker, value);
  }
  private DataPointMarker? _DataPointMarker;
  /// <summary>
  /// Layout properties for data point markers.
  /// </summary>
  public MarkerLayoutProperties? MarkerLayoutProperties
  {
    get => GetProperty(ref _MarkerLayoutProperties);
    set => SetProperty(ref _MarkerLayoutProperties, value);
  }
  private MarkerLayoutProperties? _MarkerLayoutProperties;
  /// <summary>
  /// GroupStyle settings for wireframe data points.
  /// </summary>
  public DataPointWireframe? DataPointWireframe
  {
    get => GetProperty(ref _DataPointWireframe);
    set => SetProperty(ref _DataPointWireframe, value);
  }
  private DataPointWireframe? _DataPointWireframe;
  /// <summary>
  /// GroupStyle settings for the data table.
  /// </summary>
  public DataTableStyle? DataTableStyle
  {
    get => GetProperty(ref _DataTableStyle);
    set => SetProperty(ref _DataTableStyle, value);
  }
  private DataTableStyle? _DataTableStyle;
  /// <summary>
  /// GroupStyle settings for down bars in the chart.
  /// </summary>
  public DownBar? DownBar
  {
    get => GetProperty(ref _DownBar);
    set => SetProperty(ref _DownBar, value);
  }
  private DownBar? _DownBar;
  /// <summary>
  /// GroupStyle settings for drop lines in the chart.
  /// </summary>
  public DropLine? DropLine
  {
    get => GetProperty(ref _DropLine);
    set => SetProperty(ref _DropLine, value);
  }
  private DropLine? _DropLine;
  /// <summary>
  /// GroupStyle settings for error bars in the chart.
  /// </summary>
  public ErrorBar? ErrorBar
  {
    get => GetProperty(ref _ErrorBar);
    set => SetProperty(ref _ErrorBar, value);
  }
  private ErrorBar? _ErrorBar;
  /// <summary>
  /// GroupStyle settings for the chart floor.
  /// </summary>
  public IFloor? Floor
  {
    get => GetProperty(ref _Floor);
    set => SetProperty(ref _Floor, value);
  }
  private IFloor? _Floor;
  /// <summary>
  /// GroupStyle settings for major gridlines.
  /// </summary>
  public GridlineMajor? GridlineMajor
  {
    get => GetProperty(ref _GridlineMajor);
    set => SetProperty(ref _GridlineMajor, value);
  }
  private GridlineMajor? _GridlineMajor;
  /// <summary>
  /// GroupStyle settings for minor gridlines.
  /// </summary>
  public GridlineMinor? GridlineMinor
  {
    get => GetProperty(ref _GridlineMinor);
    set => SetProperty(ref _GridlineMinor, value);
  }
  private GridlineMinor? _GridlineMinor;
  /// <summary>
  /// GroupStyle settings for high-low lines.
  /// </summary>
  public HiLoLine? HiLoLine
  {
    get => GetProperty(ref _HiLoLine);
    set => SetProperty(ref _HiLoLine, value);
  }
  private HiLoLine? _HiLoLine;
  /// <summary>
  /// GroupStyle settings for leader lines.
  /// </summary>
  public LeaderLine? LeaderLine
  {
    get => GetProperty(ref _LeaderLine);
    set => SetProperty(ref _LeaderLine, value);
  }
  private LeaderLine? _LeaderLine;
  /// <summary>
  /// GroupStyle settings for the chart legend.
  /// </summary>
  public LegendStyle? LegendStyle
  {
    get => GetProperty(ref _LegendStyle);
    set => SetProperty(ref _LegendStyle, value);
  }
  private LegendStyle? _LegendStyle;
  /// <summary>
  /// GroupStyle settings for the plot area.
  /// </summary>
  public PlotArea? PlotArea
  {
    get => GetProperty(ref _PlotArea);
    set => SetProperty(ref _PlotArea, value);
  }
  private PlotArea? _PlotArea;
  /// <summary>
  /// GroupStyle settings for the 3D plot area.
  /// </summary>
  public PlotArea3D? PlotArea3D
  {
    get => GetProperty(ref _PlotArea3D);
    set => SetProperty(ref _PlotArea3D, value);
  }
  private PlotArea3D? _PlotArea3D;
  /// <summary>
  /// GroupStyle settings for the series axis.
  /// </summary>
  public SeriesAxis? SeriesAxis
  {
    get => GetProperty(ref _SeriesAxis);
    set => SetProperty(ref _SeriesAxis, value);
  }
  private SeriesAxis? _SeriesAxis;
  /// <summary>
  /// GroupStyle settings for series lines.
  /// </summary>
  public SeriesLine? SeriesLine
  {
    get => GetProperty(ref _SeriesLine);
    set => SetProperty(ref _SeriesLine, value);
  }
  private SeriesLine? _SeriesLine;
  /// <summary>
  /// GroupStyle settings for the chart title.
  /// </summary>
  public TitleStyle? TitleStyle
  {
    get => GetProperty(ref _TitleStyle);
    set => SetProperty(ref _TitleStyle, value);
  }
  private TitleStyle? _TitleStyle;
  /// <summary>
  /// GroupStyle settings for trendlines.
  /// </summary>
  public TrendlineStyle? TrendlineStyle
  {
    get => GetProperty(ref _TrendlineStyle);
    set => SetProperty(ref _TrendlineStyle, value);
  }
  private TrendlineStyle? _TrendlineStyle;
  /// <summary>
  /// GroupStyle settings for trendline labels.
  /// </summary>
  public TrendlineLabel? TrendlineLabel
  {
    get => GetProperty(ref _TrendlineLabel);
    set => SetProperty(ref _TrendlineLabel, value);
  }
  private TrendlineLabel? _TrendlineLabel;
  /// <summary>
  /// GroupStyle settings for up bars in the chart.
  /// </summary>
  public UpBar? UpBar
  {
    get => GetProperty(ref _UpBar);
    set => SetProperty(ref _UpBar, value);
  }
  private UpBar? _UpBar;
  /// <summary>
  /// GroupStyle settings for the value axis.
  /// </summary>
  public ValueAxis? ValueAxis
  {
    get => GetProperty(ref _ValueAxis);
    set => SetProperty(ref _ValueAxis, value);
  }
  private ValueAxis? _ValueAxis;
  /// <summary>
  /// GroupStyle settings for the chart wall.
  /// </summary>
  public Wall? Wall
  {
    get => GetProperty(ref _Wall);
    set => SetProperty(ref _Wall, value);
  }
  private Wall? _Wall;
}