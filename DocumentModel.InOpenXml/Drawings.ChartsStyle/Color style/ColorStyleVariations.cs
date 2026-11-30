namespace DocumentModel.Drawings.ChartsStyle;
/// <summary>
/// Represents a collection of color style variations for chart elements, allowing multiple color adjustments and effects to be grouped together.
/// </summary>
[DataContract]
[XmlRoot("ColorStyleVariations", Namespace = "DocumentModel.Drawings.ChartsStyle")]
public partial class ColorStyleVariations : ElementCollection<ColorStyleVariation>
{
}