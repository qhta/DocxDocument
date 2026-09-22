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
    get => GetProperty(ref _Index);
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
    get => GetProperty(ref _Order);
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
    get => GetProperty(ref _SeriesText);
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
    get => GetProperty(ref _ChartShapeProperties);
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
    get => GetProperty(ref _Marker);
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
    get => GetProperty(ref _DataPoints);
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
    get => GetProperty(ref _DataLabels);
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
    get => GetProperty(ref _Trendline);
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
    get => GetProperty(ref _ErrorBars);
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
    get => GetProperty(ref _XValues);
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
    get => GetProperty(ref _YValues);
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
    get => GetProperty(ref _Smooth);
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
    get => GetProperty(ref _ScatterSerExtensionList);
    set => SetProperty(ref _ScatterSerExtensionList, value);
  }
  private ScatterSerExtensionList? _ScatterSerExtensionList;
}

