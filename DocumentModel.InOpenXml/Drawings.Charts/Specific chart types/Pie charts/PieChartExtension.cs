namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents an extension for a pie chart, providing additional series filtering capabilities.
/// </summary>
[OpenXmlType(typeof(DXDC.PieChartExtension))]
[DataContract]
[XmlRoot("PieChartExtension", Namespace = "DocumentModel.Drawings.Charts")]
public partial class PieChartExtension : Extension<DXDC.PieChartExtension>
{
  /// <summary>
  ///   Filtered pie series for the chart extension.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO13DC.FilteredPieSeries))]
  public FilteredPieSeries? FilteredPieSeries
  {
    get => GetElement<FilteredPieSeries?, DXO13DC.FilteredPieSeries>(ref _FilteredPieSeries, GetBackstageElement());
    set => SetProperty(ref _FilteredPieSeries, value);
  }
  private FilteredPieSeries? _FilteredPieSeries;
}