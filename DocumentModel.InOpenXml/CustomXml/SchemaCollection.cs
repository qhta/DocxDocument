namespace DocumentModel.CustomXml;
/// <summary>
/// Represents a collection of schema elements that can be accessed and managed as a group.
/// </summary>
[OpenXmlElementCollection(typeof(DXCXSR.Schema))]
[DataContract]
[XmlRoot("SchemaCollection", Namespace = "DocumentModel.CustomXml")]
public partial class SchemaCollection : ElementCollection<Schema>
{
}