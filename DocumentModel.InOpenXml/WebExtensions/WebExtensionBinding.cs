namespace DocumentModel.WebExtensions;

/// <summary>
///   Defines the WebExtensionBinding Class.
/// </summary>
[OpenXmlType(typeof(DXO13WE.WebExtensionBinding))]
[DataContract]
[XmlRoot("WebExtensionBinding", Namespace = "DocumentModel.WebExtensions")]
[ChildOf(typeof(WebExtensionBindingList))]
public class WebExtensionBinding : ModelElement<DXO13WE.WebExtensionBinding>
{
  /// <summary>
  /// Specifies the binding identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13WE.WebExtensionBinding.Id))]
  public string? Id
  {
    get => GetProperty(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private string? _Id;

  /// <summary>
  /// Specifies the binding type.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13WE.WebExtensionBinding.Type))]
  public string? Type
  {
    get => GetProperty(ref _Type, GetBackstageObject()?.Type);
    set => SetProperty(ref _Type, value);
  }
  private string? _Type;

  /// <summary>
  /// Specifies the application reference for the binding.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13WE.WebExtensionBinding.AppReference))]
  public string? AppReference
  {
    get => GetProperty(ref _AppReference, GetBackstageObject()?.AppReference);
    set => SetProperty(ref _AppReference, value);
  }
  private string? _AppReference;

  /// <summary>
  /// Specifies the OfficeArt extension list.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13WE.WebExtensionBinding.OfficeArtExtensionList))]
  public DMD.OfficeArtExtensionList? OfficeArtExtensionList
  {
    get => GetProperty<DMD.OfficeArtExtensionList>(ref _OfficeArtExtensionList, GetBackstageObject()?.OfficeArtExtensionList);
    set => SetProperty(ref _OfficeArtExtensionList, value);
  }
  private DMD.OfficeArtExtensionList? _OfficeArtExtensionList;
}