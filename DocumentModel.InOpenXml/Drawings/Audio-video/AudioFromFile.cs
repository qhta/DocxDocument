namespace DocumentModel.Drawings;

/// <summary>
///   Represents an audio element in DrawingML that is sourced from an external file, including a linked relationship ID and optional extension data.
///   Enables embedding or linking audio content in Office documents, supporting extensibility for additional audio properties.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ExtensionList</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.AudioFromFile))]
[DataContract]
[XmlRoot("AudioFromFile", Namespace = "DocumentModel.Drawings")]
public partial class AudioFromFile: ModelElement<DXD.AudioFromFile>
{
  /// <summary>
  ///   Relationship ID that references the external audio file, linking this element to the audio resource in the package.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AudioFromFile.Link))]
  public string? Link
  {
    get => GetProperty(ref _Link, GetBackstageObject()?.Link);
    set => SetProperty(ref _Link, value);
  }
  private string? _Link;

  /// <summary>
  ///   List of extension elements for the audio file, supporting extensibility and application-specific audio data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AudioFromFile.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetProperty<ExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}
