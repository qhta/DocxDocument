namespace DocumentModel.Drawings.Charts;

/// <summary>
/// Represents the text body structure containing body properties and list styles for chart elements.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.BodyProperties</description></item>
/// <item><description>DocumentModel.Drawings.Paragraph</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.TextBodyType))]
[DataContract]
[XmlRoot("TextBodyType", Namespace = "DocumentModel.Drawings.Charts")]
public partial class TextBodyType: ModelElement<DXDC.TextBodyType>
{
  /// <summary>
  /// Formatting properties for the body of the text, such as insets and text wrapping.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.TextBodyType.BodyProperties))]
  public BodyProperties? BodyProperties
  {
    get => GetProperty<BodyProperties>(ref _BodyProperties, GetBackstageObject()?.BodyProperties);
    set => SetProperty(ref _BodyProperties, value);
  }
  private BodyProperties? _BodyProperties;

  /// <summary>
  /// Styles applied to bulleted or numbered lists within the text body.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.TextBodyType.ListStyle))]
  public ListStyle? ListStyle
  {
    get => GetProperty<ListStyle>(ref _ListStyle, GetBackstageObject()?.ListStyle);
    set => SetProperty(ref _ListStyle, value);
  }
  private ListStyle? _ListStyle;
}
