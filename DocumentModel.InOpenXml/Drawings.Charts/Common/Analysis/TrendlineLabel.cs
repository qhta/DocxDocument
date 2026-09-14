namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents the label for a trendline in a chart.
///   The trendline label provides additional information, formatting, and layout options for displaying the trendline's equation, name, or other details on the chart.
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
[OpenXmlType(typeof(DXDC.TrendlineLabel))]
[DataContract]
[XmlRoot("TrendlineLabel", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(Trendline))]
public partial class TrendlineLabel: ModelElement<DXDC.TrendlineLabel>
{
  /// <summary>
  ///   Layout configuration for the trendline label, controlling its position and alignment within the chart area.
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
  ///   Text content and formatting for the trendline label.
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
  ///   Number format applied to values displayed in the trendline label.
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
  ///   Visual and shape properties for the trendline label.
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
  ///   Text formatting and style properties for the trendline label.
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
  ///   Collection of extension elements for additional customization of the trendline label.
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
