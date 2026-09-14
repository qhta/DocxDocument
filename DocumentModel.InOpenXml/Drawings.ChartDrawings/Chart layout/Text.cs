namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the Text Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.RichTextBody</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.TextData</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.Text))]
[DataContract]
[XmlRoot("Text", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(AxisTitle))]
[ChildOf(typeof(AxisUnitsLabel))]
[ChildOf(typeof(ChartTitle))]
[ChildOf(typeof(Series))]
public partial class Text: ModelElement<DXO16DCD.Text>
{
  /// <summary>
  /// Specifies the text data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Text.TextData))]
  public TextData? TextData
  {
    get => GetProperty<TextData>(ref _TextData, GetBackstageObject()?.TextData);
    set => SetProperty(ref _TextData, value);
  }
  private TextData? _TextData;

  /// <summary>
  /// Specifies the rich text body.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Text.RichTextBody))]
  public RichTextBody? RichTextBody
  {
    get => GetProperty<RichTextBody>(ref _RichTextBody, GetBackstageObject()?.RichTextBody);
    set => SetProperty(ref _RichTextBody, value);
  }
  private RichTextBody? _RichTextBody;
}
