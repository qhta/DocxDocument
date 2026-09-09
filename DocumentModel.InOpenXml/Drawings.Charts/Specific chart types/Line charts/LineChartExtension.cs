namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents an extension for a line chart, providing additional series extension capabilities.
/// </summary>
[OpenXmlType(typeof(DXDC.LineChartExtension))]
[DataContract]
[XmlRoot("LineChartExtension", Namespace = "DocumentModel.Drawings.Charts")]
public partial class LineChartExtension : Extension<DXDC.LineChartExtension>
{
 /// <summary>
 ///   Filtered line series extension for the chart extension.
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXO13DC.FilteredLineSeriesExtension))]
 public FilteredLineSeriesExtension? FilteredLineSeriesExtension
 {
   get => GetElement<FilteredLineSeriesExtension?, DXO13DC.FilteredLineSeriesExtension>(ref _FilteredLineSeriesExtension, GetBackstageElement());
   set => SetProperty(ref _FilteredLineSeriesExtension, value);
 }
 private FilteredLineSeriesExtension? _FilteredLineSeriesExtension;
}