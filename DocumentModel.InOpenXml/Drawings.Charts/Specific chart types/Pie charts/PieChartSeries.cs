namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a series in a pie chart, including index, order, text, shape properties, picture options, explosion, data points, labels, axis data, values, and extensions.
/// </summary>
[OpenXmlType(typeof(DXDC.PieChartSeries))]
[DataContract]
[XmlRoot("PieChartSeries", Namespace = "DocumentModel.Drawings.Charts")]
public partial class PieChartSeries: ModelElement<DXDC.PieChartSeries>
{
  /// <summary>
  ///   Index of the series within the chart.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PieChartSeries.Index))]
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
  [OpenXmlProperty(nameof(DXDC.PieChartSeries.Order))]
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
  [OpenXmlProperty(nameof(DXDC.PieChartSeries.SeriesText))]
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
  [OpenXmlProperty(nameof(DXDC.PieChartSeries.ChartShapeProperties))]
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
  [OpenXmlProperty(nameof(DXDC.PieChartSeries.PictureOptions))]
  public PictureOptions? PictureOptions
  {
    get => GetProperty<PictureOptions>(ref _PictureOptions, GetBackstageElement()?.PictureOptions);
    set => UpdateField(ref _PictureOptions, value);
  }

  private PictureOptions? _PictureOptions;

  /// <summary>
  ///   Explosion value indicating how far a slice is pulled from the pie.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.PieChartSeries.Explosion))]
  public UInt32? Explosion
  {
    get => GetValueProperty<uint>(ref _Explosion, GetBackstageElement()?.Explosion);
    set => UpdateField(ref _Explosion, value);
  }

  private UInt32? _Explosion;

  /// <summary>
  ///   Data points contained in the series.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.DataPoint))]
  public DataPoints? DataPoints
  {
    get => GetElement<DataPoints, DXDC.DataPoint>(ref _DataPoints, GetBackstageElement());
    set => UpdateField(ref _DataPoints, value);
  }

  private DataPoints? _DataPoints;

  /// <summary>
  ///   Data labels configuration for the series.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.DataLabels))]
  public DataLabels? DataLabels
  {
    get => GetElement<DataLabels, DXDC.DataLabels>(ref _DataLabels, GetBackstageElement());
    set => UpdateField(ref _DataLabels, value);
  }

  private DataLabels? _DataLabels;

  /// <summary>
  ///   Category axis data for the series.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.CategoryAxisData))]
  public CategoryAxisData? CategoryAxisData
  {
    get => GetElement<CategoryAxisData, DXDC.CategoryAxisData>(ref _CategoryAxisData, GetBackstageElement());
    set => UpdateField(ref _CategoryAxisData, value);
  }

  private CategoryAxisData? _CategoryAxisData;

  /// <summary>
  ///   Values for the series.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Values))]
  public Values? Values
  {
    get => GetElement<Values, DXDC.Values>(ref _Values, GetBackstageElement());
    set => UpdateField(ref _Values, value);
  }

  private Values? _Values;

  /// <summary>
  ///   Extension list for additional series properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.PieSerExtensionList))]
  public PieSerExtensionList? PieSerExtensionList
  {
    get => GetElement<PieSerExtensionList, DXDC.PieSerExtensionList>(ref _PieSerExtensionList, GetBackstageElement());
    set => UpdateField(ref _PieSerExtensionList, value);
  }

  private PieSerExtensionList? _PieSerExtensionList;
}