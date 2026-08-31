namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a bar chart, including direction, grouping, color variation, series, labels, gap settings, overlap, series lines, axis identifiers, and extension list.
/// </summary>
[OpenXmlType(typeof(DXDC.BarChart))]
[DataContract]
[XmlRoot("BarChart", Namespace = "DocumentModel.Drawings.Charts")]
public partial class BarChart: ModelElement<DXDC.BarChart>, AbstractChart
{
  /// <summary>
  ///   Direction of the bars in the chart.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.BarChart.BarDirection))]
  public BarDirection? BarDirection
  {
    get => _BarDirection ??= (BarDirection?)GetProperty<BarDirection?>(GetBackstageElement()?.BarDirection);
    set => UpdateField(ref _BarDirection, value, nameof(BarDirection));
  }

  private BarDirection? _BarDirection;

  /// <summary>
  ///   Grouping type for the bars in the chart.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.BarChart.BarGrouping))]
  public BarGrouping? BarGrouping
  {
    get => _BarGrouping ??= (BarGrouping?)GetProperty<BarGrouping?>(GetBackstageElement()?.BarGrouping);
    set => UpdateField(ref _BarGrouping, value, nameof(BarGrouping));
  }

  private BarGrouping? _BarGrouping;

  /// <summary>
  ///   Indicates whether colors should vary between chart series.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.BarChart.VaryColors))]
  public bool? VaryColors
  {
    get => _VaryColors ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.VaryColors);
    set => UpdateField(ref _VaryColors, value, nameof(VaryColors));
  }

  private bool? _VaryColors;

  /// <summary>
  ///   Collection of bar chart series displayed in the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.BarChartSeries))]
  public BarChartSeriesList? BarChartSeries
  {
    get => _BarChartSeries ??= GetElement<BarChartSeriesList, DXDC.BarChartSeries>(GetBackstageElement());
    set => UpdateField(ref _BarChartSeries, value, nameof(BarChartSeries));
  }

  private BarChartSeriesList? _BarChartSeries;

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
  ///   Width of the gap between bars.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.GapWidth))]
  public UInt16? GapWidth
  {
    get => _GapWidth ??= GetElement<UInt16, DXDC.GapWidth>(GetBackstageElement());
    set => UpdateField(ref _GapWidth, value, nameof(GapWidth));
  }

  private UInt16? _GapWidth;

  /// <summary>
  ///   Overlap value for the bars in the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Overlap))]
  public SByte? Overlap
  {
    get => _Overlap ??= GetElement<SByte, DXDC.Overlap>(GetBackstageElement());
    set => UpdateField(ref _Overlap, value, nameof(Overlap));
  }

  private SByte? _Overlap;

  /// <summary>
  ///   Series lines configuration for the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.SeriesLines))]
  public SeriesLinesList? SeriesLines
  {
    get => _SeriesLines ??= GetElement<SeriesLinesList, DXDC.SeriesLines>(GetBackstageElement());
    set => UpdateField(ref _SeriesLines, value, nameof(SeriesLines));
  }

  private SeriesLinesList? _SeriesLines;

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
  [OpenXmlElement(typeof(DXDC.BarChartExtensionList))]
  public BarChartExtensionList? BarChartExtensionList
  {
    get => _BarChartExtensionList ??=
      GetElement<BarChartExtensionList, DXDC.BarChartExtensionList>(GetBackstageElement());
    set => UpdateField(ref _BarChartExtensionList, value, nameof(BarChartExtensionList));
  }

  private BarChartExtensionList? _BarChartExtensionList;
}