namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a filtered bar series for a chart, containing a reference to a bar chart series.
/// </summary>
[OpenXmlType(typeof(DXO13DC.FilteredBarSeries))]
[DataContract]
[XmlRoot("FilteredBarSeries", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(Bar3DChartExtension))]
[ChildOf(typeof(BarChartExtension))]
[ChildOf(typeof(DMD.GraphicData))]
public partial class FilteredBarSeries: ModelElement<DXO13DC.FilteredBarSeries>
{
  /// <summary>
  ///   Bar chart series associated with the filtered bar series.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DC.FilteredBarSeries.BarChartSeries))]
  public BarChartSeries? BarChartSeries
  {
    get => GetProperty<BarChartSeries>(ref _BarChartSeries, GetBackstageObject()?.BarChartSeries);
    set => SetProperty(ref _BarChartSeries, value);
  }
  private BarChartSeries? _BarChartSeries;
}