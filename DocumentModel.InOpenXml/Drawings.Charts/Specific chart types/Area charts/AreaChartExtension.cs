namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents an extension for an area chart, providing additional series filtering capabilities.
/// </summary>
[OpenXmlType(typeof(DXDC.AreaChartExtension))]
[DataContract]
[XmlRoot("AreaChartExtension", Namespace = "DocumentModel.Drawings.Charts")]
public partial class AreaChartExtension : Extension<DXDC.AreaChartExtension>
{
 /// <summary>
 ///   Filtered area series for the chart extension.
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXO13DC.FilteredAreaSeries))]
 public FilteredAreaSeries? FilteredAreaSeries
 {
   get => GetElement<FilteredAreaSeries?, DXO13DC.FilteredAreaSeries>(ref _FilteredAreaSeries, GetBackstageElement());
   set => UpdateField(ref _FilteredAreaSeries, value);
 }
 private FilteredAreaSeries? _FilteredAreaSeries;
}