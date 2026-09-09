namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents rich text content in a chart.
///   This class allows defining formatting properties, list styles, and paragraph content for text elements.
/// </summary>
[OpenXmlType(typeof(DXDC.RichText))]
[DataContract]
[XmlRoot("RichText", Namespace = "DocumentModel.Drawings.Charts")]
public partial class RichText : ModelElement<DXDC.RichText>
{
  /// <summary>
  ///   Body formatting properties for the rich text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.RichText.BodyProperties))]
  public BodyProperties? BodyProperties
  {
    get => GetProperty<BodyProperties>(ref _BodyProperties, GetBackstageElement()?.BodyProperties);
    set => SetProperty(ref _BodyProperties, value);
  }
  private BodyProperties? _BodyProperties;

  /// <summary>
  ///   List style definitions for the rich text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.RichText.ListStyle))]
  public ListStyle? ListStyle
  {
    get => GetProperty<ListStyle>(ref _ListStyle, GetBackstageElement()?.ListStyle);
    set => SetProperty(ref _ListStyle, value);
  }
  private ListStyle? _ListStyle;

  /// <summary>
  ///   Paragraph content within the rich text.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Paragraph))]
  public Paragraph? Paragraph
  {
    get => GetElement<Paragraph, DXD.Paragraph>(ref _Paragraph, GetBackstageElement());
    set => SetProperty(ref _Paragraph, value);
  }
  private Paragraph? _Paragraph;
}