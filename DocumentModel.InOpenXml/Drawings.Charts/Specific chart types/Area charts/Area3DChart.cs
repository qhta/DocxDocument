namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a 3D Area Chart, including grouping, color variation, series, labels, drop lines, gap depth, axis identifiers, and extension list.
/// </summary>
[OpenXmlType(typeof(DXDC.Area3DChart))]
[DataContract]
[XmlRoot("Area3DChart", Namespace = "DocumentModel.Drawings.Charts")]
public partial class Area3DChart : ModelElement<DXDC.Area3DChart>
{
  /// <summary>
  ///   Specifies the grouping type for the 3D area chart.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Area3DChart.Grouping))]
  public Grouping? Grouping
  {
    get => _Grouping ??= GetValueProperty<Grouping>(GetBackstageElement()?.Grouping);
    set => UpdateField(ref _Grouping, value, nameof(Grouping));
  }
  private Grouping? _Grouping;

  /// <summary>
  ///   Indicates whether colors should vary between chart series.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Area3DChart.VaryColors))]
  public bool? VaryColors
  {
    get => _VaryColors ??= GetValueProperty<bool>(GetBackstageElement()?.VaryColors);
    set => UpdateField(ref _VaryColors, value, nameof(VaryColors));
  }
  private bool? _VaryColors;

  /// <summary>
  ///   Collection of area chart series displayed in the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.AreaChartSeries))]
  public AreaChartSeriesList? AreaChartSeries
  {
    get => GetElement<AreaChartSeriesList, DXDC.AreaChartSeries>(ref _AreaChartSeries, GetBackstageElement());
    set => UpdateField(ref _AreaChartSeries, value, nameof(AreaChartSeries));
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
  ///   Gap depth value for the 3D area chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.GapDepth))]
  public UInt16? GapDepth
  {
    get => GetElement<UInt16?, DXDC.GapDepth>(ref _GapDepth, GetBackstageElement());
    set => UpdateField(ref _GapDepth, value, nameof(GapDepth));
  }
  private UInt16? _GapDepth;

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
  ///   Extension for additional chart properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Area3DChartExtensionList))]
  public Area3DChartExtension? Area3DChartExtension
  {
    get => GetElement<Area3DChartExtension, DXDC.Area3DChartExtensionList>(ref _Area3DChartExtension, GetBackstageElement());
    set => UpdateField(ref _Area3DChartExtension, value, nameof(Area3DChartExtension));
  }
  private Area3DChartExtension? _Area3DChartExtension;
}