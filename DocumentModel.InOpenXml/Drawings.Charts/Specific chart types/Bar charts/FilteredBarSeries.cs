namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a filtered bar series for a chart, containing a reference to a bar chart series.
/// </summary>
[OpenXmlType(typeof(DXO13DC.FilteredBarSeries))]
[DataContract]
[XmlRoot("FilteredBarSeries", Namespace = "DocumentModel.Drawings.Charts")]
public partial class FilteredBarSeries: ModelElement<DXO13DC.FilteredBarSeries>
{
  /// <summary>
  ///   Bar chart series associated with the filtered bar series.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DC.FilteredBarSeries.BarChartSeries))]
  public BarChartSeries? BarChartSeries
  {
    get => _BarChartSeries ??= (BarChartSeries?)GetProperty<BarChartSeries?>(GetBackstageElement()?.BarChartSeries);
    set => UpdateField(ref _BarChartSeries, value, nameof(BarChartSeries));
  }

  private BarChartSeries? _BarChartSeries;
}