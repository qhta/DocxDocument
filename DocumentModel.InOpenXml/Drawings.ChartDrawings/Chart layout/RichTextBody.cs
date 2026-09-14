namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the RichTextBody Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.BodyProperties</description></item>
/// <item><description>DocumentModel.Drawings.Paragraph</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.RichTextBody))]
[DataContract]
[XmlRoot("RichTextBody", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(Text))]
public partial class RichTextBody: ModelElement<DXO16DCD.RichTextBody>
{
  /// <summary>
  /// Specifies the body properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.RichTextBody.BodyProperties))]
  public BodyProperties? BodyProperties
  {
    get => GetProperty<BodyProperties>(ref _BodyProperties, GetBackstageObject()?.BodyProperties);
    set => SetProperty(ref _BodyProperties, value);
  }
  private BodyProperties? _BodyProperties;

  /// <summary>
  /// Specifies the list style.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.RichTextBody.ListStyle))]
  public ListStyle? ListStyle
  {
    get => GetProperty<ListStyle>(ref _ListStyle, GetBackstageObject()?.ListStyle);
    set => SetProperty(ref _ListStyle, value);
  }
  private ListStyle? _ListStyle;
}
