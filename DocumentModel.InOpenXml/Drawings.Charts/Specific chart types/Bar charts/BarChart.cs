namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a bar chart, including direction, grouping, color variation, series, labels, gap settings, overlap, series lines, axis identifiers, and extension list.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.BarChartSeries</description></item>
/// <item><description>DocumentModel.Drawings.Charts.DataLabels</description></item>
/// <item><description>DocumentModel.Drawings.Charts.SeriesLines</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.BarChart))]
[DataContract]
[XmlRoot("BarChart", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(PlotArea))]
public partial class BarChart: ModelElement<DXDC.BarChart>, AbstractChart
{
  /// <summary>
  ///   Direction of the bars in the chart.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.BarChart.BarDirection))]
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
  [OpenXmlProperty(nameof(DXDC.BarChart.BarGrouping))]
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
  [OpenXmlProperty(nameof(DXDC.BarChart.VaryColors))]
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
  ///   Overlap value for the bars in the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Overlap))]
  public SByte? Overlap
  {
    get => GetElement<SByte?, DXDC.Overlap>(ref _Overlap, GetBackstageObject());
    set => SetProperty(ref _Overlap, value);
  }
  private SByte? _Overlap;

  /// <summary>
  ///   Series lines configuration for the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.SeriesLines))]
  public SeriesLinesList? SeriesLines
  {
    get => GetElement<SeriesLinesList, DXDC.SeriesLines>(ref _SeriesLines, GetBackstageObject());
    set => SetProperty(ref _SeriesLines, value);
  }
  private SeriesLinesList? _SeriesLines;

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
  [OpenXmlElement(typeof(DXDC.BarChartExtensionList))]
  public BarChartExtensionList? BarChartExtensionList
  {
    get => GetElement<BarChartExtensionList, DXDC.BarChartExtensionList>(ref _BarChartExtensionList, GetBackstageObject());
    set => SetProperty(ref _BarChartExtensionList, value);
  }
  private BarChartExtensionList? _BarChartExtensionList;
}
