namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents an extension for a surface chart, providing additional series filtering capabilities.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.FilteredSurfaceSeries</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.SurfaceChartExtension))]
[DataContract]
[XmlRoot("SurfaceChartExtension", Namespace = "DocumentModel.Drawings.Charts")]
public partial class SurfaceChartExtension : Extension<DXDC.SurfaceChartExtension>
{
  /// <summary>
  ///   Filtered surface series for the chart extension.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO13DC.FilteredSurfaceSeries))]
  public FilteredSurfaceSeries? FilteredSurfaceSeries
  {
    get => GetElement<FilteredSurfaceSeries?, DXO13DC.FilteredSurfaceSeries>(ref _FilteredSurfaceSeries, GetBackstageObject());
    set => SetProperty(ref _FilteredSurfaceSeries, value);
  }
  private FilteredSurfaceSeries? _FilteredSurfaceSeries;
}
