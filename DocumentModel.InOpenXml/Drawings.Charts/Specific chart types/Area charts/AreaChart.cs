namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents an area chart, including grouping, color variation, series, labels, drop lines, axis identifiers, and extension list.
/// </summary>
[OpenXmlType(typeof(DXDC.AreaChart))]
[DataContract]
[XmlRoot("AreaChart", Namespace = "DocumentModel.Drawings.Charts")]
public partial class AreaChart: ModelElement<DXDC.AreaChart>
{
  /// <summary>
  ///   Specifies the grouping type for the area chart.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.AreaChart.Grouping))]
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
  [OpenXmlProperty(nameof(DXDC.AreaChart.VaryColors))]
  public bool? VaryColors
  {
    get => GetValueProperty<bool>(ref _VaryColors, GetBackstageElement()?.VaryColors);
    set => UpdateField(ref _VaryColors, value);
  }

  private bool? _VaryColors;

  /// <summary>
  ///   Area chart series displayed in the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.AreaChartSeries))]
  public AreaChartSeriesList? AreaChartSeries
  {
    get => GetElement<AreaChartSeriesList, DXDC.AreaChartSeries>(ref _AreaChartSeries, GetBackstageElement());
    set => UpdateField(ref _AreaChartSeries, value);
  }

  private AreaChartSeriesList? _AreaChartSeries;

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
  [OpenXmlElement(typeof(DXDC.AreaChartExtensionList))]
  public AreaChartExtension? AreaChartExtension
  {
    get => GetElement<AreaChartExtension, DXDC.AreaChartExtensionList>(ref _AreaChartExtension, GetBackstageElement());
    set => UpdateField(ref _AreaChartExtension, value);
  }

  private AreaChartExtension? _AreaChartExtension;
}