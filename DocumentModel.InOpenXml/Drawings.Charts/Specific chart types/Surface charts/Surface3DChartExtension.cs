namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents an extension for a 3D surface chart, providing additional series filtering capabilities.
/// </summary>
[OpenXmlType(typeof(DXDC.Surface3DChartExtension))]
[DataContract]
[XmlRoot("Surface3DChartExtension", Namespace = "DocumentModel.Drawings.Charts")]
public partial class Surface3DChartExtension : Extension<DXDC.Surface3DChartExtension>
{
  /// <summary>
  ///   Filtered surface series for the chart extension.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO13DC.FilteredSurfaceSeries))]
  public FilteredSurfaceSeries? FilteredSurfaceSeries
  {
    get => GetElement<FilteredSurfaceSeries?, DXO13DC.FilteredSurfaceSeries>(ref _FilteredSurfaceSeries, GetBackstageElement());
    set => SetProperty(ref _FilteredSurfaceSeries, value);
  }
  private FilteredSurfaceSeries? _FilteredSurfaceSeries;
}