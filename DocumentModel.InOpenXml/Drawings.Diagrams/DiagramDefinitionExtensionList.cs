namespace DocumentModel.Drawings.Diagrams;
/// <summary>
///   List of extensions to the CT_DiagramDefintions type..
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Diagrams.DiagramDefinitionExtension</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDD.DiagramDefinitionExtensionList))]
[DataContract]
[XmlRoot("DiagramDefinitionExtensionList", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(LayoutDefinition))]
public partial class DiagramDefinitionExtensionList : ModelElementCollection<DiagramDefinitionExtension, DXDD.DiagramDefinitionExtensionList, DXDD.DiagramDefinitionExtension>
{
}
