namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a series in a surface chart, including index, order, text, shape properties, picture options, axis data, values, 3D bubble option, and extensions.
/// </summary>
[OpenXmlType(typeof(DXDC.SurfaceChartSeries))]
[DataContract]
[XmlRoot("SurfaceChartSeries", Namespace = "DocumentModel.Drawings.Charts")]
public partial class SurfaceChartSeries: ModelElement<DXDC.SurfaceChartSeries>
{
  /// <summary>
  ///   Index of the series within the chart.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.SurfaceChartSeries.Index))]
  public UInt32? Index
  {
    get => GetValueProperty<uint>(ref _Index, GetBackstageElement()?.Index);
    set => UpdateField(ref _Index, value);
  }

  private UInt32? _Index;

  /// <summary>
  ///   Order of the series in the chart.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.SurfaceChartSeries.Order))]
  public UInt32? Order
  {
    get => GetValueProperty<uint>(ref _Order, GetBackstageElement()?.Order);
    set => UpdateField(ref _Order, value);
  }

  private UInt32? _Order;

  /// <summary>
  ///   Text or name of the series.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.SurfaceChartSeries.SeriesText))]
  public SeriesText? SeriesText
  {
    get => GetProperty<SeriesText>(ref _SeriesText, GetBackstageElement()?.SeriesText);
    set => UpdateField(ref _SeriesText, value);
  }

  private SeriesText? _SeriesText;

  /// <summary>
  ///   Shape properties for the chart series.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.SurfaceChartSeries.ChartShapeProperties))]
  public ChartShapeProperties? ChartShapeProperties
  {
    get => GetProperty<ChartShapeProperties>(ref _ChartShapeProperties, GetBackstageElement()?.ChartShapeProperties);
    set => UpdateField(ref _ChartShapeProperties, value);
  }

  private ChartShapeProperties? _ChartShapeProperties;

  /// <summary>
  ///   Picture options for the series.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.SurfaceChartSeries.PictureOptions))]
  public PictureOptions? PictureOptions
  {
    get => GetProperty<PictureOptions>(ref _PictureOptions, GetBackstageElement()?.PictureOptions);
    set => UpdateField(ref _PictureOptions, value);
  }

  private PictureOptions? _PictureOptions;

  /// <summary>
  ///   Category axis data for the series.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.SurfaceChartSeries.CategoryAxisData))]
  public CategoryAxisData? CategoryAxisData
  {
    get => GetProperty<CategoryAxisData>(ref _CategoryAxisData, GetBackstageElement()?.CategoryAxisData);
    set => UpdateField(ref _CategoryAxisData, value);
  }

  private CategoryAxisData? _CategoryAxisData;

  /// <summary>
  ///   Values for the series.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.SurfaceChartSeries.Values))]
  public Values? Values
  {
    get => GetProperty<Values>(ref _Values, GetBackstageElement()?.Values);
    set => UpdateField(ref _Values, value);
  }

  private Values? _Values;

  /// <summary>
  ///   Indicates whether bubbles are rendered in 3D.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.SurfaceChartSeries.Bubble3D))]
  public bool? Bubble3D
  {
    get => GetValueProperty<bool>(ref _Bubble3D, GetBackstageElement()?.Bubble3D);
    set => UpdateField(ref _Bubble3D, value);
  }

  private bool? _Bubble3D;

  /// <summary>
  ///   Extension list for additional series properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.SurfaceChartSeries.SurfaceSerExtensionList))]
  public SurfaceSerExtensionList? SurfaceSerExtensionList
  {
    get => GetProperty<SurfaceSerExtensionList>(ref _SurfaceSerExtensionList, GetBackstageElement()?.SurfaceSerExtensionList);
    set => UpdateField(ref _SurfaceSerExtensionList, value);
  }

  private SurfaceSerExtensionList? _SurfaceSerExtensionList;
}