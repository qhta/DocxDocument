namespace DocumentModel.Wordprocessing;
/// <summary>
///   Represents the root element of a glossary document in a WordprocessingML document.
///   This class provides properties for the document background and the list of glossary document entries, enabling advanced management, organization, and reuse of building blocks, autotext, and other reusable document content.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.DocumentBackground</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.GlossaryDocument))]
[DataContract]
[XmlRoot("GlossaryDocument", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DMD.GraphicData))]
public partial class GlossaryDocument : ModelElement<DXW.GlossaryDocument>
{
  /// <summary>
  ///   Document background, specifying the image or fill for every page of the glossary document.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.GlossaryDocument.DocumentBackground))]
  public DocumentBackground? DocumentBackground
  {
    get => GetProperty<DocumentBackground>(ref _DocumentBackground, GetBackstageObject()?.DocumentBackground);
    set => SetProperty(ref _DocumentBackground, value);
  }
  private DocumentBackground? _DocumentBackground;

  /// <summary>
  ///   List of glossary document entries, providing access to and management of reusable document parts.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.GlossaryDocument.DocParts))]
  public DocParts? DocParts
  {
    get => GetProperty<DocParts>(ref _DocParts, GetBackstageObject()?.DocParts);
    set => SetProperty(ref _DocParts, value);
  }
  private DocParts? _DocParts;
}
