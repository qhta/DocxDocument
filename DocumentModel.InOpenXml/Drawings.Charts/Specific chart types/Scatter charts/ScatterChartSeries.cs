namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a series in a scatter chart, including index, order, text, shape properties, marker, data points, labels, Trendline, error bars, X and Y values, smoothing, and extensions.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.ChartShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.Charts.DataLabels</description></item>
/// <item><description>DocumentModel.Drawings.Charts.DataPoint</description></item>
/// <item><description>DocumentModel.Drawings.Charts.ErrorBars</description></item>
/// <item><description>DocumentModel.Drawings.Charts.Marker</description></item>
/// <item><description>DocumentModel.Drawings.Charts.SeriesText</description></item>
/// <item><description>DocumentModel.Drawings.Charts.Trendline</description></item>
/// <item><description>DocumentModel.Drawings.Charts.XValues</description></item>
/// <item><description>DocumentModel.Drawings.Charts.YValues</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.ScatterChartSeries))]
[DataContract]
[XmlRoot("ScatterChartSeries", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(ScatterChart))]
public partial class ScatterChartSeries: ModelElement<DXDC.ScatterChartSeries>
{
  /// <summary>
  ///   Index of the series within the chart.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ScatterChartSeries.Index))]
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
  [OpenXmlProperty(nameof(DXDC.ScatterChartSeries.Order))]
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
  [OpenXmlProperty(nameof(DXDC.ScatterChartSeries.SeriesText))]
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
  [OpenXmlProperty(nameof(DXDC.ScatterChartSeries.ChartShapeProperties))]
  public ChartShapeProperties? ChartShapeProperties
  {
    get => GetProperty<ChartShapeProperties>(ref _ChartShapeProperties, GetBackstageObject()?.ChartShapeProperties);
    set => SetProperty(ref _ChartShapeProperties, value);
  }
  private ChartShapeProperties? _ChartShapeProperties;

  /// <summary>
  ///   Marker configuration for the series.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ScatterChartSeries.Marker))]
  public Marker? Marker
  {
    get => GetProperty<Marker>(ref _Marker, GetBackstageObject()?.Marker);
    set => SetProperty(ref _Marker, value);
  }
  private Marker? _Marker;

  /// <summary>
  ///   Data points contained in the series.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.DataPoint))]
  public DataPoints? DataPoints
  {
    get => GetElement<DataPoints, DXDC.DataPoint>(ref _DataPoints, GetBackstageObject());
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
    get => GetElement<DataLabels, DXDC.DataLabels>(ref _DataLabels, GetBackstageObject());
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
    get => GetElement<Trendline, DXDC.Trendline>(ref _Trendline, GetBackstageObject());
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
    get => GetElement<ErrorBars, DXDC.ErrorBars>(ref _ErrorBars, GetBackstageObject());
    set => SetProperty(ref _ErrorBars, value);
  }
  private ErrorBars? _ErrorBars;

  /// <summary>
  ///   X values for the series.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.XValues))]
  public XValues? XValues
  {
    get => GetElement<XValues, DXDC.XValues>(ref _XValues, GetBackstageObject());
    set => SetProperty(ref _XValues, value);
  }
  private XValues? _XValues;

  /// <summary>
  ///   Y values for the series.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.YValues))]
  public YValues? YValues
  {
    get => GetElement<YValues, DXDC.YValues>(ref _YValues, GetBackstageObject());
    set => SetProperty(ref _YValues, value);
  }
  private YValues? _YValues;

  /// <summary>
  ///   Indicates whether the line is smoothed.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Smooth))]
  public bool? Smooth
  {
    get => GetElement<bool?, DXDC.Smooth>(ref _Smooth, GetBackstageObject());
    set => SetProperty(ref _Smooth, value);
  }
  private bool? _Smooth;

  /// <summary>
  ///   Extension list for additional series properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ScatterSerExtensionList))]
  public ScatterSerExtensionList? ScatterSerExtensionList
  {
    get => GetElement<ScatterSerExtensionList, DXDC.ScatterSerExtensionList>(ref _ScatterSerExtensionList, GetBackstageObject());
    set => SetProperty(ref _ScatterSerExtensionList, value);
  }
  private ScatterSerExtensionList? _ScatterSerExtensionList;
}
