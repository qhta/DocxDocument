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
    get => GetElement(ref _TrendlineName, GetBackstageObject(), typeof(DXDC.TrendlineName));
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
    get => GetElement(ref _ChartShapeProperties, GetBackstageObject(), typeof(DXDC.ChartShapeProperties));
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
    get => GetElement(ref _TrendlineType, GetBackstageObject(), typeof(DXDC.TrendlineType));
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
    get => GetElement(ref _PolynomialOrder, GetBackstageObject(), typeof(DXDC.PolynomialOrder));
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
    get => GetElement(ref _Period, GetBackstageObject(), typeof(DXDC.Period));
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
    get => GetElement(ref _Forward, GetBackstageObject(), typeof(DXDC.Forward));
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
    get => GetElement(ref _Backward, GetBackstageObject(), typeof(DXDC.Backward));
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
    get => GetElement(ref _Intercept, GetBackstageObject(), typeof(DXDC.Intercept));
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
    get => GetElement(ref _DisplayRSquaredValue, GetBackstageObject(), typeof(DXDC.DisplayRSquaredValue));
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
    get => GetElement(ref _DisplayEquation, GetBackstageObject(), typeof(DXDC.DisplayEquation));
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
    get => GetElement(ref _TrendlineLabel, GetBackstageObject(), typeof(DXDC.TrendlineLabel));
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
    get => GetElement(ref _ExtensionList, GetBackstageObject(), typeof(DXDC.ExtensionList));
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}
