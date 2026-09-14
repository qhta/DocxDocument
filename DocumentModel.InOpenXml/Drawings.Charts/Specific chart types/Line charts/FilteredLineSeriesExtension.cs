namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents an extension for a filtered line series, containing a reference to a line chart series.
/// </summary>
[OpenXmlType(typeof(DXO13DC.FilteredLineSeriesExtension))]
[DataContract]
[XmlRoot("FilteredLineSeriesExtension", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(Line3DChartExtension))]
[ChildOf(typeof(LineChartExtension))]
[ChildOf(typeof(StockChartExtension))]
[ChildOf(typeof(DMD.GraphicData))]
public partial class FilteredLineSeriesExtension : Extension<DXO13DC.FilteredLineSeriesExtension>
{
  /// <summary>
  ///   Distance chart series associated with the filtered line series extension.
  /// </summary>
  [DataMember]
  [OpenXmlType(typeof(DXO13DC.LineChartSeries))]
  [OpenXmlProperty(nameof(DXO13DC.FilteredLineSeriesExtension.LineChartSeries))]
  public LineChartSeries? LineChartSeries
  {
    get => GetProperty(ref _LineChartSeries, GetBackstageObject()?.LineChartSeries);
    set => SetProperty(ref _LineChartSeries, value);
  }
  private LineChartSeries? _LineChartSeries;
}