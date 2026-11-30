namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents a collection of bar chart series.
/// </summary>
[DataContract]
[XmlRoot("BarChartSeriesList", Namespace = "DocumentModel.Drawings.Charts")]
public partial class BarChartSeriesList : ModelElementCollection<BarChartSeries>
{
}