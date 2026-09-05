namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Text Body.
/// </summary>
[OpenXmlType(typeof(DXDD.TextBody))]
[DataContract]
[XmlRoot("TextBody", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class TextBody: ModelElement<DXDD.TextBody>
{
  /// <summary>
  ///   Body Properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.TextBody.BodyProperties))]
  public BodyProperties? BodyProperties
  {
    get => GetProperty<BodyProperties>(ref _BodyProperties, GetBackstageElement()?.BodyProperties);
    set => UpdateField(ref _BodyProperties, value, nameof(BodyProperties));
  }

  private BodyProperties? _BodyProperties;

  /// <summary>
  ///   Text List Styles.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.TextBody.ListStyle))]
  public ListStyle? ListStyle
  {
    get => GetProperty<ListStyle>(ref _ListStyle, GetBackstageElement()?.ListStyle);
    set => UpdateField(ref _ListStyle, value, nameof(ListStyle));
  }

  private ListStyle? _ListStyle;

  /// <summary>
  /// Paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Paragraph))]
  public Paragraph? Paragraph
  {
    get => GetElement<Paragraph, DXD.Paragraph>(ref _Paragraph, GetBackstageElement());
    set => UpdateField(ref _Paragraph, value, nameof(Paragraph));
  }

  private Paragraph? _Paragraph;
}