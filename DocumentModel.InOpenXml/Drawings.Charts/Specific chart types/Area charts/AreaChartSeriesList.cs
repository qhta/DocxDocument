namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents a collection of area chart series.
/// </summary>
[DataContract]
[XmlRoot("AreaChartSeriesList", Namespace = "DocumentModel.Drawings.Charts")]
public partial class AreaChartSeriesList : ModelElementCollection<AreaChartSeries>
{
}