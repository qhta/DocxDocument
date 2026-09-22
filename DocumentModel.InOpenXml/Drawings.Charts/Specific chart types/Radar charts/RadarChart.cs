namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a radar chart, including style, color variation, series, labels, axis identifiers, and extension list.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.DataLabels</description></item>
/// <item><description>DocumentModel.Drawings.Charts.RadarChartSeries</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.RadarChart))]
[DataContract]
[XmlRoot("RadarChart", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(PlotArea))]
public partial class RadarChart: ModelElement<DXDC.RadarChart>, AbstractChart
{
  /// <summary>
  ///   GroupStyle of the radar chart.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.RadarChart.RadarStyle))]
  public RadarStyle? RadarStyle
  {
    get => GetProperty(ref _RadarStyle);
    set => SetProperty(ref _RadarStyle, value);
  }
  private RadarStyle? _RadarStyle;

  /// <summary>
  ///   Indicates whether colors should vary between chart series.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.RadarChart.VaryColors))]
  public bool? VaryColors
  {
    get => GetProperty(ref _VaryColors);
    set => SetProperty(ref _VaryColors, value);
  }
  private bool? _VaryColors;

  /// <summary>
  ///   Series displayed in the radar chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.RadarChartSeries))]
  public RadarChartSeriesList? RadarChartSeries
  {
    get => GetProperty(ref _RadarChartSeries);
    set => SetProperty(ref _RadarChartSeries, value);
  }
  private RadarChartSeriesList? _RadarChartSeries;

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
  [OpenXmlElement(typeof(DXDC.RadarChartExtensionList))]
  public RadarChartExtensionList? RadarChartExtensionList
  {
    get => GetProperty(ref _RadarChartExtensionList);
    set => SetProperty(ref _RadarChartExtensionList, value);
  }
  private RadarChartExtensionList? _RadarChartExtensionList;
}

