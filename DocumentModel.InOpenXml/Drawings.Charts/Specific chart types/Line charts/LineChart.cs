namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a line chart, including grouping, color variation, series, labels, drop lines, high-low lines, up-down bars, marker and smoothing options, axis identifiers, and extension list.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.DataLabels</description></item>
/// <item><description>DocumentModel.Drawings.Charts.DropLines</description></item>
/// <item><description>DocumentModel.Drawings.Charts.HighLowLines</description></item>
/// <item><description>DocumentModel.Drawings.Charts.LineChartSeries</description></item>
/// <item><description>DocumentModel.Drawings.Charts.UpDownBars</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.LineChart))]
[DataContract]
[XmlRoot("LineChart", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(PlotArea))]
public partial class LineChart: ModelElement<DXDC.LineChart>, AbstractChart
{
  /// <summary>
  ///   Specifies the grouping type for the line chart.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.LineChart.Grouping))]
  public Grouping? Grouping
  {
    get => GetProperty<Grouping>(ref _Grouping, GetBackstageObject()?.Grouping);
    set => SetProperty(ref _Grouping, value);
  }
  private Grouping? _Grouping;

  /// <summary>
  ///   Indicates whether colors should vary between chart series.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.LineChart.VaryColors))]
  public bool? VaryColors
  {
    get => GetProperty<bool>(ref _VaryColors, GetBackstageObject()?.VaryColors);
    set => SetProperty(ref _VaryColors, value);
  }
  private bool? _VaryColors;

  /// <summary>
  ///   Series displayed in the line chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.LineChartSeries))]
  public LineChartSeriesList? LineChartSeries
  {
    get => GetElement<LineChartSeriesList, DXDC.LineChartSeries>(ref _LineChartSeries, GetBackstageObject());
    set => SetProperty(ref _LineChartSeries, value);
  }
  private LineChartSeriesList? _LineChartSeries;

  /// <summary>
  ///   Data labels configuration for the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.DataLabels))]
  public DataLabels? DataLabels
  {
    get => GetElement<DataLabels, DXDC.DataLabels>(ref _DataLabels, GetBackstageObject());
    set => SetProperty(ref _DataLabels, value);
  }
  private DataLabels? _DataLabels;

  /// <summary>
  ///   Drop lines configuration for the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.DropLines))]
  public DropLines? DropLines
  {
    get => GetElement<DropLines, DXDC.DropLines>(ref _DropLines, GetBackstageObject());
    set => SetProperty(ref _DropLines, value);
  }
  private DropLines? _DropLines;

  /// <summary>
  ///   High-low lines configuration for the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.HighLowLines))]
  public HighLowLines? HighLowLines
  {
    get => GetElement<HighLowLines, DXDC.HighLowLines>(ref _HighLowLines, GetBackstageObject());
    set => SetProperty(ref _HighLowLines, value);
  }
  private HighLowLines? _HighLowLines;

  /// <summary>
  ///   Up-down bars configuration for the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.UpDownBars))]
  public UpDownBars? UpDownBars
  {
    get => GetElement<UpDownBars, DXDC.UpDownBars>(ref _UpDownBars, GetBackstageObject());
    set => SetProperty(ref _UpDownBars, value);
  }
  private UpDownBars? _UpDownBars;

  /// <summary>
  ///   Indicates whether markers are shown for data points.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ShowMarker))]
  public bool? ShowMarker
  {
    get => GetElement<bool?, DXDC.ShowMarker>(ref _ShowMarker, GetBackstageObject());
    set => SetProperty(ref _ShowMarker, value);
  }
  private bool? _ShowMarker;

  /// <summary>
  ///   Indicates whether the lines are smoothed.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Smooth))]
  public bool? Smooth
  {
    get => GetElement<bool?, DXDC.Smooth>(ref _Smooth, GetBackstageObject());
    set => SetProperty(ref _Smooth, value);
  }
  private bool? _Smooth;

  /// <summary>
  ///   Identifiers for the axes used in the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.AxisId))]
  public AxisIds? AxisIds
  {
    get => GetElement<AxisIds, DXDC.AxisId>(ref _AxisIds, GetBackstageObject());
    set => SetProperty(ref _AxisIds, value);
  }
  private AxisIds? _AxisIds;

  /// <summary>
  ///   Extension list for additional chart properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.LineChartExtensionList))]
  public LineChartExtensionList? LineChartExtensionList
  {
    get => GetElement<LineChartExtensionList, DXDC.LineChartExtensionList>(ref _LineChartExtensionList, GetBackstageObject());
    set => SetProperty(ref _LineChartExtensionList, value);
  }
  private LineChartExtensionList? _LineChartExtensionList;
}
