namespace DocumentModel.Drawings.Diagrams;
/// <summary>
///   Category List.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Diagrams.Category</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDD.CategoryList))]
[DataContract]
[XmlRoot("CategoryList", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(LayoutDefinition))]
public partial class CategoryList : ModelElementCollection<Category, DXDD.CategoryList, DXDD.Category>
{
}
