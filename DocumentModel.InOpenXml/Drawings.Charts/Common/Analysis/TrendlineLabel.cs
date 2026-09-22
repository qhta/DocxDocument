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
    get => GetProperty(ref _Layout);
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
    get => GetProperty(ref _ChartText);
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
    get => GetProperty(ref _NumberingFormat);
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
    get => GetProperty(ref _ChartShapeProperties);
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
    get => GetProperty(ref _TextProperties);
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
    get => GetProperty(ref _ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}
