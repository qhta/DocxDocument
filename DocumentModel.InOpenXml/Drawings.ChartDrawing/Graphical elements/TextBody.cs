namespace DocumentModel.Drawings.ChartDrawing;

/// <summary>
/// Describes the text body of a shape in chart drawings, including body formatting, list styles, and paragraph content.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.BodyProperties</description></item>
/// <item><description>DocumentModel.Drawings.Paragraph</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDCD.TextBody))]
[DataContract]
[XmlRoot("TextBody", Namespace = "DocumentModel.Drawings.ChartDrawing")]
[ChildOf(typeof(Shape))]
public partial class TextBody: ModelElement<DXDCD.TextBody>
{
  /// <summary>
  /// Formatting properties for the text body, such as insets, wrapping, and rotation.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.BodyProperties))]
  public BodyProperties? BodyProperties
  {
    get => GetElement<BodyProperties, DXD.BodyProperties>(ref _BodyProperties, GetBackstageObject());
    set => SetProperty(ref _BodyProperties, value);
  }
  private BodyProperties? _BodyProperties;

  /// <summary>
  /// Styles applied to bulleted or numbered lists within the text body.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ListStyle))]
  public ListStyle? ListStyle
  {
    get => GetElement<ListStyle, DXD.ListStyle>(ref _ListStyle, GetBackstageObject());
    set => SetProperty(ref _ListStyle, value);
  }
  private ListStyle? _ListStyle;

  /// <summary>
  /// Paragraph content and formatting within the text body.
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
