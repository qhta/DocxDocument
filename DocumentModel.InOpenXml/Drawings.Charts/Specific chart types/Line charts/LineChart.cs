namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a line chart, including grouping, color variation, series, labels, drop lines, high-low lines, up-down bars, marker and smoothing options, axis identifiers, and extension list.
/// </summary>
[OpenXmlType(typeof(DXDC.LineChart))]
[DataContract]
[XmlRoot("LineChart", Namespace = "DocumentModel.Drawings.Charts")]
public partial class LineChart: ModelElement<DXDC.LineChart>, AbstractChart
{
  /// <summary>
  ///   Specifies the grouping type for the line chart.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.LineChart.Grouping))]
  public Grouping? Grouping
  {
    get => GetValueProperty<Grouping>(ref _Grouping, GetBackstageElement()?.Grouping);
    set => UpdateField(ref _Grouping, value);
  }

  private Grouping? _Grouping;

  /// <summary>
  ///   Indicates whether colors should vary between chart series.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.LineChart.VaryColors))]
  public bool? VaryColors
  {
    get => GetValueProperty<bool>(ref _VaryColors, GetBackstageElement()?.VaryColors);
    set => UpdateField(ref _VaryColors, value);
  }

  private bool? _VaryColors;

  /// <summary>
  ///   Series displayed in the line chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.LineChartSeries))]
  public LineChartSeriesList? LineChartSeries
  {
    get => GetElement<LineChartSeriesList, DXDC.LineChartSeries>(ref _LineChartSeries, GetBackstageElement());
    set => UpdateField(ref _LineChartSeries, value);
  }

  private LineChartSeriesList? _LineChartSeries;

  /// <summary>
  ///   Data labels configuration for the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.DataLabels))]
  public DataLabels? DataLabels
  {
    get => GetElement<DataLabels, DXDC.DataLabels>(ref _DataLabels, GetBackstageElement());
    set => UpdateField(ref _DataLabels, value);
  }

  private DataLabels? _DataLabels;

  /// <summary>
  ///   Drop lines configuration for the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.DropLines))]
  public DropLines? DropLines
  {
    get => GetElement<DropLines, DXDC.DropLines>(ref _DropLines, GetBackstageElement());
    set => UpdateField(ref _DropLines, value);
  }

  private DropLines? _DropLines;

  /// <summary>
  ///   High-low lines configuration for the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.HighLowLines))]
  public HighLowLines? HighLowLines
  {
    get => GetElement<HighLowLines, DXDC.HighLowLines>(ref _HighLowLines, GetBackstageElement());
    set => UpdateField(ref _HighLowLines, value);
  }

  private HighLowLines? _HighLowLines;

  /// <summary>
  ///   Up-down bars configuration for the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.UpDownBars))]
  public UpDownBars? UpDownBars
  {
    get => GetElement<UpDownBars, DXDC.UpDownBars>(ref _UpDownBars, GetBackstageElement());
    set => UpdateField(ref _UpDownBars, value);
  }

  private UpDownBars? _UpDownBars;

  /// <summary>
  ///   Indicates whether markers are shown for data points.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ShowMarker))]
  public bool? ShowMarker
  {
    get => GetElement<bool?, DXDC.ShowMarker>(ref _ShowMarker, GetBackstageElement());
    set => UpdateField(ref _ShowMarker, value);
  }

  private bool? _ShowMarker;

  /// <summary>
  ///   Indicates whether the lines are smoothed.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Smooth))]
  public bool? Smooth
  {
    get => GetElement<bool?, DXDC.Smooth>(ref _Smooth, GetBackstageElement());
    set => UpdateField(ref _Smooth, value);
  }

  private bool? _Smooth;

  /// <summary>
  ///   Identifiers for the axes used in the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.AxisId))]
  public AxisIds? AxisIds
  {
    get => GetElement<AxisIds, DXDC.AxisId>(ref _AxisIds, GetBackstageElement());
    set => UpdateField(ref _AxisIds, value);
  }

  private AxisIds? _AxisIds;

  /// <summary>
  ///   Extension list for additional chart properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.LineChartExtensionList))]
  public LineChartExtensionList? LineChartExtensionList
  {
    get => GetElement<LineChartExtensionList, DXDC.LineChartExtensionList>(ref _LineChartExtensionList, GetBackstageElement());
    set => UpdateField(ref _LineChartExtensionList, value);
  }

  private LineChartExtensionList? _LineChartExtensionList;
}