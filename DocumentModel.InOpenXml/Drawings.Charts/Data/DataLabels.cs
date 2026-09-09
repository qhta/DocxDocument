namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents a collection of data labels for a chart series or data points.
///   Data labels display values, names, or other information directly on the chart, providing context and clarity for the data being visualized.
///   This class allows configuration of label formatting, display options, and additional label features.
/// </summary>
[OpenXmlType(typeof(DXDC.DataLabels))]
[DataContract]
[XmlRoot("DataLabels", Namespace = "DocumentModel.Drawings.Charts")]
public partial class DataLabels : ModelElementCollection<DataLabel, DXDC.DataLabels, DXDC.DataLabel>
{
  /// <summary>
  ///   Indicates whether all data labels are deleted and should not be displayed.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Delete))]
  public bool? Delete
  {
    get => GetElement<bool?, DXDC.Delete>(ref _Delete, GetBackstageElement());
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
    get => GetElement<NumberingFormat?, DXDC.NumberingFormat>(ref _NumberingFormat, GetBackstageElement());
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
    get => GetElement<ChartShapeProperties?, DXDC.ChartShapeProperties>(ref _ChartShapeProperties, GetBackstageElement());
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
    get => GetElement<TextProperties?, DXDC.TextProperties>(ref _TextProperties, GetBackstageElement());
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
    get => GetElement<XlDataLabelPosition?, DXDC.DataLabelPosition>(ref _DataLabelPosition, GetBackstageElement());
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
    get => GetElement<bool?, DXDC.ShowLegendKey>(ref _ShowLegendKey, GetBackstageElement());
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
    get => GetElement<bool?, DXDC.ShowValue>(ref _ShowValue, GetBackstageElement());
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
    get => GetElement<bool?, DXDC.ShowCategoryName>(ref _ShowCategoryName, GetBackstageElement());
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
    get => GetElement<bool?, DXDC.ShowSeriesName>(ref _ShowSeriesName, GetBackstageElement());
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
    get => GetElement<bool?, DXDC.ShowPercent>(ref _ShowPercent, GetBackstageElement());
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
    get => GetElement<bool?, DXDC.ShowBubbleSize>(ref _ShowBubbleSize, GetBackstageElement());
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
    get => GetElement<string?, DXDC.Separator>(ref _Separator, GetBackstageElement());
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
    get => GetElement<bool?, DXDC.ShowLeaderLines>(ref _ShowLeaderLines, GetBackstageElement());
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
    get => GetElement<LeaderLines?, DXDC.LeaderLines>(ref _LeaderLines, GetBackstageElement());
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
    get => GetElement<DLblsExtensionList?, DXDC.DLblsExtensionList>(ref _DLblsExtensionList, GetBackstageElement());
    set => SetProperty(ref _DLblsExtensionList, value);
  }
  private DLblsExtensionList? _DLblsExtensionList;
}