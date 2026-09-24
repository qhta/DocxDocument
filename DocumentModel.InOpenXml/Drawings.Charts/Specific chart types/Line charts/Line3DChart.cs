namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents a 3D line chart, including grouping, color variation, series, labels, drop lines, gap depth, axis identifiers, and extension list.
/// </summary>
[DataContract]
[XmlRoot("Line3DChart", Namespace = "DocumentModel.Drawings.Charts")]
public partial class Line3DChart : ModelElement<DXDC.Line3DChart>
{
  /// <summary>
  ///   Specifies the grouping type for the 3D line chart.
  /// </summary>
  public Grouping? Grouping
  {
    get => GetProperty(ref _Grouping);
    set => SetProperty(ref _Grouping, value);
  }
  private Grouping? _Grouping;
  /// <summary>
  ///   Indicates whether colors should vary between chart series.
  /// </summary>
  public bool? VaryColors
  {
    get => GetProperty(ref _VaryColors);
    set => SetProperty(ref _VaryColors, value);
  }
  private bool? _VaryColors;
  /// <summary>
  ///   Series displayed in the 3D line chart.
  /// </summary>
  public LineChartSeriesList? LineChartSeries
  {
    get => GetProperty(ref _LineChartSeries);
    set => SetProperty(ref _LineChartSeries, value);
  }
  private LineChartSeriesList? _LineChartSeries;
  /// <summary>
  ///   Data labels configuration for the chart.
  /// </summary>
  public DataLabels? DataLabels
  {
    get => GetProperty(ref _DataLabels);
    set => SetProperty(ref _DataLabels, value);
  }
  private DataLabels? _DataLabels;
  /// <summary>
  ///   Drop lines configuration for the chart.
  /// </summary>
  public DropLines? DropLines
  {
    get => GetProperty(ref _DropLines);
    set => SetProperty(ref _DropLines, value);
  }
  private DropLines? _DropLines;
  /// <summary>
  ///   Gap depth value for the 3D line chart.
  /// </summary>
  public UInt16? GapDepth
  {
    get => GetProperty(ref _GapDepth);
    set => SetProperty(ref _GapDepth, value);
  }
  private UInt16? _GapDepth;
  /// <summary>
  ///   Identifiers for the axes used in the chart.
  /// </summary>
  public AxisIds? AxisIds
  {
    get => GetProperty(ref _AxisIds);
    set => SetProperty(ref _AxisIds, value);
  }
  private AxisIds? _AxisIds;
  /// <summary>
  ///   Extension list for additional chart properties.
  /// </summary>
  public Line3DChartExtensionList? Line3DChartExtensionList
  {
    get => GetProperty(ref _Line3DChartExtensionList);
    set => SetProperty(ref _Line3DChartExtensionList, value);
  }
  private Line3DChartExtensionList? _Line3DChartExtensionList;
}