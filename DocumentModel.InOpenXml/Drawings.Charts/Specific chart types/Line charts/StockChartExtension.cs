namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents an extension for a stock chart, providing additional series extension capabilities.
/// </summary>
[OpenXmlType(typeof(DXDC.StockChartExtension))]
[DataContract]
[XmlRoot("StockChartExtension", Namespace = "DocumentModel.Drawings.Charts")]
public partial class StockChartExtension : Extension<DXDC.StockChartExtension>
{
 /// <summary>
 ///   Filtered line series extension for the stock chart extension.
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