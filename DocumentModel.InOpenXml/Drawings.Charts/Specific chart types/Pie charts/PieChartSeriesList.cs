namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents a collection of pie chart series.
/// </summary>
[DataContract]
[XmlRoot("PieChartSeriesList", Namespace = "DocumentModel.Drawings.Charts")]
public partial class PieChartSeriesList : ModelElementCollection<PieChartSeries>
{
}