namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents an extension for a radar chart, providing additional series filtering capabilities.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.FilteredRadarSeries</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.RadarChartExtension))]
[DataContract]
[XmlRoot("RadarChartExtension", Namespace = "DocumentModel.Drawings.Charts")]
public partial class RadarChartExtension : Extension<DXDC.RadarChartExtension>
{
 /// <summary>
 ///   Filtered radar series for the chart extension.
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXO13DC.FilteredRadarSeries))]
 public FilteredRadarSeries? FilteredRadarSeries
 {
   get => GetElement<FilteredRadarSeries?, DXO13DC.FilteredRadarSeries>(ref _FilteredRadarSeries, GetBackstageObject());
   set => SetProperty(ref _FilteredRadarSeries, value);
 }
 private FilteredRadarSeries? _FilteredRadarSeries;
}
