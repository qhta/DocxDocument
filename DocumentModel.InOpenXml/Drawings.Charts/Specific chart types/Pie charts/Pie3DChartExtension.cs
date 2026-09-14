namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents an extension for a 3D pie chart, providing additional series filtering capabilities.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.FilteredPieSeries</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.Pie3DChartExtension))]
[DataContract]
[XmlRoot("Pie3DChartExtension", Namespace = "DocumentModel.Drawings.Charts")]
public partial class Pie3DChartExtension : Extension<DXDC.Pie3DChartExtension>
{
  /// <summary>
  ///   Filtered pie series for the chart extension.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO13DC.FilteredPieSeries))]
  public FilteredPieSeries? FilteredPieSeries
  {
    get => GetElement<FilteredPieSeries?, DXO13DC.FilteredPieSeries>(ref _FilteredPieSeries, GetBackstageObject());
    set => SetProperty(ref _FilteredPieSeries, value);
  }
  private FilteredPieSeries? _FilteredPieSeries;
}
