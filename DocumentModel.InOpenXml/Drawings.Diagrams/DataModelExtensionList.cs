namespace DocumentModel.Drawings.Diagrams;
/// <summary>
///   Defines the DataModelExtensionList Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.DataModelExtension</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDD.DataModelExtensionList))]
[DataContract]
[XmlRoot("DataModelExtensionList", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(DataModel))]
[ChildOf(typeof(DataModelRoot))]
public partial class DataModelExtensionList : ModelElementCollection<DataModelExtension, DXDD.DataModelExtensionList, DXD.DataModelExtension>
{
}
