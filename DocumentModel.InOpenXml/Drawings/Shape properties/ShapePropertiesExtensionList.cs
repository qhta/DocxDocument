namespace DocumentModel.Drawings;
/// <summary>
///   Represents a collection of shape properties extensions for additional or future extensibility.
/// </summary>
[OpenXmlType(typeof(DXD.ShapePropertiesExtensionList))]
[DataContract]
[XmlRoot("ShapePropertiesExtensionList", Namespace = "DocumentModel.Drawings")]
public partial class ShapePropertiesExtensionList : ExtensionList<ShapePropertiesExtension, DXD.ShapePropertiesExtensionList, DXD.ShapePropertiesExtension>
{
}