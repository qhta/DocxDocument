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
    get => _Grouping ??= (Grouping?)GetProperty<Grouping?>(GetBackstageElement()?.Grouping);
    set => UpdateField(ref _Grouping, value, nameof(Grouping));
  }

  private Grouping? _Grouping;

  /// <summary>
  ///   Indicates whether colors should vary between chart series.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.LineChart.VaryColors))]
  public bool? VaryColors
  {
    get => _VaryColors ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.VaryColors);
    set => UpdateField(ref _VaryColors, value, nameof(VaryColors));
  }

  private bool? _VaryColors;

  /// <summary>
  ///   Series displayed in the line chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.LineChartSeries))]
  public LineChartSeriesList? LineChartSeries
  {
    get => _LineChartSeries ??= GetElement<LineChartSeriesList, DXDC.LineChartSeries>(GetBackstageElement());
    set => UpdateField(ref _LineChartSeries, value, nameof(LineChartSeries));
  }

  private LineChartSeriesList? _LineChartSeries;

  /// <summary>
  ///   Data labels configuration for the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.DataLabels))]
  public DataLabels? DataLabels
  {
    get => _DataLabels ??= GetElement<DataLabels, DXDC.DataLabels>(GetBackstageElement());
    set => UpdateField(ref _DataLabels, value, nameof(DataLabels));
  }

  private DataLabels? _DataLabels;

  /// <summary>
  ///   Drop lines configuration for the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.DropLines))]
  public DropLines? DropLines
  {
    get => _DropLines ??= GetElement<DropLines, DXDC.DropLines>(GetBackstageElement());
    set => UpdateField(ref _DropLines, value, nameof(DropLines));
  }

  private DropLines? _DropLines;

  /// <summary>
  ///   High-low lines configuration for the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.HighLowLines))]
  public HighLowLines? HighLowLines
  {
    get => _HighLowLines ??= GetElement<HighLowLines, DXDC.HighLowLines>(GetBackstageElement());
    set => UpdateField(ref _HighLowLines, value, nameof(HighLowLines));
  }

  private HighLowLines? _HighLowLines;

  /// <summary>
  ///   Up-down bars configuration for the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.UpDownBars))]
  public UpDownBars? UpDownBars
  {
    get => _UpDownBars ??= GetElement<UpDownBars, DXDC.UpDownBars>(GetBackstageElement());
    set => UpdateField(ref _UpDownBars, value, nameof(UpDownBars));
  }

  private UpDownBars? _UpDownBars;

  /// <summary>
  ///   Indicates whether markers are shown for data points.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ShowMarker))]
  public bool? ShowMarker
  {
    get => _ShowMarker ??= GetElement<bool, DXDC.ShowMarker>(GetBackstageElement());
    set => UpdateField(ref _ShowMarker, value, nameof(ShowMarker));
  }

  private bool? _ShowMarker;

  /// <summary>
  ///   Indicates whether the lines are smoothed.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Smooth))]
  public bool? Smooth
  {
    get => _Smooth ??= GetElement<bool, DXDC.Smooth>(GetBackstageElement());
    set => UpdateField(ref _Smooth, value, nameof(Smooth));
  }

  private bool? _Smooth;

  /// <summary>
  ///   Identifiers for the axes used in the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.AxisId))]
  public AxisIds? AxisIds
  {
    get => _AxisIds ??= GetElement<AxisIds, DXDC.AxisId>(GetBackstageElement());
    set => UpdateField(ref _AxisIds, value, nameof(AxisIds));
  }

  private AxisIds? _AxisIds;

  /// <summary>
  ///   Extension list for additional chart properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.LineChartExtensionList))]
  public LineChartExtensionList? LineChartExtensionList
  {
    get => _LineChartExtensionList ??=
      GetElement<LineChartExtensionList, DXDC.LineChartExtensionList>(GetBackstageElement());
    set => UpdateField(ref _LineChartExtensionList, value, nameof(LineChartExtensionList));
  }

  private LineChartExtensionList? _LineChartExtensionList;
}