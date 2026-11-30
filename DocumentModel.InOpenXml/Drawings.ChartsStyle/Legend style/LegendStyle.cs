namespace DocumentModel.Drawings.ChartsStyle;
/// <summary>
/// Represents the style configuration for chart legends, including line, fill, effect, font, and shape properties.
/// </summary>
[DataContract]
[XmlRoot("LegendStyle", Namespace = "DocumentModel.Drawings.ChartsStyle")]
public partial class LegendStyle : StyleEntry
{
}