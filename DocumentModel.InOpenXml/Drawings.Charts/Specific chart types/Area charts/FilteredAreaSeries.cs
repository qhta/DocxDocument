namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Defines the FilteredAreaSeries Class.
/// </summary>
[OpenXmlType(typeof(DXO13DC.FilteredAreaSeries))]
[DataContract]
[XmlRoot("FilteredAreaSeries", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(Area3DChartExtension))]
[ChildOf(typeof(AreaChartExtension))]
[ChildOf(typeof(DMD.GraphicData))]
public partial class FilteredAreaSeries : ModelElement<DXO13DC.FilteredAreaSeries>
{
  /// <summary>
  ///   AreaChartSeries.
  /// </summary>
  [DataMember]
  [OpenXmlType(typeof(DXO13DC.AreaChartSeries))]
  [OpenXmlProperty(nameof(DXO13DC.FilteredAreaSeries.AreaChartSeries))]
  public AreaChartSeries? AreaChartSeries
  {
    get => GetProperty(ref _AreaChartSeries, GetBackstageObject()?.AreaChartSeries);
    set => SetProperty(ref _AreaChartSeries, value);
  }
  private AreaChartSeries? _AreaChartSeries;
}