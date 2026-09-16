namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents an extension for a pie chart, providing additional series filtering capabilities.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.FilteredPieSeries</description></item>
/// </list>
/// </remarks>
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
    get => GetElement(ref _FilteredPieSeries, GetBackstageObject(), typeof(DXO13DC.FilteredPieSeries));
    set => SetProperty(ref _FilteredPieSeries, value);
  }
  private FilteredPieSeries? _FilteredPieSeries;
}
