namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a series in a surface chart, including index, order, text, shape properties, picture options, axis data, values, 3D bubble option, and extensions.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.CategoryAxisData</description></item>
/// <item><description>DocumentModel.Drawings.Charts.ChartShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.Charts.PictureOptions</description></item>
/// <item><description>DocumentModel.Drawings.Charts.SeriesText</description></item>
/// <item><description>DocumentModel.Drawings.Charts.Values</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.SurfaceChartSeries))]
[DataContract]
[XmlRoot("SurfaceChartSeries", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(Surface3DChart))]
[ChildOf(typeof(SurfaceChart))]
public partial class SurfaceChartSeries: ModelElement<DXDC.SurfaceChartSeries>
{
  /// <summary>
  ///   Index of the series within the chart.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.SurfaceChartSeries.Index))]
  public UInt32? Index
  {
    get => GetProperty<uint>(ref _Index, GetBackstageObject()?.Index);
    set => SetProperty(ref _Index, value);
  }
  private UInt32? _Index;

  /// <summary>
  ///   Order of the series in the chart.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.SurfaceChartSeries.Order))]
  public UInt32? Order
  {
    get => GetProperty<uint>(ref _Order, GetBackstageObject()?.Order);
    set => SetProperty(ref _Order, value);
  }
  private UInt32? _Order;

  /// <summary>
  ///   Text or name of the series.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.SurfaceChartSeries.SeriesText))]
  public SeriesText? SeriesText
  {
    get => GetProperty<SeriesText>(ref _SeriesText, GetBackstageObject()?.SeriesText);
    set => SetProperty(ref _SeriesText, value);
  }
  private SeriesText? _SeriesText;

  /// <summary>
  ///   Shape properties for the chart series.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.SurfaceChartSeries.ChartShapeProperties))]
  public ChartShapeProperties? ChartShapeProperties
  {
    get => GetProperty<ChartShapeProperties>(ref _ChartShapeProperties, GetBackstageObject()?.ChartShapeProperties);
    set => SetProperty(ref _ChartShapeProperties, value);
  }
  private ChartShapeProperties? _ChartShapeProperties;

  /// <summary>
  ///   Picture options for the series.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.SurfaceChartSeries.PictureOptions))]
  public PictureOptions? PictureOptions
  {
    get => GetProperty<PictureOptions>(ref _PictureOptions, GetBackstageObject()?.PictureOptions);
    set => SetProperty(ref _PictureOptions, value);
  }
  private PictureOptions? _PictureOptions;

  /// <summary>
  ///   Category axis data for the series.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.SurfaceChartSeries.CategoryAxisData))]
  public CategoryAxisData? CategoryAxisData
  {
    get => GetProperty<CategoryAxisData>(ref _CategoryAxisData, GetBackstageObject()?.CategoryAxisData);
    set => SetProperty(ref _CategoryAxisData, value);
  }
  private CategoryAxisData? _CategoryAxisData;

  /// <summary>
  ///   Values for the series.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.SurfaceChartSeries.Values))]
  public Values? Values
  {
    get => GetProperty<Values>(ref _Values, GetBackstageObject()?.Values);
    set => SetProperty(ref _Values, value);
  }
  private Values? _Values;

  /// <summary>
  ///   Indicates whether bubbles are rendered in 3D.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.SurfaceChartSeries.Bubble3D))]
  public bool? Bubble3D
  {
    get => GetProperty<bool>(ref _Bubble3D, GetBackstageObject()?.Bubble3D);
    set => SetProperty(ref _Bubble3D, value);
  }
  private bool? _Bubble3D;

  /// <summary>
  ///   Extension list for additional series properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.SurfaceChartSeries.SurfaceSerExtensionList))]
  public SurfaceSerExtensionList? SurfaceSerExtensionList
  {
    get => GetProperty<SurfaceSerExtensionList>(ref _SurfaceSerExtensionList, GetBackstageObject()?.SurfaceSerExtensionList);
    set => SetProperty(ref _SurfaceSerExtensionList, value);
  }
  private SurfaceSerExtensionList? _SurfaceSerExtensionList;
}
