namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a data label for a chart data point or series.
///   Data labels display values, names, or other information directly on the chart, providing context and clarity for the data being visualized.
///   This class allows configuration of label content, formatting, position, and display options.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.ChartShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.Charts.ChartText</description></item>
/// <item><description>DocumentModel.Drawings.Charts.Layout</description></item>
/// <item><description>DocumentModel.Drawings.Charts.NumberingFormat</description></item>
/// <item><description>DocumentModel.Drawings.Charts.TextProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.DataLabel))]
[DataContract]
[XmlRoot("DataLabel", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(DataLabels))]
[ChildOf(typeof(PivotFormat))]
public partial class DataLabel: ModelElement<DXDC.DataLabel>
{
  /// <summary>
  ///   Index of the data label within the series or collection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.DataLabel.Index))]
  public UInt32? Index
  {
    get => GetProperty<uint>(ref _Index, GetBackstageObject()?.Index);
    set => SetProperty(ref _Index, value);
  }
  private UInt32? _Index;

  /// <summary>
  ///   Indicates whether the data label is deleted and should not be displayed.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Delete))]
  public bool? Delete
  {
    get => GetElement<bool?, DXDC.Delete>(ref _Delete, GetBackstageObject());
    set => SetProperty(ref _Delete, value);
  }
  private bool? _Delete;

  /// <summary>
  ///   Layout configuration for the data label, controlling its position and alignment.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Layout))]
  public Layout? Layout
  {
    get => GetElement<Layout, DXDC.Layout>(ref _Layout, GetBackstageObject());
    set => SetProperty(ref _Layout, value);
  }
  private Layout? _Layout;

  /// <summary>
  ///   Text content and formatting for the data label.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ChartText))]
  public ChartText? ChartText
  {
    get => GetElement<ChartText, DXDC.ChartText>(ref _ChartText, GetBackstageObject());
    set => SetProperty(ref _ChartText, value);
  }
  private ChartText? _ChartText;

  /// <summary>
  ///   Number format applied to the value displayed in the data label.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.NumberingFormat))]
  public NumberingFormat? NumberingFormat
  {
    get => GetElement<NumberingFormat, DXDC.NumberingFormat>(ref _NumberingFormat, GetBackstageObject());
    set => SetProperty(ref _NumberingFormat, value);
  }
  private NumberingFormat? _NumberingFormat;

  /// <summary>
  ///   Visual and shape properties for the data label.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ChartShapeProperties))]
  public ChartShapeProperties? ChartShapeProperties
  {
    get => GetElement<ChartShapeProperties, DXDC.ChartShapeProperties>(ref _ChartShapeProperties, GetBackstageObject());
    set => SetProperty(ref _ChartShapeProperties, value);
  }
  private ChartShapeProperties? _ChartShapeProperties;

  /// <summary>
  ///   Text formatting and style properties for the data label.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.TextProperties))]
  public TextProperties? TextProperties
  {
    get => GetElement<TextProperties, DXDC.TextProperties>(ref _TextProperties, GetBackstageObject());
    set => SetProperty(ref _TextProperties, value);
  }
  private TextProperties? _TextProperties;

  /// <summary>
  ///   Position of the data label relative to the data point.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.DataLabelPosition))]
  public XlDataLabelPosition? DataLabelPosition
  {
    get => GetElement<XlDataLabelPosition?, DXDC.DataLabelPosition>(ref _DataLabelPosition, GetBackstageObject());
    set => SetProperty(ref _DataLabelPosition, value);
  }
  private XlDataLabelPosition? _DataLabelPosition;

  /// <summary>
  ///   Indicates whether the legend key is shown in the data label.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ShowLegendKey))]
  public bool? ShowLegendKey
  {
    get => GetElement<bool?, DXDC.ShowLegendKey>(ref _ShowLegendKey, GetBackstageObject());
    set => SetProperty(ref _ShowLegendKey, value);
  }
  private bool? _ShowLegendKey;

  /// <summary>
  ///   Indicates whether the value is shown in the data label.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ShowValue))]
  public bool? ShowValue
  {
    get => GetElement<bool?, DXDC.ShowValue>(ref _ShowValue, GetBackstageObject());
    set => SetProperty(ref _ShowValue, value);
  }
  private bool? _ShowValue;

  /// <summary>
  ///   Indicates whether the category name is shown in the data label.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ShowCategoryName))]
  public bool? ShowCategoryName
  {
    get => GetElement<bool?, DXDC.ShowCategoryName>(ref _ShowCategoryName, GetBackstageObject());
    set => SetProperty(ref _ShowCategoryName, value);
  }
  private bool? _ShowCategoryName;

  /// <summary>
  ///   Indicates whether the series name is shown in the data label.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ShowSeriesName))]
  public bool? ShowSeriesName
  {
    get => GetElement<bool?, DXDC.ShowSeriesName>(ref _ShowSeriesName, GetBackstageObject());
    set => SetProperty(ref _ShowSeriesName, value);
  }
  private bool? _ShowSeriesName;

  /// <summary>
  ///   Indicates whether the percentage value is shown in the data label.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ShowPercent))]
  public bool? ShowPercent
  {
    get => GetElement<bool?, DXDC.ShowPercent>(ref _ShowPercent, GetBackstageObject());
    set => SetProperty(ref _ShowPercent, value);
  }
  private bool? _ShowPercent;

  /// <summary>
  ///   Indicates whether the bubble size is shown in the data label (for bubble charts).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ShowBubbleSize))]
  public bool? ShowBubbleSize
  {
    get => GetElement<bool?, DXDC.ShowBubbleSize>(ref _ShowBubbleSize, GetBackstageObject());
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
    get => GetElement<string, DXDC.Separator>(ref _Separator, GetBackstageObject());
    set => SetProperty(ref _Separator, value);
  }
  private string? _Separator;

  /// <summary>
  ///   Collection of extension elements for additional data label customization.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.DLblExtensionList))]
  public DLblExtensionList? DLblExtensionList
  {
    get => GetElement<DLblExtensionList, DXDC.DLblExtensionList>(ref _DLblExtensionList, GetBackstageObject());
    set => SetProperty(ref _DLblExtensionList, value);
  }
  private DLblExtensionList? _DLblExtensionList;
}
