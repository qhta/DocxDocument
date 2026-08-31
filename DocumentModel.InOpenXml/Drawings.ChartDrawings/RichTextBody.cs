namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the RichTextBody Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.RichTextBody))]
[DataContract]
[XmlRoot("RichTextBody", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class RichTextBody: ModelElement<DXO16DCD.RichTextBody>
{
  /// <summary>
  /// Specifies the body properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.RichTextBody.BodyProperties))]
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
  [OpenXmlProperty(nameof(DXO16DCD.RichTextBody.ListStyle))]
  public ListStyle? ListStyle
  {
    get => _ListStyle ??= (ListStyle?)GetProperty<ListStyle?>(GetBackstageElement()?.ListStyle);
    set => UpdateField(ref _ListStyle, value, nameof(ListStyle));
  }

  private ListStyle? _ListStyle;
}