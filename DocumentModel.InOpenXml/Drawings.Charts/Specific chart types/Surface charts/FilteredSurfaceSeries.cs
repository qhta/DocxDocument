namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Defines the FilteredSurfaceSeries Class.
/// </summary>
[OpenXmlType(typeof(DXO13DC.FilteredSurfaceSeries))]
[DataContract]
[XmlRoot("FilteredSurfaceSeries", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(Surface3DChartExtension))]
[ChildOf(typeof(SurfaceChartExtension))]
[ChildOf(typeof(DMD.GraphicData))]
public partial class FilteredSurfaceSeries : ModelElement<DXO13DC.FilteredSurfaceSeries>
{
  /// <summary>
  ///   Surface chart series associated with the filtered surface series.
  /// </summary>
  [DataMember]
  [OpenXmlType(typeof(DXO13DC.SurfaceChartSeries))]
  [OpenXmlProperty(nameof(DXO13DC.FilteredSurfaceSeries.SurfaceChartSeries))]
  public SurfaceChartSeries? SurfaceChartSeries
  {
    get => GetProperty(ref _SurfaceChartSeries, GetBackstageObject()?.SurfaceChartSeries);
    set => SetProperty(ref _SurfaceChartSeries, value);
  }
  private SurfaceChartSeries? _SurfaceChartSeries;
}