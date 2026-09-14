namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents an extension for 3D Area Charts, providing additional series filtering capabilities.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.FilteredAreaSeries</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.Area3DChartExtension))]
[DataContract]
[XmlRoot("Area3DChartExtension", Namespace = "DocumentModel.Drawings.Charts")]
public partial class Area3DChartExtension : Extension<DXDC.Area3DChartExtension>
{
  /// <summary>
  ///   Specifies the filtered area series for the chart extension.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO13DC.FilteredAreaSeries))]
  public FilteredAreaSeries? FilteredAreaSeries
  {
    get => GetElement<FilteredAreaSeries?, DXO13DC.FilteredAreaSeries>(ref _FilteredAreaSeries, GetBackstageObject());
    set => SetProperty(ref _FilteredAreaSeries, value);
  }
  private FilteredAreaSeries? _FilteredAreaSeries;
}
