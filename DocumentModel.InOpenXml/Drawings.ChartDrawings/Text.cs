namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the Text Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.Text))]
[DataContract]
[XmlRoot("Text", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class Text: ModelElement<DXO16DCD.Text>
{
  /// <summary>
  /// Specifies the text data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Text.TextData))]
  public TextData? TextData
  {
    get => _TextData ??= (TextData?)GetProperty<TextData?>(GetBackstageElement()?.TextData);
    set => UpdateField(ref _TextData, value, nameof(TextData));
  }

  private TextData? _TextData;

  /// <summary>
  /// Specifies the rich text body.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Text.RichTextBody))]
  public RichTextBody? RichTextBody
  {
    get => _RichTextBody ??= (RichTextBody?)GetProperty<RichTextBody?>(GetBackstageElement()?.RichTextBody);
    set => UpdateField(ref _RichTextBody, value, nameof(RichTextBody));
  }

  private RichTextBody? _RichTextBody;
}