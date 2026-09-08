namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents a filtered bubble series for a chart, containing a reference to a bubble chart series.
/// </summary>
[OpenXmlType(typeof(DXO13DC.FilteredBubbleSeries))]
[DataContract]
[XmlRoot("FilteredBubbleSeries", Namespace = "DocumentModel.Drawings.Charts")]
public partial class FilteredBubbleSeries : ModelElement<DXO13DC.FilteredBubbleSeries>
{
 /// <summary>
 ///   Bubble chart series associated with the filtered bubble series.
 /// </summary>
 [DataMember]
 [OpenXmlType(typeof(DXO13DC.BubbleChartSeries))]
 [OpenXmlProperty(nameof(DXO13DC.FilteredBubbleSeries.BubbleChartSeries))]
 public BubbleChartSeries? BubbleChartSeries
 {
   get => GetProperty(ref _BubbleChartSeries, GetBackstageElement()?.BubbleChartSeries);
   set => UpdateField(ref _BubbleChartSeries, value);
 }
 private BubbleChartSeries? _BubbleChartSeries;
}