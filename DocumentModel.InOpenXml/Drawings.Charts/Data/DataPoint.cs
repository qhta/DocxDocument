namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a data point in a chart series.
///   A data point defines the value, formatting, and visual properties for a single entry in a chart, such as a bar, line, or marker.
///   This class allows configuration of index, marker, shape, and additional options for each data point.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.ChartShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.Charts.Marker</description></item>
/// <item><description>DocumentModel.Drawings.Charts.PictureOptions</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.DataPoint))]
[DataContract]
[XmlRoot("DataPoint", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(AreaChartSeries))]
[ChildOf(typeof(BarChartSeries))]
[ChildOf(typeof(BubbleChartSeries))]
[ChildOf(typeof(LineChartSeries))]
[ChildOf(typeof(PieChartSeries))]
[ChildOf(typeof(RadarChartSeries))]
[ChildOf(typeof(ScatterChartSeries))]
public partial class DataPoint: ModelElement<DXDC.DataPoint>
{
  /// <summary>
  ///   Index of the data point within the series or collection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.DataPoint.Index))]
  public UInt32? Index
  {
    get => GetProperty<uint>(ref _Index, GetBackstageObject()?.Index);
    set => SetProperty(ref _Index, value);
  }
  private UInt32? _Index;

  /// <summary>
  ///   Indicates whether the data point should be inverted if its value is negative.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.DataPoint.InvertIfNegative))]
  public bool? InvertIfNegative
  {
    get => GetProperty<bool>(ref _InvertIfNegative, GetBackstageObject()?.InvertIfNegative);
    set => SetProperty(ref _InvertIfNegative, value);
  }
  private bool? _InvertIfNegative;

  /// <summary>
  ///   Marker configuration for the data point, used in line and scatter charts.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.DataPoint.Marker))]
  public Marker? Marker
  {
    get => GetProperty<Marker>(ref _Marker, GetBackstageObject()?.Marker);
    set => SetProperty(ref _Marker, value);
  }
  private Marker? _Marker;

  /// <summary>
  ///   Indicates whether the data point is rendered as a 3D bubble (for bubble charts).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.DataPoint.Bubble3D))]
  public bool? Bubble3D
  {
    get => GetProperty<bool>(ref _Bubble3D, GetBackstageObject()?.Bubble3D);
    set => SetProperty(ref _Bubble3D, value);
  }
  private bool? _Bubble3D;

  /// <summary>
  ///   Explosion value for the data point, used in pie and doughnut charts to separate the slice.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.DataPoint.Explosion))]
  public UInt32? Explosion
  {
    get => GetProperty<uint>(ref _Explosion, GetBackstageObject()?.Explosion);
    set => SetProperty(ref _Explosion, value);
  }
  private UInt32? _Explosion;

  /// <summary>
  ///   Visual and shape properties for the data point.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.DataPoint.ChartShapeProperties))]
  public ChartShapeProperties? ChartShapeProperties
  {
    get => GetProperty<ChartShapeProperties>(ref _ChartShapeProperties, GetBackstageObject()?.ChartShapeProperties);
    set => SetProperty(ref _ChartShapeProperties, value);
  }
  private ChartShapeProperties? _ChartShapeProperties;

  /// <summary>
  ///   Picture options for the data point, such as fill or image settings.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.DataPoint.PictureOptions))]
  public PictureOptions? PictureOptions
  {
    get => GetProperty<PictureOptions>(ref _PictureOptions, GetBackstageObject()?.PictureOptions);
    set => SetProperty(ref _PictureOptions, value);
  }
  private PictureOptions? _PictureOptions;

  /// <summary>
  ///   Collection of extension elements for additional data point customization.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.DataPoint.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}
