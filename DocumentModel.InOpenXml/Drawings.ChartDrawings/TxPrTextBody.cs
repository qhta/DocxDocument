namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the TxPrTextBody Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.TxPrTextBody))]
[DataContract]
[XmlRoot("TxPrTextBody", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class TxPrTextBody: ModelElement<DXO16DCD.TxPrTextBody>
{
  /// <summary>
  /// Specifies the body properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.TxPrTextBody.BodyProperties))]
  public BodyProperties? BodyProperties
  {
    get => GetProperty<BodyProperties>(ref _BodyProperties, GetBackstageElement()?.BodyProperties);
    set => SetProperty(ref _BodyProperties, value);
  }
  private BodyProperties? _BodyProperties;

  /// <summary>
  /// Specifies the list style.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.TxPrTextBody.ListStyle))]
  public ListStyle? ListStyle
  {
    get => GetProperty<ListStyle>(ref _ListStyle, GetBackstageElement()?.ListStyle);
    set => SetProperty(ref _ListStyle, value);
  }
  private ListStyle? _ListStyle;

  /// <summary>
  /// Specifies the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Paragraph))]
  public Paragraph? Paragraph
  {
    get => GetElement<Paragraph?, DXD.Paragraph>(ref _Paragraph, GetBackstageElement());
    set => SetProperty(ref _Paragraph, value);
  }
  private Paragraph? _Paragraph;
}