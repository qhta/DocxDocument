namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a filtered pie series for a chart, containing a reference to a pie chart series.
/// </summary>
[OpenXmlType(typeof(DXO13DC.FilteredPieSeries))]
[DataContract]
[XmlRoot("FilteredPieSeries", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(Pie3DChartExtension))]
[ChildOf(typeof(PieChartExtension))]
[ChildOf(typeof(DMD.GraphicData))]
public partial class FilteredPieSeries: ModelElement<DXO13DC.FilteredPieSeries>
{
  /// <summary>
  ///   Pie chart series associated with the filtered pie series.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DC.FilteredPieSeries.PieChartSeries))]
  [OpenXmlType(typeof(DXO13DC.PieChartSeries))]
  public PieChartSeries? PieChartSeries
  {
    get => GetProperty<PieChartSeries>(ref _PieChartSeries, GetBackstageObject()?.PieChartSeries);
    set => SetProperty(ref _PieChartSeries, value);
  }
  private PieChartSeries? _PieChartSeries;
}