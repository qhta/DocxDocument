namespace DocumentModel.Drawings;

/// <summary>
///   Represents a video sourced from a file, including a reference to the linked relationship.
/// </summary>
[OpenXmlType(typeof(DXD.VideoFromFile))]
[DataContract]
[XmlRoot("VideoFromFile", Namespace = "DocumentModel.Drawings")]
public partial class VideoFromFile: ModelElement<DXD.VideoFromFile>, IExtendableElement
{
  /// <summary>
  ///   Relationship ID that links to the video file.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.VideoFromFile.Link))]
  public string? Link
  {
    get => GetStringProperty(ref _Link, GetBackstageElement()?.Link);
    set => UpdateStringField(ref _Link, value);
  }

  private string? _Link;

  /// <summary>
  /// List of extension elements.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.VideoFromFile.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetProperty<ExtensionList>(ref _ExtensionList, GetBackstageElement()?.ExtensionList);
    set => UpdateField(ref _ExtensionList, value);
  }

  private ExtensionList? _ExtensionList;
}