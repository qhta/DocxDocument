namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a 3D Area Chart, including grouping, color variation, series, labels, drop lines, gap depth, axis identifiers, and extension list.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.AreaChartSeries</description></item>
/// <item><description>DocumentModel.Drawings.Charts.DataLabels</description></item>
/// <item><description>DocumentModel.Drawings.Charts.DropLines</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.Area3DChart))]
[DataContract]
[XmlRoot("Area3DChart", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(PlotArea))]
public partial class Area3DChart : ModelElement<DXDC.Area3DChart>
{
  /// <summary>
  ///   Specifies the grouping type for the 3D area chart.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Area3DChart.Grouping))]
  public Grouping? Grouping
  {
    get => GetProperty(ref _Grouping);
    set => SetProperty(ref _Grouping, value);
  }
  private Grouping? _Grouping;

  /// <summary>
  ///   Indicates whether colors should vary between chart series.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Area3DChart.VaryColors))]
  public bool? VaryColors
  {
    get => GetProperty(ref _VaryColors);
    set => SetProperty(ref _VaryColors, value);
  }
  private bool? _VaryColors;

  /// <summary>
  ///   Collection of area chart series displayed in the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.AreaChartSeries))]
  public AreaChartSeriesList? AreaChartSeries
  {
    get => GetProperty(ref _AreaChartSeries);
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
  ///   Gap depth value for the 3D area chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.GapDepth))]
  public UInt16? GapDepth
  {
    get => GetProperty(ref _GapDepth);
    set => SetProperty(ref _GapDepth, value);
  }
  private UInt16? _GapDepth;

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
  ///   Extension for additional chart properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Area3DChartExtensionList))]
  public Area3DChartExtension? Area3DChartExtension
  {
    get => GetProperty(ref _Area3DChartExtension);
    set => SetProperty(ref _Area3DChartExtension, value);
  }
  private Area3DChartExtension? _Area3DChartExtension;
}

