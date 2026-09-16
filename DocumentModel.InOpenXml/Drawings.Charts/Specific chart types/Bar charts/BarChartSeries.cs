namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a series in a bar chart, including index, order, text, shape properties, inversion, picture options, data points, labels, Trendline, error bars, axis data, values, shape, and extensions.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.CategoryAxisData</description></item>
/// <item><description>DocumentModel.Drawings.Charts.ChartShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.Charts.DataLabels</description></item>
/// <item><description>DocumentModel.Drawings.Charts.DataPoint</description></item>
/// <item><description>DocumentModel.Drawings.Charts.ErrorBars</description></item>
/// <item><description>DocumentModel.Drawings.Charts.PictureOptions</description></item>
/// <item><description>DocumentModel.Drawings.Charts.SeriesText</description></item>
/// <item><description>DocumentModel.Drawings.Charts.Trendline</description></item>
/// <item><description>DocumentModel.Drawings.Charts.Values</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.BarChartSeries))]
[DataContract]
[XmlRoot("BarChartSeries", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(Bar3DChart))]
[ChildOf(typeof(BarChart))]
public partial class BarChartSeries: ModelElement<DXDC.BarChartSeries>
{
  /// <summary>
  ///   Index of the series within the chart.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.BarChartSeries.Index))]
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
  [OpenXmlProperty(nameof(DXDC.BarChartSeries.Order))]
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
  [OpenXmlProperty(nameof(DXDC.BarChartSeries.SeriesText))]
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
  [OpenXmlProperty(nameof(DXDC.BarChartSeries.ChartShapeProperties))]
  public ChartShapeProperties? ChartShapeProperties
  {
    get => GetProperty(ref _ChartShapeProperties, GetBackstageObject()?.ChartShapeProperties);
    set => SetProperty(ref _ChartShapeProperties, value);
  }
  private ChartShapeProperties? _ChartShapeProperties;

  /// <summary>
  ///   Indicates whether to invert colors if the value is negative.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.BarChartSeries.InvertIfNegative))]
  public bool? InvertIfNegative
  {
    get => GetProperty(ref _InvertIfNegative, GetBackstageObject()?.InvertIfNegative);
    set => SetProperty(ref _InvertIfNegative, value);
  }
  private bool? _InvertIfNegative;

  /// <summary>
  ///   Picture options for the series.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.BarChartSeries.PictureOptions))]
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
  ///   Shape type for the series.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Shape))]
  public Shape? Shape
  {
    get => GetElement(ref _Shape, GetBackstageObject(), typeof(DXDC.Shape));
    set => SetProperty(ref _Shape, value);
  }
  private Shape? _Shape;

  /// <summary>
  ///   Extension list for additional series properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.BarSerExtensionList))]
  public BarSerExtensionList? BarSerExtensionList
  {
    get => GetElement(ref _BarSerExtensionList, GetBackstageObject(), typeof(DXDC.BarSerExtensionList));
    set => SetProperty(ref _BarSerExtensionList, value);
  }
  private BarSerExtensionList? _BarSerExtensionList;
}

