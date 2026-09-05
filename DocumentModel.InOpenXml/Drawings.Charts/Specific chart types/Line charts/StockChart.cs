namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a stock chart, including series, labels, drop lines, high-low lines, up-down bars, axis identifiers, and extension list.
/// </summary>
[OpenXmlType(typeof(DXDC.StockChart))]
[DataContract]
[XmlRoot("StockChart", Namespace = "DocumentModel.Drawings.Charts")]
public partial class StockChart: ModelElement<DXDC.StockChart>
{
  /// <summary>
  ///   Series displayed in the stock chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.LineChartSeries))]
  public LineChartSeriesList? LineChartSeries
  {
    get => GetElement<LineChartSeriesList, DXDC.LineChartSeries>(ref _LineChartSeries, GetBackstageElement());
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
    get => GetElement<DataLabels, DXDC.DataLabels>(ref _DataLabels, GetBackstageElement());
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
    get => GetElement<DropLines, DXDC.DropLines>(ref _DropLines, GetBackstageElement());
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
    get => GetElement<HighLowLines, DXDC.HighLowLines>(ref _HighLowLines, GetBackstageElement());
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
    get => GetElement<UpDownBars, DXDC.UpDownBars>(ref _UpDownBars, GetBackstageElement());
    set => UpdateField(ref _UpDownBars, value, nameof(UpDownBars));
  }

  private UpDownBars? _UpDownBars;

  /// <summary>
  ///   Identifiers for the axes used in the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.AxisId))]
  public AxisIds? AxisIds
  {
    get => GetElement<AxisIds, DXDC.AxisId>(ref _AxisIds, GetBackstageElement());
    set => UpdateField(ref _AxisIds, value, nameof(AxisIds));
  }

  private AxisIds? _AxisIds;

  /// <summary>
  ///   Extension list for additional chart properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.StockChartExtensionList))]
  public StockChartExtensionList? StockChartExtensionList
  {
    get => GetElement<StockChartExtensionList, DXDC.StockChartExtensionList>(ref _StockChartExtensionList, GetBackstageElement());
    set => UpdateField(ref _StockChartExtensionList, value, nameof(StockChartExtensionList));
  }

  private StockChartExtensionList? _StockChartExtensionList;
}