namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a stock chart, including series, labels, drop lines, high-low lines, up-down bars, axis identifiers, and extension list.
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
[OpenXmlType(typeof(DXDC.StockChart))]
[DataContract]
[XmlRoot("StockChart", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(PlotArea))]
public partial class StockChart: ModelElement<DXDC.StockChart>
{
  /// <summary>
  ///   Series displayed in the stock chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.LineChartSeries))]
  public LineChartSeriesList? LineChartSeries
  {
    get => GetProperty(ref _LineChartSeries);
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
    get => GetProperty(ref _DataLabels);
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
    get => GetProperty(ref _DropLines);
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
    get => GetProperty(ref _HighLowLines);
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
    get => GetProperty(ref _UpDownBars);
    set => SetProperty(ref _UpDownBars, value);
  }
  private UpDownBars? _UpDownBars;

  /// <summary>
  ///   Identifiers for the axes used in the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.AxisId))]
  public AxisIds? AxisIds
  {
    get => GetProperty(ref _AxisIds);
    set => SetProperty(ref _AxisIds, value);
  }
  private AxisIds? _AxisIds;

  /// <summary>
  ///   Extension list for additional chart properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.StockChartExtensionList))]
  public StockChartExtensionList? StockChartExtensionList
  {
    get => GetProperty(ref _StockChartExtensionList);
    set => SetProperty(ref _StockChartExtensionList, value);
  }
  private StockChartExtensionList? _StockChartExtensionList;
}
