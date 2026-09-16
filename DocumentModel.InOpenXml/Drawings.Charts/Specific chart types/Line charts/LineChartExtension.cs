namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents an extension for a line chart, providing additional series extension capabilities.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.FilteredLineSeriesExtension</description></item>
/// </list>
/// </remarks>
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
   get => GetElement(ref _FilteredLineSeriesExtension, GetBackstageObject(), typeof(DXO13DC.FilteredLineSeriesExtension));
   set => SetProperty(ref _FilteredLineSeriesExtension, value);
 }
 private FilteredLineSeriesExtension? _FilteredLineSeriesExtension;
}
