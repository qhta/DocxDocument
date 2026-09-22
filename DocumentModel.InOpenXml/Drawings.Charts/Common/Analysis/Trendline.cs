namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a trendline definition for a chart series or data set.
///   A trendline is a graphical representation of trends in data, such as linear, polynomial, or moving average, and is used to analyze patterns or forecast future values.
///   This class provides configuration for trendline type, order, period, display options, and visual properties.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.ChartShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.Charts.TrendlineLabel</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.Trendline))]
[DataContract]
[XmlRoot("Trendline", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(AreaChartSeries))]
[ChildOf(typeof(BarChartSeries))]
[ChildOf(typeof(BubbleChartSeries))]
[ChildOf(typeof(LineChartSeries))]
[ChildOf(typeof(ScatterChartSeries))]
public partial class Trendline: ModelElement<DXDC.Trendline>
{
  /// <summary>
  ///   Name of the trendline, used for identification or display in the chart legend.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.TrendlineName))]
  public string? TrendlineName
  {
    get => GetProperty(ref _TrendlineName);
    set => SetProperty(ref _TrendlineName, value);
  }
  private string? _TrendlineName;

  /// <summary>
  ///   Visual and shape properties for the trendline.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ChartShapeProperties))]
  public ChartShapeProperties? ChartShapeProperties
  {
    get => GetProperty(ref _ChartShapeProperties);
    set => SetProperty(ref _ChartShapeProperties, value);
  }
  private ChartShapeProperties? _ChartShapeProperties;

  /// <summary>
  ///   Type of trendline, such as linear, exponential, or polynomial.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.TrendlineType))]
  public TrendlineType? TrendlineType
  {
    get => GetProperty(ref _TrendlineType);
    set => SetProperty(ref _TrendlineType, value);
  }
  private TrendlineType? _TrendlineType;

  /// <summary>
  ///   Order of the polynomial trendline, if applicable.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.PolynomialOrder))]
  public Byte? PolynomialOrder
  {
    get => GetProperty(ref _PolynomialOrder);
    set => SetProperty(ref _PolynomialOrder, value);
  }
  private Byte? _PolynomialOrder;

  /// <summary>
  ///   Period for moving average or similar trendline types.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Period))]
  public UInt32? Period
  {
    get => GetProperty(ref _Period);
    set => SetProperty(ref _Period, value);
  }
  private UInt32? _Period;

  /// <summary>
  ///   Number of units the trendline is extended forward beyond the data.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Forward))]
  public Double? Forward
  {
    get => GetProperty(ref _Forward);
    set => SetProperty(ref _Forward, value);
  }
  private Double? _Forward;

  /// <summary>
  ///   Number of units the trendline is extended backward before the data.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Backward))]
  public Double? Backward
  {
    get => GetProperty(ref _Backward);
    set => SetProperty(ref _Backward, value);
  }
  private Double? _Backward;

  /// <summary>
  ///   Intercept value for the trendline, if specified.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Intercept))]
  public Double? Intercept
  {
    get => GetProperty(ref _Intercept);
    set => SetProperty(ref _Intercept, value);
  }
  private Double? _Intercept;

  /// <summary>
  ///   Indicates whether the R-squared value is displayed on the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.DisplayRSquaredValue))]
  public bool? DisplayRSquaredValue
  {
    get => GetProperty(ref _DisplayRSquaredValue);
    set => SetProperty(ref _DisplayRSquaredValue, value);
  }
  private bool? _DisplayRSquaredValue;

  /// <summary>
  ///   Indicates whether the trendline equation is displayed on the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.DisplayEquation))]
  public bool? DisplayEquation
  {
    get => GetProperty(ref _DisplayEquation);
    set => SetProperty(ref _DisplayEquation, value);
  }
  private bool? _DisplayEquation;

  /// <summary>
  ///   Label for the trendline, providing additional information or customization.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.TrendlineLabel))]
  public TrendlineLabel? TrendlineLabel
  {
    get => GetProperty(ref _TrendlineLabel);
    set => SetProperty(ref _TrendlineLabel, value);
  }
  private TrendlineLabel? _TrendlineLabel;

  /// <summary>
  ///   Collection of extension elements for additional trendline customization.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty(ref _ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}
