namespace DocumentModel.WebExtensions;

/// <summary>
///   Defines the WebExtensionStoreReference Class.
/// </summary>
[OpenXmlType(typeof(DXO13WE.WebExtensionStoreReference))]
[DataContract]
[XmlRoot("WebExtensionStoreReference", Namespace = "DocumentModel.WebExtensions")]
[ChildOf(typeof(WebExtension))]
[ChildOf(typeof(WebExtensionReferenceList))]
public class WebExtensionStoreReference : ModelElement<DXO13WE.WebExtensionStoreReference>
{
  /// <summary>
  /// Specifies the store item identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13WE.WebExtensionStoreReference.Id))]
  public string? Id
  {
    get => GetProperty(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private string? _Id;

  /// <summary>
  /// Specifies the store item version.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13WE.WebExtensionStoreReference.Version))]
  public string? Version
  {
    get => GetProperty(ref _Version, GetBackstageObject()?.Version);
    set => SetProperty(ref _Version, value);
  }
  private string? _Version;

  /// <summary>
  /// Specifies the store name.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13WE.WebExtensionStoreReference.Store))]
  public string? Store
  {
    get => GetProperty(ref _Store, GetBackstageObject()?.Store);
    set => SetProperty(ref _Store, value);
  }
  private string? _Store;

  /// <summary>
  /// Specifies the store type.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13WE.WebExtensionStoreReference.StoreType))]
  public string? StoreType
  {
    get => GetProperty(ref _StoreType, GetBackstageObject()?.StoreType);
    set => SetProperty(ref _StoreType, value);
  }
  private string? _StoreType;

  /// <summary>
  /// Specifies the OfficeArt extension list.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13WE.WebExtensionStoreReference.OfficeArtExtensionList))]
  public DMD.OfficeArtExtensionList? OfficeArtExtensionList
  {
    get => GetProperty<DMD.OfficeArtExtensionList>(ref _OfficeArtExtensionList, GetBackstageObject()?.OfficeArtExtensionList);
    set => SetProperty(ref _OfficeArtExtensionList, value);
  }
  private DMD.OfficeArtExtensionList? _OfficeArtExtensionList;
}