namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a 3D surface chart, including wireframe, color variation, series, band formats, axis identifiers, and extension list.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.BandFormats</description></item>
/// <item><description>DocumentModel.Drawings.Charts.Surface3DChartExtensionList</description></item>
/// <item><description>DocumentModel.Drawings.Charts.SurfaceChartSeries</description></item>
/// <item><description>DocumentModel.Drawings.Charts.SurfaceSerExtensionList</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.Surface3DChart))]
[DataContract]
[XmlRoot("Surface3DChart", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(PlotArea))]
public partial class Surface3DChart: ModelElement<DXDC.Surface3DChart>
{
  /// <summary>
  ///   Indicates whether the chart is rendered as a wireframe.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Surface3DChart.Wireframe))]
  public bool? Wireframe
  {
    get => GetProperty<bool>(ref _Wireframe, GetBackstageObject()?.Wireframe);
    set => SetProperty(ref _Wireframe, value);
  }
  private bool? _Wireframe;

  /// <summary>
  ///   Indicates whether colors should vary between chart series.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.Surface3DChart.VaryColors))]
  public bool? VaryColors
  {
    get => GetProperty<bool>(ref _VaryColors, GetBackstageObject()?.VaryColors);
    set => SetProperty(ref _VaryColors, value);
  }
  private bool? _VaryColors;

  /// <summary>
  ///   Series displayed in the 3D surface chart.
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
  [OpenXmlElement(typeof(DXDC.Surface3DChartExtensionList))]
  public Surface3DChartExtensionList? Surface3DChartExtensionList
  {
    get => GetElement<Surface3DChartExtensionList, DXDC.Surface3DChartExtensionList>(ref _Surface3DChartExtensionList, GetBackstageObject());
    set => SetProperty(ref _Surface3DChartExtensionList, value);
  }
  private Surface3DChartExtensionList? _Surface3DChartExtensionList;
}
