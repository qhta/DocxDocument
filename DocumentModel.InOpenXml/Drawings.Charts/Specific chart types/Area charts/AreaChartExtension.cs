namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents an extension for an area chart, providing additional series filtering capabilities.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.FilteredAreaSeries</description></item>
/// </list>
/// </remarks>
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
   get => GetElement(ref _FilteredAreaSeries, GetBackstageObject(), typeof(DXO13DC.FilteredAreaSeries));
   set => SetProperty(ref _FilteredAreaSeries, value);
 }
 private FilteredAreaSeries? _FilteredAreaSeries;
}
