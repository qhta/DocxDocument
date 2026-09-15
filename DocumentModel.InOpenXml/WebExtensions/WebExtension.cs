namespace DocumentModel.WebExtensions;
/// <summary>
/// Represents a web extension that can be embedded within an Open XML document to provide additional functionality or
/// integration with web-based services.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.WebExtensions.Snapshot</description></item>
/// <item><description>DocumentModel.WebExtensions.WebExtensionBindingList</description></item>
/// <item><description>DocumentModel.WebExtensions.WebExtensionPropertyBag</description></item>
/// <item><description>DocumentModel.WebExtensions.WebExtensionReferenceList</description></item>
/// <item><description>DocumentModel.WebExtensions.WebExtensionStoreReference</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO13WE.WebExtension))]
[DataContract]
[XmlRoot("WebExtension", Namespace = "DocumentModel.WebExtensions")]
[ChildOf(typeof(DMD.GraphicData))]
public class WebExtension : DMD.Extension
{
 /// <summary>
 /// Specifies the extension identifier.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXO13WE.WebExtension.Id))]
 public string? Id
 {
   get => GetProperty(ref _Id, GetBackstageObject(),"Id");
   set => SetProperty(ref _Id, value);
 }
 private string? _Id;

 /// <summary>
 /// Specifies whether the extension is frozen.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXO13WE.WebExtension.Frozen))]
 public bool? Frozen
 {
   get => GetProperty(ref _Frozen, GetBackstageObject(),"Frozen");
   set => SetProperty(ref _Frozen, value);
 }
 private bool? _Frozen;

 /// <summary>
 /// Specifies the store reference for the extension.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXO13WE.WebExtension.WebExtensionStoreReference))]
 public WebExtensionStoreReference? WebExtensionStoreReference
 {
   get => GetProperty(ref _WebExtensionStoreReference, GetBackstageObject(),"WebExtensionStoreReference");
   set => SetProperty(ref _WebExtensionStoreReference, value);
 }
 private WebExtensionStoreReference? _WebExtensionStoreReference;

 /// <summary>
 /// Specifies the list of extension references.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXO13WE.WebExtension.WebExtensionReferenceList))]
 public WebExtensionReferenceList? WebExtensionReferenceList
 {
   get => GetProperty(ref _WebExtensionReferenceList, GetBackstageObject(),"WebExtensionReferenceList");
   set => SetProperty(ref _WebExtensionReferenceList, value);
 }
 private WebExtensionReferenceList? _WebExtensionReferenceList;

 /// <summary>
 /// Specifies the custom property bag for the extension.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXO13WE.WebExtension.WebExtensionPropertyBag))]
 public WebExtensionPropertyBag? WebExtensionPropertyBag
 {
   get => GetProperty(ref _WebExtensionPropertyBag, GetBackstageObject(),"WebExtensionPropertyBag");
   set => SetProperty(ref _WebExtensionPropertyBag, value);
 }
 private WebExtensionPropertyBag? _WebExtensionPropertyBag;

 /// <summary>
 /// Specifies the list of bindings for the extension.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXO13WE.WebExtension.WebExtensionBindingList))]
 public WebExtensionBindingList? WebExtensionBindingList
 {
   get => GetProperty(ref _WebExtensionBindingList, GetBackstageObject(),"WebExtensionBindingList");
   set => SetProperty(ref _WebExtensionBindingList, value);
 }
 private WebExtensionBindingList? _WebExtensionBindingList;

 /// <summary>
 /// Specifies the snapshot associated with the extension.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXO13WE.WebExtension.Snapshot))]
 public Snapshot? Snapshot
 {
   get => GetProperty(ref _Snapshot, GetBackstageObject(),"Snapshot");
   set => SetProperty(ref _Snapshot, value);
 }
 private Snapshot? _Snapshot;

 /// <summary>
 /// Specifies the OfficeArt extension list.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXO13WE.WebExtension.OfficeArtExtensionList))]
 public DMD.OfficeArtExtensionList? OfficeArtExtensionList
 {
   get => GetProperty(ref _OfficeArtExtensionList, GetBackstageObject(),"OfficeArtExtensionList");
   set => SetProperty(ref _OfficeArtExtensionList, value);
 }
 private DMD.OfficeArtExtensionList? _OfficeArtExtensionList;
}
