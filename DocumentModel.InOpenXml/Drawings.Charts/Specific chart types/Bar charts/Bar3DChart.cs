namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a 3D bar chart, including direction, grouping, color variation, series, labels, gap settings, shape, axis identifiers, and extension list.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.BarChartSeries</description></item>
/// <item><description>DocumentModel.Drawings.Charts.DataLabels</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.Bar3DChart))]
[DataContract]
[XmlRoot("Bar3DChart", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(PlotArea))]
public partial class Bar3DChart: ModelElement<DXDC.Bar3DChart>
{
  /// <summary>
  ///   Direction of the bars in the chart.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Bar3DChart.BarDirection))]
  public BarDirection? BarDirection
  {
    get => GetProperty<BarDirection>(ref _BarDirection, GetBackstageObject()?.BarDirection);
    set => SetProperty(ref _BarDirection, value);
  }
  private BarDirection? _BarDirection;

  /// <summary>
  ///   Grouping type for the bars in the chart.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Bar3DChart.BarGrouping))]
  public BarGrouping? BarGrouping
  {
    get => GetProperty<BarGrouping>(ref _BarGrouping, GetBackstageObject()?.BarGrouping);
    set => SetProperty(ref _BarGrouping, value);
  }
  private BarGrouping? _BarGrouping;

  /// <summary>
  ///   Indicates whether colors should vary between chart series.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Bar3DChart.VaryColors))]
  public bool? VaryColors
  {
    get => GetProperty<bool>(ref _VaryColors, GetBackstageObject()?.VaryColors);
    set => SetProperty(ref _VaryColors, value);
  }
  private bool? _VaryColors;

  /// <summary>
  ///   Collection of bar chart series displayed in the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.BarChartSeries))]
  public BarChartSeriesList? BarChartSeries
  {
    get => GetElement<BarChartSeriesList, DXDC.BarChartSeries>(ref _BarChartSeries, GetBackstageObject());
    set => SetProperty(ref _BarChartSeries, value);
  }
  private BarChartSeriesList? _BarChartSeries;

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
  ///   Width of the gap between bars.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.GapWidth))]
  public UInt16? GapWidth
  {
    get => GetElement<UInt16?, DXDC.GapWidth>(ref _GapWidth, GetBackstageObject());
    set => SetProperty(ref _GapWidth, value);
  }
  private UInt16? _GapWidth;

  /// <summary>
  ///   Depth of the gap between bars in 3D.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.GapDepth))]
  public UInt16? GapDepth
  {
    get => GetElement<UInt16?, DXDC.GapDepth>(ref _GapDepth, GetBackstageObject());
    set => SetProperty(ref _GapDepth, value);
  }
  private UInt16? _GapDepth;

  /// <summary>
  ///   Shape type for the bars in the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Shape))]
  public Shape? Shape
  {
    get => GetElement<Shape?, DXDC.Shape>(ref _Shape, GetBackstageObject());
    set => SetProperty(ref _Shape, value);
  }
  private Shape? _Shape;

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
  [OpenXmlElement(typeof(DXDC.Bar3DChartExtensionList))]
  public Bar3DChartExtensionList? Bar3DChartExtensionList
  {
    get => GetElement<Bar3DChartExtensionList, DXDC.Bar3DChartExtensionList>(ref _Bar3DChartExtensionList, GetBackstageObject());
    set => SetProperty(ref _Bar3DChartExtensionList, value);
  }
  private Bar3DChartExtensionList? _Bar3DChartExtensionList;
}
