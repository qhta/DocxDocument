namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents an extension for a scatter chart, providing additional series filtering capabilities.
/// </summary>
[OpenXmlType(typeof(DXDC.ScatterChartExtension))]
[DataContract]
[XmlRoot("ScatterChartExtension", Namespace = "DocumentModel.Drawings.Charts")]
public partial class ScatterChartExtension : Extension<DXDC.ScatterChartExtension>
{
 /// <summary>
 ///   Filtered scatter series for the chart extension.
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXO13DC.FilteredScatterSeries))]
 public FilteredScatterSeries? FilteredScatterSeries
 {
   get => GetElement<FilteredScatterSeries?, DXO13DC.FilteredScatterSeries>(ref _FilteredScatterSeries, GetBackstageElement());
   set => SetProperty(ref _FilteredScatterSeries, value);
 }
 private FilteredScatterSeries? _FilteredScatterSeries;
}