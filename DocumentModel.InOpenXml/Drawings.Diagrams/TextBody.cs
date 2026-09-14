namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Text Body.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.BodyProperties</description></item>
/// <item><description>DocumentModel.Drawings.Paragraph</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDD.TextBody))]
[DataContract]
[XmlRoot("TextBody", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(Point))]
public partial class TextBody: ModelElement<DXDD.TextBody>
{
  /// <summary>
  ///   Body Properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.TextBody.BodyProperties))]
  public BodyProperties? BodyProperties
  {
    get => GetProperty<BodyProperties>(ref _BodyProperties, GetBackstageObject()?.BodyProperties);
    set => SetProperty(ref _BodyProperties, value);
  }
  private BodyProperties? _BodyProperties;

  /// <summary>
  ///   Text List Styles.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.TextBody.ListStyle))]
  public ListStyle? ListStyle
  {
    get => GetProperty<ListStyle>(ref _ListStyle, GetBackstageObject()?.ListStyle);
    set => SetProperty(ref _ListStyle, value);
  }
  private ListStyle? _ListStyle;

  /// <summary>
  /// Paragraph.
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
