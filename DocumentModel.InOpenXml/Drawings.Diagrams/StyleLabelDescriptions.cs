namespace DocumentModel.Drawings.Diagrams;
/// <summary>
/// Represents a collection of style label descriptions used to define formatting or labeling information in an Open XML
/// document.
/// </summary>
[DataContract]
[XmlRoot("StyleLabelDescriptions", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class StyleLabelDescriptions : ModelElementCollection<StyleLabelDescription>
{
}