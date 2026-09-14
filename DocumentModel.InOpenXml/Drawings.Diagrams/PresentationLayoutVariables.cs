namespace DocumentModel.Drawings.Diagrams;
/// <summary>
///   Presentation Layout Variables.
/// </summary>
[OpenXmlType(typeof(DXDD.PresentationLayoutVariables))]
[DataContract]
[XmlRoot("PresentationLayoutVariables", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(PropertySet))]
public partial class PresentationLayoutVariables : LayoutVariablePropertySetType
{
}