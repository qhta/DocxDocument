namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a scatter chart, including style, color variation, series, labels, axis identifiers, and extension list.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.DataLabels</description></item>
/// <item><description>DocumentModel.Drawings.Charts.ScatterChartSeries</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.ScatterChart))]
[DataContract]
[XmlRoot("ScatterChart", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(PlotArea))]
public partial class ScatterChart: ModelElement<DXDC.ScatterChart>, AbstractChart
{
  /// <summary>
  ///   GroupStyle of the scatter chart.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ScatterChart.ScatterStyle))]
  public ScatterStyle? ScatterStyle
  {
    get => GetProperty<ScatterStyle>(ref _ScatterStyle, GetBackstageObject()?.ScatterStyle);
    set => SetProperty(ref _ScatterStyle, value);
  }
  private ScatterStyle? _ScatterStyle;

  /// <summary>
  ///   Indicates whether colors should vary between chart series.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ScatterChart.VaryColors))]
  public bool? VaryColors
  {
    get => GetProperty<bool>(ref _VaryColors, GetBackstageObject()?.VaryColors);
    set => SetProperty(ref _VaryColors, value);
  }
  private bool? _VaryColors;

  /// <summary>
  ///   Series displayed in the scatter chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ScatterChartSeries))]
  public ScatterChartSeriesList? ScatterChartSeries
  {
    get => GetElement<ScatterChartSeriesList, DXDC.ScatterChartSeries>(ref _ScatterChartSeries, GetBackstageObject());
    set => SetProperty(ref _ScatterChartSeries, value);
  }
  private ScatterChartSeriesList? _ScatterChartSeries;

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
  [OpenXmlElement(typeof(DXDC.ScatterChartExtensionList))]
  public ScatterChartExtensionList? ScatterChartExtensionList
  {
    get => GetElement<ScatterChartExtensionList, DXDC.ScatterChartExtensionList>(ref _ScatterChartExtensionList, GetBackstageObject());
    set => SetProperty(ref _ScatterChartExtensionList, value);
  }
  private ScatterChartExtensionList? _ScatterChartExtensionList;
}
