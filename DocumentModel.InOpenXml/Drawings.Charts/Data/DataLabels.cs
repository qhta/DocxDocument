namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents a collection of data labels for a chart series or data points.
///   Data labels display values, names, or other information directly on the chart, providing context and clarity for the data being visualized.
///   This class allows configuration of label formatting, display options, and additional label features.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.ChartShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.Charts.DataLabel</description></item>
/// <item><description>DocumentModel.Drawings.Charts.LeaderLines</description></item>
/// <item><description>DocumentModel.Drawings.Charts.NumberingFormat</description></item>
/// <item><description>DocumentModel.Drawings.Charts.TextProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.DataLabels))]
[DataContract]
[XmlRoot("DataLabels", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(Area3DChart))]
[ChildOf(typeof(AreaChart))]
[ChildOf(typeof(AreaChartSeries))]
[ChildOf(typeof(Bar3DChart))]
[ChildOf(typeof(BarChart))]
[ChildOf(typeof(BarChartSeries))]
[ChildOf(typeof(BubbleChartSeries))]
[ChildOf(typeof(DoughnutChart))]
[ChildOf(typeof(LineChart))]
[ChildOf(typeof(LineChartSeries))]
[ChildOf(typeof(OfPieChart))]
[ChildOf(typeof(Pie3DChart))]
[ChildOf(typeof(PieChart))]
[ChildOf(typeof(PieChartSeries))]
[ChildOf(typeof(RadarChart))]
[ChildOf(typeof(RadarChartSeries))]
[ChildOf(typeof(ScatterChart))]
[ChildOf(typeof(ScatterChartSeries))]
[ChildOf(typeof(StockChart))]
public partial class DataLabels : ModelElementCollection<DataLabel, DXDC.DataLabels, DXDC.DataLabel>
{
  /// <summary>
  ///   Indicates whether all data labels are deleted and should not be displayed.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Delete))]
  public bool? Delete
  {
    get => GetElement(ref _Delete, GetBackstageObject(), typeof(DXDC.Delete));
    set => SetProperty(ref _Delete, value);
  }
  private bool? _Delete;

  /// <summary>
  ///   Number format applied to the values displayed in the data labels.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.NumberingFormat))]
  public NumberingFormat? NumberingFormat
  {
    get => GetElement(ref _NumberingFormat, GetBackstageObject(), typeof(DXDC.NumberingFormat));
    set => SetProperty(ref _NumberingFormat, value);
  }
  private NumberingFormat? _NumberingFormat;

  /// <summary>
  ///   Visual and shape properties for the data labels.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ChartShapeProperties))]
  public ChartShapeProperties? ChartShapeProperties
  {
    get => GetElement(ref _ChartShapeProperties, GetBackstageObject(), typeof(DXDC.ChartShapeProperties));
    set => SetProperty(ref _ChartShapeProperties, value);
  }
  private ChartShapeProperties? _ChartShapeProperties;

  /// <summary>
  ///   Text formatting and style properties for the data labels.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.TextProperties))]
  public TextProperties? TextProperties
  {
    get => GetElement(ref _TextProperties, GetBackstageObject(), typeof(DXDC.TextProperties));
    set => SetProperty(ref _TextProperties, value);
  }
  private TextProperties? _TextProperties;

  /// <summary>
  ///   Position of the data labels relative to the data points.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.DataLabelPosition))]
  public XlDataLabelPosition? DataLabelPosition
  {
    get => GetElement(ref _DataLabelPosition, GetBackstageObject(), typeof(DXDC.DataLabelPosition));
    set => SetProperty(ref _DataLabelPosition, value);
  }
  private XlDataLabelPosition? _DataLabelPosition;

  /// <summary>
  ///   Indicates whether the legend key is shown in the data labels.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ShowLegendKey))]
  public bool? ShowLegendKey
  {
    get => GetElement(ref _ShowLegendKey, GetBackstageObject(), typeof(DXDC.ShowLegendKey));
    set => SetProperty(ref _ShowLegendKey, value);
  }
  private bool? _ShowLegendKey;

  /// <summary>
  ///   Indicates whether the value is shown in the data labels.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ShowValue))]
  public bool? ShowValue
  {
    get => GetElement(ref _ShowValue, GetBackstageObject(), typeof(DXDC.ShowValue));
    set => SetProperty(ref _ShowValue, value);
  }
  private bool? _ShowValue;

  /// <summary>
  ///   Indicates whether the category name is shown in the data labels.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ShowCategoryName))]
  public bool? ShowCategoryName
  {
    get => GetElement(ref _ShowCategoryName, GetBackstageObject(), typeof(DXDC.ShowCategoryName));
    set => SetProperty(ref _ShowCategoryName, value);
  }
  private bool? _ShowCategoryName;

  /// <summary>
  ///   Indicates whether the series name is shown in the data labels.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ShowSeriesName))]
  public bool? ShowSeriesName
  {
    get => GetElement(ref _ShowSeriesName, GetBackstageObject(), typeof(DXDC.ShowSeriesName));
    set => SetProperty(ref _ShowSeriesName, value);
  }
  private bool? _ShowSeriesName;

  /// <summary>
  ///   Indicates whether the percentage value is shown in the data labels.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ShowPercent))]
  public bool? ShowPercent
  {
    get => GetElement(ref _ShowPercent, GetBackstageObject(), typeof(DXDC.ShowPercent));
    set => SetProperty(ref _ShowPercent, value);
  }
  private bool? _ShowPercent;

  /// <summary>
  ///   Indicates whether the bubble size is shown in the data labels (for bubble charts).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ShowBubbleSize))]
  public bool? ShowBubbleSize
  {
    get => GetElement(ref _ShowBubbleSize, GetBackstageObject(), typeof(DXDC.ShowBubbleSize));
    set => SetProperty(ref _ShowBubbleSize, value);
  }
  private bool? _ShowBubbleSize;

  /// <summary>
  ///   Separator string used between different parts of the data label content.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Separator))]
  public string? Separator
  {
    get => GetElement(ref _Separator, GetBackstageObject(), typeof(DXDC.Separator));
    set => SetProperty(ref _Separator, value);
  }
  private string? _Separator;

  /// <summary>
  ///   Indicates whether leader lines are shown for the data labels.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ShowLeaderLines))]
  public bool? ShowLeaderLines
  {
    get => GetElement(ref _ShowLeaderLines, GetBackstageObject(), typeof(DXDC.ShowLeaderLines));
    set => SetProperty(ref _ShowLeaderLines, value);
  }
  private bool? _ShowLeaderLines;

  /// <summary>
  ///   Leader lines configuration for the data labels.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.LeaderLines))]
  public LeaderLines? LeaderLines
  {
    get => GetElement(ref _LeaderLines, GetBackstageObject(), typeof(DXDC.LeaderLines));
    set => SetProperty(ref _LeaderLines, value);
  }
  private LeaderLines? _LeaderLines;

  /// <summary>
  ///   Collection of extension elements for additional data label customization.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.DLblsExtensionList))]
  public DLblsExtensionList? DLblsExtensionList
  {
    get => GetElement(ref _DLblsExtensionList, GetBackstageObject(), typeof(DXDC.DLblsExtensionList));
    set => SetProperty(ref _DLblsExtensionList, value);
  }
  private DLblsExtensionList? _DLblsExtensionList;
}
