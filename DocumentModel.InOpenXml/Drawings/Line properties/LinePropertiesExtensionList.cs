namespace DocumentModel.Drawings;
/// <summary>
///   Represents a collection of line properties extensions for future extensibility.
/// </summary>
[OpenXmlType(typeof(DXD.LinePropertiesExtensionList))]
[DataContract]
[XmlRoot("LinePropertiesExtensionList", Namespace = "DocumentModel.Drawings")]
public partial class LinePropertiesExtensionList : ModelElementCollection<LinePropertiesExtension, DXD.LinePropertiesExtensionList, DXD.LinePropertiesExtension>
{
}