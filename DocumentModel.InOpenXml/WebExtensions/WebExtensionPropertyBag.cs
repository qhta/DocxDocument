namespace DocumentModel.WebExtensions;
/// <summary>
///   Defines the WebExtensionPropertyBag Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.WebExtensions.WebExtensionProperty</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO13WE.WebExtensionPropertyBag))]
[DataContract]
[XmlRoot("WebExtensionPropertyBag", Namespace = "DocumentModel.WebExtensions")]
[ChildOf(typeof(WebExtension))]
public partial class WebExtensionPropertyBag : ModelElementCollection<WebExtensionProperty, DXO13WE.WebExtensionPropertyBag, DXO13WE.WebExtensionProperty>
{
}
