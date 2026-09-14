namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents an extension for a 3D bar chart, providing additional series filtering and metadata.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.FilteredBarSeries</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.Bar3DChartExtension))]
[DataContract]
[XmlRoot("Bar3DChartExtension", Namespace = "DocumentModel.Drawings.Charts")]
public partial class Bar3DChartExtension : Extension<DXDC.Bar3DChartExtension>
{
  /// <summary>
  ///   Filtered bar series for the chart extension.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO13DC.FilteredBarSeries))]
  public FilteredBarSeries? FilteredBarSeries
  {
    get => GetElement<FilteredBarSeries?, DXO13DC.FilteredBarSeries>(ref _FilteredBarSeries, GetBackstageObject());
    set => SetProperty(ref _FilteredBarSeries, value);
  }
  private FilteredBarSeries? _FilteredBarSeries;
}
