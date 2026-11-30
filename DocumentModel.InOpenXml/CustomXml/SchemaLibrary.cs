namespace DocumentModel.CustomXml;
/// <summary>
///   Represents a collection of embedded XML schema references that provide supplementary validation data for custom XML.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.CustomXml.Schema</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXCXSR.SchemaLibrary))]
[OpenXmlItem(typeof(DXCXSR.Schema))]
[DataContract]
[XmlRoot("SchemaLibrary", Namespace = "DocumentModel.CustomXml")]
[ChildOf(typeof(DMD.GraphicData))]
[ChildOf(typeof(DMW.DocumentSettings))]
[DirectAccess(false)]
[MaxCount(1)]
public partial class SchemaLibrary : ModelElementCollection<Schema, DXCXSR.SchemaLibrary, DXCXSR.Schema>
{

}
