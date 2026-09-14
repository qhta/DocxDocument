namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a surface chart, including wireframe, series, band formats, axis identifiers, and extension list.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.BandFormats</description></item>
/// <item><description>DocumentModel.Drawings.Charts.SurfaceChartSeries</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.SurfaceChart))]
[DataContract]
[XmlRoot("SurfaceChart", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(PlotArea))]
public partial class SurfaceChart: ModelElement<DXDC.SurfaceChart>, AbstractChart
{
  /// <summary>
  ///   Indicates whether the chart is rendered as a wireframe.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.SurfaceChart.Wireframe))]
  public bool? Wireframe
  {
    get => GetProperty<bool>(ref _Wireframe, GetBackstageObject()?.Wireframe);
    set => SetProperty(ref _Wireframe, value);
  }
  private bool? _Wireframe;

  /// <summary>
  ///   Series displayed in the surface chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.SurfaceChartSeries))]
  public SurfaceChartSeriesList? SurfaceChartSeries
  {
    get => GetElement<SurfaceChartSeriesList, DXDC.SurfaceChartSeries>(ref _SurfaceChartSeries, GetBackstageObject());
    set => SetProperty(ref _SurfaceChartSeries, value);
  }
  private SurfaceChartSeriesList? _SurfaceChartSeries;

  /// <summary>
  ///   Band formats configuration for the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.BandFormats))]
  public BandFormats? BandFormats
  {
    get => GetElement<BandFormats, DXDC.BandFormats>(ref _BandFormats, GetBackstageObject());
    set => SetProperty(ref _BandFormats, value);
  }
  private BandFormats? _BandFormats;

  /// <summary>
  ///   Identifiers for the axes used in the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.AxisId))]
  public AxisIds? AxisIds
  {
    get => GetElement<AxisIds, DXDC.AxisId>(ref _AxisIds, GetBackstageObject());
    set => SetProperty(ref _AxisIds, value);
  }
  private AxisIds? _AxisIds;

  /// <summary>
  ///   Extension list for additional chart properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.SurfaceChartExtensionList))]
  public SurfaceChartExtensionList? SurfaceChartExtensionList
  {
    get => GetElement<SurfaceChartExtensionList, DXDC.SurfaceChartExtensionList>(ref _SurfaceChartExtensionList, GetBackstageObject());
    set => SetProperty(ref _SurfaceChartExtensionList, value);
  }
  private SurfaceChartExtensionList? _SurfaceChartExtensionList;
}
