namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents a collection of surface chart series.
/// </summary>
[DataContract]
[XmlRoot("SurfaceChartSeriesList", Namespace = "DocumentModel.Drawings.Charts")]
public partial class SurfaceChartSeriesList : ModelElementCollection<SurfaceChartSeries>
{
}