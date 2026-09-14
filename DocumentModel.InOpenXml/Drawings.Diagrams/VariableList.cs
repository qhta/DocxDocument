namespace DocumentModel.Drawings.Diagrams;
/// <summary>
///   Variable List.
/// </summary>
[OpenXmlType(typeof(DXDD.VariableList))]
[DataContract]
[XmlRoot("VariableList", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(LayoutNode))]
public partial class VariableList : LayoutVariablePropertySetType<DXDD.VariableList>
{
}