namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a Pie of Pie or Bar of Pie chart, including type, color variation, series, labels, gap width, split options, secondary pie size, series lines, and extension list.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.CustomSplit</description></item>
/// <item><description>DocumentModel.Drawings.Charts.DataLabels</description></item>
/// <item><description>DocumentModel.Drawings.Charts.PieChartSeries</description></item>
/// <item><description>DocumentModel.Drawings.Charts.SeriesLines</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.OfPieChart))]
[DataContract]
[XmlRoot("OfPieChart", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(PlotArea))]
public partial class OfPieChart : ModelElement<DXDC.OfPieChart>, AbstractChart
{
  /// <summary>
  ///   Specifies the Pie of Pie or Bar of Pie chart type.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.OfPieChart.OfPieType))]
  public OfPie? OfPieType
  {
    get => GetProperty<OfPie>(ref _OfPieType, GetBackstageObject()?.OfPieType);
    set => SetProperty(ref _OfPieType, value);
  }
  private OfPie? _OfPieType;

  /// <summary>
  ///   Indicates whether colors should vary between chart series.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.OfPieChart.VaryColors))]
  public bool? VaryColors
  {
    get => GetProperty<bool>(ref _VaryColors, GetBackstageObject()?.VaryColors);
    set => SetProperty(ref _VaryColors, value);
  }
  private bool? _VaryColors;

  /// <summary>
  ///   Series displayed in the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.PieChartSeries))]
  public PieChartSeriesList? PieChartSeries
  {
    get => GetElement<PieChartSeriesList, DXDC.PieChartSeries>(ref _PieChartSeries, GetBackstageObject());
    set => SetProperty(ref _PieChartSeries, value);
  }
  private PieChartSeriesList? _PieChartSeries;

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
  ///   Width of the gap between the main and secondary pie or bar.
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
  ///   Type of split used to separate the secondary chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.SplitType))]
  public Split? SplitType
  {
    get => GetElement<Split?, DXDC.SplitType>(ref _SplitType, GetBackstageObject());
    set => SetProperty(ref _SplitType, value);
  }
  private Split? _SplitType;

  /// <summary>
  ///   Position value used for splitting the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.SplitPosition))]
  public Double? SplitPosition
  {
    get => GetElement<Double?, DXDC.SplitPosition>(ref _SplitPosition, GetBackstageObject());
    set => SetProperty(ref _SplitPosition, value);
  }
  private Double? _SplitPosition;

  /// <summary>
  ///   Custom split configuration for the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.CustomSplit))]
  public CustomSplit? CustomSplit
  {
    get => GetElement<CustomSplit, DXDC.CustomSplit>(ref _CustomSplit, GetBackstageObject());
    set => SetProperty(ref _CustomSplit, value);
  }
  private CustomSplit? _CustomSplit;

  /// <summary>
  ///   Size of the secondary pie or bar.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.SecondPieSize))]
  public UInt16? SecondPieSize
  {
    get => GetElement<UInt16?, DXDC.SecondPieSize>(ref _SecondPieSize, GetBackstageObject());
    set => SetProperty(ref _SecondPieSize, value);
  }
  private UInt16? _SecondPieSize;

  /// <summary>
  ///   Series lines connecting the main and secondary chart.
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
  ///   Extension list for additional chart properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetElement<IExtensionList, DXDC.ExtensionList>(ref _ExtensionList, GetBackstageObject());
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}
