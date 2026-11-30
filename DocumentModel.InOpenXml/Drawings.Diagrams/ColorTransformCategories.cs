namespace DocumentModel.Drawings.Diagrams;
/// <summary>
///   Color Transform Category List.
/// </summary>
[DataContract]
[XmlRoot("ColorTransformCategories", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class ColorTransformCategories : ModelElementCollection<ColorTransformCategory>
{
}