namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a surface chart, including wireframe, series, band formats, axis identifiers, and extension list.
/// </summary>
[OpenXmlType(typeof(DXDC.SurfaceChart))]
[DataContract]
[XmlRoot("SurfaceChart", Namespace = "DocumentModel.Drawings.Charts")]
public partial class SurfaceChart: ModelElement<DXDC.SurfaceChart>, AbstractChart
{
  /// <summary>
  ///   Indicates whether the chart is rendered as a wireframe.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.SurfaceChart.Wireframe))]
  public bool? Wireframe
  {
    get => _Wireframe ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.Wireframe);
    set => UpdateField(ref _Wireframe, value, nameof(Wireframe));
  }

  private bool? _Wireframe;

  /// <summary>
  ///   Series displayed in the surface chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.SurfaceChartSeries))]
  public SurfaceChartSeriesList? SurfaceChartSeries
  {
    get => _SurfaceChartSeries ??= GetElement<SurfaceChartSeriesList, DXDC.SurfaceChartSeries>(GetBackstageElement());
    set => UpdateField(ref _SurfaceChartSeries, value, nameof(SurfaceChartSeries));
  }

  private SurfaceChartSeriesList? _SurfaceChartSeries;

  /// <summary>
  ///   Band formats configuration for the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.BandFormats))]
  public BandFormats? BandFormats
  {
    get => _BandFormats ??= GetElement<BandFormats, DXDC.BandFormats>(GetBackstageElement());
    set => UpdateField(ref _BandFormats, value, nameof(BandFormats));
  }

  private BandFormats? _BandFormats;

  /// <summary>
  ///   Identifiers for the axes used in the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.AxisId))]
  public AxisIds? AxisIds
  {
    get => _AxisIds ??= GetElement<AxisIds, DXDC.AxisId>(GetBackstageElement());
    set => UpdateField(ref _AxisIds, value, nameof(AxisIds));
  }

  private AxisIds? _AxisIds;

  /// <summary>
  ///   Extension list for additional chart properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.SurfaceChartExtensionList))]
  public SurfaceChartExtensionList? SurfaceChartExtensionList
  {
    get => _SurfaceChartExtensionList ??=
      GetElement<SurfaceChartExtensionList, DXDC.SurfaceChartExtensionList>(GetBackstageElement());
    set => UpdateField(ref _SurfaceChartExtensionList, value, nameof(SurfaceChartExtensionList));
  }

  private SurfaceChartExtensionList? _SurfaceChartExtensionList;
}