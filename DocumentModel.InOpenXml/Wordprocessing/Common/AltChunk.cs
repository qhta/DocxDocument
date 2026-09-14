namespace DocumentModel.Wordprocessing;

/// <summary>
/// Specifies a location within a document for the insertion of the contents of a specified file containing external content to be imported into the main WordprocessingML document.
/// The specified file's contents appear at the specified location and are treated as regular WordprocessingML content. The location of the external content is determined by the relationship whose Id attribute matches the Id attribute on this element.
/// </summary>
[OpenXmlType(typeof(DXW.AltChunk))]
[DataContract]
[XmlRoot("AltChunk", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(AbstractBody<>))]
[ChildOf(typeof(Comment))]
public partial class AltChunk : ModelElement<DXW.AltChunk>, IStoryContent, IChildItem<TableCell>, ICommentContent
{
  /// <summary>
  /// Relationship ID to the part containing the external content to be imported.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.AltChunk.Id))]
  public string? Id
  {
    get => GetProperty(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private string? _Id;

  /// <summary>
  /// Properties for external content import, specifying additional import options and settings.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.AltChunk.AltChunkProperties))]
  public AltChunkProperties? AltChunkProperties
  {
    get => GetProperty<AltChunkProperties>(ref _AltChunkProperties, GetBackstageObject()?.AltChunkProperties);
    set => SetProperty(ref _AltChunkProperties, value);
  }
  private AltChunkProperties? _AltChunkProperties;
}