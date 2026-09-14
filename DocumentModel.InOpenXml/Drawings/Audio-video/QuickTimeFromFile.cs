namespace DocumentModel.Drawings;

/// <summary>
///   Represents a QuickTime video sourced from a file, including a reference to the linked relationship.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ExtensionList</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.QuickTimeFromFile))]
[DataContract]
[XmlRoot("QuickTimeFromFile", Namespace = "DocumentModel.Drawings")]
public partial class QuickTimeFromFile: ModelElement<DXD.QuickTimeFromFile>
{
  /// <summary>
  ///   Relationship ID that links to the QuickTime video file.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.QuickTimeFromFile.Link))]
  public string? Link
  {
    get => GetProperty(ref _Link, GetBackstageObject()?.Link);
    set => SetProperty(ref _Link, value);
  }
  private string? _Link;

  /// <summary>
  /// List of extension elements.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.QuickTimeFromFile.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetProperty<ExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}
