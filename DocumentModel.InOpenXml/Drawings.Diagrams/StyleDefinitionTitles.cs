namespace DocumentModel.Drawings.Diagrams;
/// <summary>
/// Represents a collection of style definition titles used for organizing or displaying style-related metadata.
/// </summary>
[DataContract]
[XmlRoot("StyleDefinitionTitles", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class StyleDefinitionTitles : ModelElementCollection<StyleDefinitionTitle>
{
}