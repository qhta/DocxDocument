namespace DocumentModel.WebExtensions;
/// <summary>
///   Defines the WebExtensionReferenceList Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.WebExtensions.WebExtensionStoreReference</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO13WE.WebExtensionReferenceList))]
[DataContract]
[XmlRoot("WebExtensionReferenceList", Namespace = "DocumentModel.WebExtensions")]
[ChildOf(typeof(WebExtension))]
public partial class WebExtensionReferenceList : ModelElementCollection<WebExtensionStoreReference, DXO13WE.WebExtensionReferenceList, DXO13WE.WebExtensionStoreReference>
{
}
