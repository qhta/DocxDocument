namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a Pie of Pie or Bar of Pie chart, including type, color variation, series, labels, gap width, split options, secondary pie size, series lines, and extension list.
/// </summary>
[OpenXmlType(typeof(DXDC.OfPieChart))]
[DataContract]
[XmlRoot("OfPieChart", Namespace = "DocumentModel.Drawings.Charts")]
public partial class OfPieChart : ModelElement<DXDC.OfPieChart>, AbstractChart
{
  /// <summary>
  ///   Specifies the Pie of Pie or Bar of Pie chart type.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.OfPieChart.OfPieType))]
  public OfPie? OfPieType
  {
    get => _OfPieType ??= GetValueProperty<OfPie>(GetBackstageElement()?.OfPieType);
    set => UpdateField(ref _OfPieType, value, nameof(OfPieType));
  }
  private OfPie? _OfPieType;

  /// <summary>
  ///   Indicates whether colors should vary between chart series.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.OfPieChart.VaryColors))]
  public bool? VaryColors
  {
    get => _VaryColors ??= GetValueProperty<bool>(GetBackstageElement()?.VaryColors);
    set => UpdateField(ref _VaryColors, value, nameof(VaryColors));
  }
  private bool? _VaryColors;

  /// <summary>
  ///   Series displayed in the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.PieChartSeries))]
  public PieChartSeriesList? PieChartSeries
  {
    get => GetElement<PieChartSeriesList, DXDC.PieChartSeries>(ref _PieChartSeries, GetBackstageElement());
    set => UpdateField(ref _PieChartSeries, value, nameof(PieChartSeries));
  }
  private PieChartSeriesList? _PieChartSeries;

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
  ///   Width of the gap between the main and secondary pie or bar.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.GapWidth))]
  public UInt16? GapWidth
  {
    get => GetElement<UInt16?, DXDC.GapWidth>(ref _GapWidth, GetBackstageElement());
    set => UpdateField(ref _GapWidth, value, nameof(GapWidth));
  }
  private UInt16? _GapWidth;

  /// <summary>
  ///   Type of split used to separate the secondary chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.SplitType))]
  public Split? SplitType
  {
    get => GetElement<Split?, DXDC.SplitType>(ref _SplitType, GetBackstageElement());
    set => UpdateField(ref _SplitType, value, nameof(SplitType));
  }
  private Split? _SplitType;

  /// <summary>
  ///   Position value used for splitting the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.SplitPosition))]
  public Double? SplitPosition
  {
    get => GetElement<Double?, DXDC.SplitPosition>(ref _SplitPosition, GetBackstageElement());
    set => UpdateField(ref _SplitPosition, value, nameof(SplitPosition));
  }
  private Double? _SplitPosition;

  /// <summary>
  ///   Custom split configuration for the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.CustomSplit))]
  public CustomSplit? CustomSplit
  {
    get => GetElement<CustomSplit, DXDC.CustomSplit>(ref _CustomSplit, GetBackstageElement());
    set => UpdateField(ref _CustomSplit, value, nameof(CustomSplit));
  }
  private CustomSplit? _CustomSplit;

  /// <summary>
  ///   Size of the secondary pie or bar.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.SecondPieSize))]
  public UInt16? SecondPieSize
  {
    get => GetElement<UInt16?, DXDC.SecondPieSize>(ref _SecondPieSize, GetBackstageElement());
    set => UpdateField(ref _SecondPieSize, value, nameof(SecondPieSize));
  }
  private UInt16? _SecondPieSize;

  /// <summary>
  ///   Series lines connecting the main and secondary chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.SeriesLines))]
  public SeriesLinesList? SeriesLines
  {
    get => GetElement<SeriesLinesList, DXDC.SeriesLines>(ref _SeriesLines, GetBackstageElement());
    set => UpdateField(ref _SeriesLines, value, nameof(SeriesLines));
  }
  private SeriesLinesList? _SeriesLines;

  /// <summary>
  ///   Extension list for additional chart properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetElement<IExtensionList, DXDC.ExtensionList>(ref _ExtensionList, GetBackstageElement());
    set => UpdateField(ref _ExtensionList, value, nameof(ExtensionList));
  }
  private IExtensionList? _ExtensionList;
}