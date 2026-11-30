namespace DocumentModel.Drawings.Diagrams;
/// <summary>
///   Constraint List.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Diagrams.Constraint</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDD.Constraints))]
[DataContract]
[XmlRoot("Constraints", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(DiagramChooseElse))]
[ChildOf(typeof(DiagramChooseIf))]
[ChildOf(typeof(ForEach))]
[ChildOf(typeof(LayoutNode))]
public partial class Constraints : ModelElementCollection<Constraint, DXDD.Constraints, DXDD.Constraint>
{
}
