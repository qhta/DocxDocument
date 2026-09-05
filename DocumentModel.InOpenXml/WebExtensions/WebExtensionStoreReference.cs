namespace DocumentModel.WebExtensions;

/// <summary>
///   Defines the WebExtensionStoreReference Class.
/// </summary>
[OpenXmlType(typeof(DXO13WE.WebExtensionStoreReference))]
[DataContract]
[XmlRoot("WebExtensionStoreReference", Namespace = "DocumentModel.WebExtensions")]
public class WebExtensionStoreReference : ModelElement<DXO13WE.WebExtensionStoreReference>
{
  /// <summary>
  /// Specifies the store item identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13WE.WebExtensionStoreReference.Id))]
  public string? Id
  {
    get => GetStringProperty(ref _Id, GetBackstageElement()?.Id);
    set => UpdateStringField(ref _Id, value);
  }
  private string? _Id;

  /// <summary>
  /// Specifies the store item version.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13WE.WebExtensionStoreReference.Version))]
  public string? Version
  {
    get => GetStringProperty(ref _Version, GetBackstageElement()?.Version);
    set => UpdateStringField(ref _Version, value);
  }
  private string? _Version;

  /// <summary>
  /// Specifies the store name.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13WE.WebExtensionStoreReference.Store))]
  public string? Store
  {
    get => GetStringProperty(ref _Store, GetBackstageElement()?.Store);
    set => UpdateStringField(ref _Store, value);
  }
  private string? _Store;

  /// <summary>
  /// Specifies the store type.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13WE.WebExtensionStoreReference.StoreType))]
  public string? StoreType
  {
    get => GetStringProperty(ref _StoreType, GetBackstageElement()?.StoreType);
    set => UpdateStringField(ref _StoreType, value);
  }
  private string? _StoreType;

  /// <summary>
  /// Specifies the OfficeArt extension list.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13WE.WebExtensionStoreReference.OfficeArtExtensionList))]
  public OfficeArtExtensionList? OfficeArtExtensionList
  {
    get => GetProperty<OfficeArtExtensionList>(ref _OfficeArtExtensionList, GetBackstageElement()?.OfficeArtExtensionList);
    set => UpdateField(ref _OfficeArtExtensionList, value);
  }
  private OfficeArtExtensionList? _OfficeArtExtensionList;
}