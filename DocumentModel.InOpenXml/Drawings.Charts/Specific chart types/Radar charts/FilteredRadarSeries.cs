namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a filtered radar series for a chart, containing a reference to a radar chart series.
/// </summary>
[OpenXmlType(typeof(DXO13DC.FilteredRadarSeries))]
[DataContract]
[XmlRoot("FilteredRadarSeries", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(RadarChartExtension))]
[ChildOf(typeof(DMD.GraphicData))]
public partial class FilteredRadarSeries: ModelElement<DXO13DC.FilteredRadarSeries>
{
  /// <summary>
  ///   Radar chart series associated with the filtered radar series.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO13DC.RadarChartSeries))]
  [OpenXmlType(typeof(DXO13DC.RadarChartSeries))]
  public RadarChartSeries? RadarChartSeries
  {
    get => GetElement<RadarChartSeries, DXO13DC.RadarChartSeries>(ref _RadarChartSeries, GetBackstageObject());
    set => SetProperty(ref _RadarChartSeries, value);
  }
  private RadarChartSeries? _RadarChartSeries;
}