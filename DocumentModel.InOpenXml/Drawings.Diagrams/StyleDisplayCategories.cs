namespace DocumentModel.Drawings.Diagrams;
/// <summary>
///   Category List.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Diagrams.StyleDisplayCategory</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDD.StyleDisplayCategories))]
[DataContract]
[XmlRoot("StyleDisplayCategories", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(StyleDefinition))]
public partial class StyleDisplayCategories : ModelElementCollection<StyleDisplayCategory, DXDD.StyleDisplayCategories, DXDD.StyleDisplayCategory>
{
}
