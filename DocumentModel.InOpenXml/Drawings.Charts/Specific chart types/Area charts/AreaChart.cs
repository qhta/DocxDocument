namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents an area chart, including grouping, color variation, series, labels, drop lines, axis identifiers, and extension list.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.AreaChartSeries</description></item>
/// <item><description>DocumentModel.Drawings.Charts.DataLabels</description></item>
/// <item><description>DocumentModel.Drawings.Charts.DropLines</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.AreaChart))]
[DataContract]
[XmlRoot("AreaChart", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(PlotArea))]
public partial class AreaChart: ModelElement<DXDC.AreaChart>
{
  /// <summary>
  ///   Specifies the grouping type for the area chart.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.AreaChart.Grouping))]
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
  [OpenXmlProperty(nameof(DXDC.AreaChart.VaryColors))]
  public bool? VaryColors
  {
    get => GetProperty<bool>(ref _VaryColors, GetBackstageObject()?.VaryColors);
    set => SetProperty(ref _VaryColors, value);
  }
  private bool? _VaryColors;

  /// <summary>
  ///   Area chart series displayed in the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.AreaChartSeries))]
  public AreaChartSeriesList? AreaChartSeries
  {
    get => GetElement<AreaChartSeriesList, DXDC.AreaChartSeries>(ref _AreaChartSeries, GetBackstageObject());
    set => SetProperty(ref _AreaChartSeries, value);
  }
  private AreaChartSeriesList? _AreaChartSeries;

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
  [OpenXmlElement(typeof(DXDC.AreaChartExtensionList))]
  public AreaChartExtension? AreaChartExtension
  {
    get => GetElement<AreaChartExtension, DXDC.AreaChartExtensionList>(ref _AreaChartExtension, GetBackstageObject());
    set => SetProperty(ref _AreaChartExtension, value);
  }
  private AreaChartExtension? _AreaChartExtension;
}
