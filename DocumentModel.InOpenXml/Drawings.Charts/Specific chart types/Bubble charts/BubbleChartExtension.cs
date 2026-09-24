namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents an extension for a bubble chart, providing additional series filtering capabilities.
/// </summary>
[DataContract]
[XmlRoot("BubbleChartExtension", Namespace = "DocumentModel.Drawings.Charts")]
public partial class BubbleChartExtension : Extension
{
  /// <summary>
  ///   Filtered bubble series for the chart extension.
  /// </summary>
  public FilteredBubbleSeries? FilteredBubbleSeries
  {
    get => GetProperty(ref _FilteredBubbleSeries);
    set => SetProperty(ref _FilteredBubbleSeries, value);
  }
  private FilteredBubbleSeries? _FilteredBubbleSeries;
}