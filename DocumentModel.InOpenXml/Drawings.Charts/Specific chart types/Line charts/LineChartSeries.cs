namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a series in a line chart, including index, order, text, shape properties, marker, picture options, data points, labels, Trendline, error bars, axis data, values, smoothing, and extensions.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.CategoryAxisData</description></item>
/// <item><description>DocumentModel.Drawings.Charts.ChartShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.Charts.DataLabels</description></item>
/// <item><description>DocumentModel.Drawings.Charts.DataPoint</description></item>
/// <item><description>DocumentModel.Drawings.Charts.ErrorBars</description></item>
/// <item><description>DocumentModel.Drawings.Charts.Marker</description></item>
/// <item><description>DocumentModel.Drawings.Charts.PictureOptions</description></item>
/// <item><description>DocumentModel.Drawings.Charts.SeriesText</description></item>
/// <item><description>DocumentModel.Drawings.Charts.Trendline</description></item>
/// <item><description>DocumentModel.Drawings.Charts.Values</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.LineChartSeries))]
[DataContract]
[XmlRoot("LineChartSeries", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(LineChart))]
[ChildOf(typeof(StockChart))]
public partial class LineChartSeries: ModelElement<DXDC.LineChartSeries>
{
  /// <summary>
  ///   Index of the series within the chart.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.LineChartSeries.Index))]
  public UInt32? Index
  {
    get => GetProperty(ref _Index, GetBackstageObject()?.Index);
    set => SetProperty(ref _Index, value);
  }
  private UInt32? _Index;

  /// <summary>
  ///   Order of the series in the chart.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.LineChartSeries.Order))]
  public UInt32? Order
  {
    get => GetProperty(ref _Order, GetBackstageObject()?.Order);
    set => SetProperty(ref _Order, value);
  }
  private UInt32? _Order;

  /// <summary>
  ///   Text or name of the series.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.LineChartSeries.SeriesText))]
  public SeriesText? SeriesText
  {
    get => GetProperty(ref _SeriesText, GetBackstageObject()?.SeriesText);
    set => SetProperty(ref _SeriesText, value);
  }
  private SeriesText? _SeriesText;

  /// <summary>
  ///   Shape properties for the chart series.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.LineChartSeries.ChartShapeProperties))]
  public ChartShapeProperties? ChartShapeProperties
  {
    get => GetProperty(ref _ChartShapeProperties, GetBackstageObject()?.ChartShapeProperties);
    set => SetProperty(ref _ChartShapeProperties, value);
  }
  private ChartShapeProperties? _ChartShapeProperties;

  /// <summary>
  ///   Marker configuration for the series.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.LineChartSeries.Marker))]
  public Marker? Marker
  {
    get => GetProperty(ref _Marker, GetBackstageObject()?.Marker);
    set => SetProperty(ref _Marker, value);
  }
  private Marker? _Marker;

  /// <summary>
  ///   Picture options for the series.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.LineChartSeries.PictureOptions))]
  public PictureOptions? PictureOptions
  {
    get => GetProperty(ref _PictureOptions, GetBackstageObject()?.PictureOptions);
    set => SetProperty(ref _PictureOptions, value);
  }
  private PictureOptions? _PictureOptions;

  /// <summary>
  ///   Data points contained in the series.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.DataPoint))]
  public DataPoints? DataPoints
  {
    get => GetElement(ref _DataPoints, GetBackstageObject(), typeof(DXDC.DataPoint));
    set => SetProperty(ref _DataPoints, value);
  }
  private DataPoints? _DataPoints;

  /// <summary>
  ///   Data labels configuration for the series.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.DataLabels))]
  public DataLabels? DataLabels
  {
    get => GetElement(ref _DataLabels, GetBackstageObject(), typeof(DXDC.DataLabels));
    set => SetProperty(ref _DataLabels, value);
  }
  private DataLabels? _DataLabels;

  /// <summary>
  ///   Trendline associated with the series.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Trendline))]
  public Trendline? Trendline
  {
    get => GetElement(ref _Trendline, GetBackstageObject(), typeof(DXDC.Trendline));
    set => SetProperty(ref _Trendline, value);
  }
  private Trendline? _Trendline;

  /// <summary>
  ///   Error bars for the series.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ErrorBars))]
  public ErrorBars? ErrorBars
  {
    get => GetElement(ref _ErrorBars, GetBackstageObject(), typeof(DXDC.ErrorBars));
    set => SetProperty(ref _ErrorBars, value);
  }
  private ErrorBars? _ErrorBars;

  /// <summary>
  ///   Category axis data for the series.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.CategoryAxisData))]
  public CategoryAxisData? CategoryAxisData
  {
    get => GetElement(ref _CategoryAxisData, GetBackstageObject(), typeof(DXDC.CategoryAxisData));
    set => SetProperty(ref _CategoryAxisData, value);
  }
  private CategoryAxisData? _CategoryAxisData;

  /// <summary>
  ///   Values for the series.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Values))]
  public Values? Values
  {
    get => GetElement(ref _Values, GetBackstageObject(), typeof(DXDC.Values));
    set => SetProperty(ref _Values, value);
  }
  private Values? _Values;

  /// <summary>
  ///   Indicates whether the line is smoothed.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Smooth))]
  public bool? Smooth
  {
    get => GetElement(ref _Smooth, GetBackstageObject(), typeof(DXDC.Smooth));
    set => SetProperty(ref _Smooth, value);
  }
  private bool? _Smooth;

  /// <summary>
  ///   Extension list for additional series properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.LineSerExtensionList))]
  public LineSerExtensionList? LineSerExtensionList
  {
    get => GetElement(ref _LineSerExtensionList, GetBackstageObject(), typeof(DXDC.LineSerExtensionList));
    set => SetProperty(ref _LineSerExtensionList, value);
  }
  private LineSerExtensionList? _LineSerExtensionList;
}

