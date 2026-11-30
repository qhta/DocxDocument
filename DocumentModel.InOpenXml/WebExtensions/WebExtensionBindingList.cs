namespace DocumentModel.WebExtensions;
/// <summary>
///   Defines the WebExtensionBindingList Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.WebExtensions.WebExtensionBinding</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO13WE.WebExtensionBindingList))]
[DataContract]
[XmlRoot("WebExtensionBindingList", Namespace = "DocumentModel.WebExtensions")]
[ChildOf(typeof(WebExtension))]
public partial class WebExtensionBindingList : ModelElementCollection<WebExtensionBinding, DXO13WE.WebExtensionBindingList, DXO13WE.WebExtensionBinding>
{
}
