namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the TextBodyType Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.TextBodyType))]
[DataContract]
[XmlRoot("TextBodyType", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class TextBodyType: ModelElement<DXO16DCD.TextBodyType>
{
  /// <summary>
  /// Specifies the body properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.TextBodyType.BodyProperties))]
  public BodyProperties? BodyProperties
  {
    get => GetProperty<BodyProperties>(ref _BodyProperties, GetBackstageElement()?.BodyProperties);
    set => UpdateField(ref _BodyProperties, value, nameof(BodyProperties));
  }

  private BodyProperties? _BodyProperties;

  /// <summary>
  /// Specifies the list style.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.TextBodyType.ListStyle))]
  public ListStyle? ListStyle
  {
    get => GetProperty<ListStyle>(ref _ListStyle, GetBackstageElement()?.ListStyle);
    set => UpdateField(ref _ListStyle, value, nameof(ListStyle));
  }

  private ListStyle? _ListStyle;
}