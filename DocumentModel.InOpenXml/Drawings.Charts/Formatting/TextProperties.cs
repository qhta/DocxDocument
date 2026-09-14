namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents text formatting and layout properties for chart elements.
///   This class allows configuration of body properties, list styles, and paragraph formatting for text displayed in charts, such as titles, labels, or legends.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.BodyProperties</description></item>
/// <item><description>DocumentModel.Drawings.Paragraph</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.TextProperties))]
[DataContract]
[XmlRoot("TextProperties", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(CategoryAxis))]
[ChildOf(typeof(ChartSpace))]
[ChildOf(typeof(DataLabel))]
[ChildOf(typeof(DataLabels))]
[ChildOf(typeof(DataTable))]
[ChildOf(typeof(DateAxis))]
[ChildOf(typeof(DisplayUnitsLabel))]
[ChildOf(typeof(Legend))]
[ChildOf(typeof(LegendEntry))]
[ChildOf(typeof(SeriesAxis))]
[ChildOf(typeof(Title))]
[ChildOf(typeof(TrendlineLabel))]
[ChildOf(typeof(ValueAxis))]
public partial class TextProperties: ModelElement<DXDC.TextProperties>
{
  /// <summary>
  ///   Properties that define the overall text body formatting, such as rotation, anchor, and wrapping.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.TextProperties.BodyProperties))]
  public BodyProperties? BodyProperties
  {
    get => GetProperty<BodyProperties>(ref _BodyProperties, GetBackstageObject()?.BodyProperties);
    set => SetProperty(ref _BodyProperties, value);
  }
  private BodyProperties? _BodyProperties;

  /// <summary>
  ///   List style settings for text, including bullet and numbering options.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.TextProperties.ListStyle))]
  public ListStyle? ListStyle
  {
    get => GetProperty<ListStyle>(ref _ListStyle, GetBackstageObject()?.ListStyle);
    set => SetProperty(ref _ListStyle, value);
  }
  private ListStyle? _ListStyle;

  /// <summary>
  ///   Paragraph formatting and content for the text, including alignment, indentation, and runs.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Paragraph))]
  public Paragraph? Paragraph
  {
    get => GetElement<Paragraph, DXD.Paragraph>(ref _Paragraph, GetBackstageObject());
    set => SetProperty(ref _Paragraph, value);
  }
  private Paragraph? _Paragraph;
}
