namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents an extension for a 3D surface chart, providing additional series filtering capabilities.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.FilteredSurfaceSeries</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.Surface3DChartExtension))]
[DataContract]
[XmlRoot("Surface3DChartExtension", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(Surface3DChartExtensionList))]
[ChildOf(typeof(SurfaceSerExtensionList))]
public partial class Surface3DChartExtension : Extension<DXDC.Surface3DChartExtension>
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
