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
    get => _BodyProperties ??= (BodyProperties?)GetProperty<BodyProperties?>(GetBackstageElement()?.BodyProperties);
    set => UpdateField(ref _BodyProperties, value, nameof(BodyProperties));
  }

  private BodyProperties? _BodyProperties;

  /// <summary>
  /// Specifies the list style.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.TxPrTextBody.ListStyle))]
  public ListStyle? ListStyle
  {
    get => _ListStyle ??= (ListStyle?)GetProperty<ListStyle?>(GetBackstageElement()?.ListStyle);
    set => UpdateField(ref _ListStyle, value, nameof(ListStyle));
  }

  private ListStyle? _ListStyle;

  /// <summary>
  /// Specifies the paragraph.
  /// </summary>
  public Paragraph? Paragraph { get => _Paragraph; set => UpdateField(ref _Paragraph, value, nameof(Paragraph)); }

  private Paragraph? _Paragraph;
}