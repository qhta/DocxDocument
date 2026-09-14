namespace DocumentModel.Drawings.Office;

/// <summary>
///   Represents a DrawingML text body in Office documents, providing configuration for body properties, list styles, and paragraph content.
///   Enables advanced text layout, formatting, and styling for shapes, text boxes, and graphical elements.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.BodyProperties</description></item>
/// <item><description>DocumentModel.Drawings.Paragraph</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXOD.TextBody))]
[DataContract]
[XmlRoot("TextBody", Namespace = "DocumentModel.Drawings.Office")]
[ChildOf(typeof(Shape))]
public partial class TextBody: ModelElement<DXOD.TextBody>
{
  /// <summary>
  ///   Properties that define the layout, wrapping, and formatting of the text body (e.g., margins, vertical alignment, columns).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.TextBody.BodyProperties))]
  public BodyProperties? BodyProperties
  {
    get => GetProperty<BodyProperties>(ref _BodyProperties, GetBackstageObject()?.BodyProperties);
    set => SetProperty(ref _BodyProperties, value);
  }
  private BodyProperties? _BodyProperties;

  /// <summary>
  ///   List style definitions for the text body, specifying bullet, numbering, and indentation formatting for paragraphs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.TextBody.ListStyle))]
  public ListStyle? ListStyle
  {
    get => GetProperty<ListStyle>(ref _ListStyle, GetBackstageObject()?.ListStyle);
    set => SetProperty(ref _ListStyle, value);
  }
  private ListStyle? _ListStyle;

  /// <summary>
  ///   The paragraph content of the text body, containing text runs, fields, and inline formatting.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Paragraph))]
  public Paragraph? Paragraph
  {
    get => GetElement<Paragraph?, DXD.Paragraph>(ref _Paragraph, GetBackstageObject());
    set => SetProperty(ref _Paragraph, value);
  }
  private Paragraph? _Paragraph;
}
