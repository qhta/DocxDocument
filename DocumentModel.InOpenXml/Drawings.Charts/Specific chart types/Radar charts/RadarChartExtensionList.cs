namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents a collection of radar chart extensions.
/// </summary>
[DataContract]
[XmlRoot("RadarChartExtensionList", Namespace = "DocumentModel.Drawings.Charts")]
public partial class RadarChartExtensionList : ModelElementCollection<RadarChartExtension>
{
}