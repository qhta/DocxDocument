namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents an extension for a scatter chart, providing additional series filtering capabilities.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.FilteredScatterSeries</description></item>
/// </list>
/// </remarks>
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
   get => GetElement<FilteredScatterSeries?, DXO13DC.FilteredScatterSeries>(ref _FilteredScatterSeries, GetBackstageObject());
   set => SetProperty(ref _FilteredScatterSeries, value);
 }
 private FilteredScatterSeries? _FilteredScatterSeries;
}
