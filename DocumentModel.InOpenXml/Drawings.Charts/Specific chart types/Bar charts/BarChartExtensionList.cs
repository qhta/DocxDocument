namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents a collection of bar chart extensions.
/// </summary>
[DataContract]
[XmlRoot("BarChartExtensionList", Namespace = "DocumentModel.Drawings.Charts")]
public partial class BarChartExtensionList : ModelElementCollection<BarChartExtension>
{
}