namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a radar chart, including style, color variation, series, labels, axis identifiers, and extension list.
/// </summary>
[OpenXmlType(typeof(DXDC.RadarChart))]
[DataContract]
[XmlRoot("RadarChart", Namespace = "DocumentModel.Drawings.Charts")]
public partial class RadarChart: ModelElement<DXDC.RadarChart>, AbstractChart
{
  /// <summary>
  ///   GroupStyle of the radar chart.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.RadarChart.RadarStyle))]
  public RadarStyle? RadarStyle
  {
    get => _RadarStyle ??= (RadarStyle?)GetProperty<RadarStyle?>(GetBackstageElement()?.RadarStyle);
    set => UpdateField(ref _RadarStyle, value, nameof(RadarStyle));
  }

  private RadarStyle? _RadarStyle;

  /// <summary>
  ///   Indicates whether colors should vary between chart series.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.RadarChart.VaryColors))]
  public bool? VaryColors
  {
    get => _VaryColors ??= GetValueProperty<bool>(GetBackstageElement()?.VaryColors);
    set => UpdateField(ref _VaryColors, value, nameof(VaryColors));
  }

  private bool? _VaryColors;

  /// <summary>
  ///   Series displayed in the radar chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.RadarChartSeries))]
  public RadarChartSeriesList? RadarChartSeries
  {
    get => _RadarChartSeries ??= GetElement<RadarChartSeriesList, DXDC.RadarChartSeries>(GetBackstageElement());
    set => UpdateField(ref _RadarChartSeries, value, nameof(RadarChartSeries));
  }

  private RadarChartSeriesList? _RadarChartSeries;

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
  [OpenXmlElement(typeof(DXDC.RadarChartExtensionList))]
  public RadarChartExtensionList? RadarChartExtensionList
  {
    get => _RadarChartExtensionList ??=
      GetElement<RadarChartExtensionList, DXDC.RadarChartExtensionList>(GetBackstageElement());
    set => UpdateField(ref _RadarChartExtensionList, value, nameof(RadarChartExtensionList));
  }

  private RadarChartExtensionList? _RadarChartExtensionList;
}