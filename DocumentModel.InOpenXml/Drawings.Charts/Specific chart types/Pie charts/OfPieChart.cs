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
    get => GetProperty(ref _OfPieType, GetBackstageObject()?.OfPieType);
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
    get => GetProperty(ref _VaryColors, GetBackstageObject()?.VaryColors);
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
    get => GetElement(ref _PieChartSeries, GetBackstageObject(), typeof(DXDC.PieChartSeries));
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
    get => GetElement(ref _DataLabels, GetBackstageObject(), typeof(DXDC.DataLabels));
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
    get => GetElement(ref _GapWidth, GetBackstageObject(), typeof(DXDC.GapWidth));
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
    get => GetElement(ref _SplitType, GetBackstageObject(), typeof(DXDC.SplitType));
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
    get => GetElement(ref _SplitPosition, GetBackstageObject(), typeof(DXDC.SplitPosition));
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
    get => GetElement(ref _CustomSplit, GetBackstageObject(), typeof(DXDC.CustomSplit));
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
    get => GetElement(ref _SecondPieSize, GetBackstageObject(), typeof(DXDC.SecondPieSize));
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
    get => GetElement(ref _SeriesLines, GetBackstageObject(), typeof(DXDC.SeriesLines));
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
    get => GetElement(ref _ExtensionList, GetBackstageObject(), typeof(DXDC.ExtensionList));
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}

