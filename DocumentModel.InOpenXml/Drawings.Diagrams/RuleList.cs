namespace DocumentModel.Drawings.Diagrams;
/// <summary>
///   Rule List.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Diagrams.Rule</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDD.RuleList))]
[DataContract]
[XmlRoot("RuleList", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(DiagramChooseElse))]
[ChildOf(typeof(DiagramChooseIf))]
[ChildOf(typeof(ForEach))]
[ChildOf(typeof(LayoutNode))]
public partial class RuleList : ModelElementCollection<Rule, DXDD.RuleList, DXDD.Rule>
{
}
