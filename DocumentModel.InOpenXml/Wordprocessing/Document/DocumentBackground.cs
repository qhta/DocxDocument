namespace DocumentModel.Wordprocessing;

/// <summary>
/// Specifies the background for every page of the document containing the background element in a WordprocessingML document.
/// The document background is the image or fill for the entire page surface, appearing behind all other document content.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Vml.Background</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.DocumentBackground))]
[DataContract]
[XmlRoot("DocumentBackground", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(GlossaryDocument))]
public partial class DocumentBackground: ModelElement<DXW.DocumentBackground>
{
  /// <summary>
  /// Color for the background of the document, specifying the fill color applied to all pages.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DocumentBackground.Color))]
  public WordColor? Color
  {
    get => GetProperty<WordColor>(ref _Color, GetBackstageObject()?.Color);
    set => SetProperty(ref _Color, value);
  }
  private WordColor? _Color;

  /// <summary>
  /// Background element, specifying additional background properties such as images or patterns.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.DocumentBackground.Background))]
  public DMV.Background? Background
  {
    get => GetProperty<DMV.Background>(ref _Background, GetBackstageObject()?.Background);
    set => SetProperty(ref _Background, value);
  }
  private DMV.Background? _Background;
}
