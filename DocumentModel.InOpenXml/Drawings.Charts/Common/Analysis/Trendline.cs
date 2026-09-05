namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a trendline definition for a chart series or data set.
///   A trendline is a graphical representation of trends in data, such as linear, polynomial, or moving average, and is used to analyze patterns or forecast future values.
///   This class provides configuration for trendline type, order, period, display options, and visual properties.
/// </summary>
[OpenXmlType(typeof(DXDC.Trendline))]
[DataContract]
[XmlRoot("Trendline", Namespace = "DocumentModel.Drawings.Charts")]
public partial class Trendline: ModelElement<DXDC.Trendline>
{
  /// <summary>
  ///   Name of the trendline, used for identification or display in the chart legend.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.TrendlineName))]
  public string? TrendlineName
  {
    get => GetElement<string, DXDC.TrendlineName>(ref _TrendlineName, GetBackstageElement());
    set => UpdateStringField(ref _TrendlineName, value, nameof(TrendlineName));
  }

  private string? _TrendlineName;

  /// <summary>
  ///   Visual and shape properties for the trendline.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ChartShapeProperties))]
  public ChartShapeProperties? ChartShapeProperties
  {
    get => GetElement<ChartShapeProperties, DXDC.ChartShapeProperties>(ref _ChartShapeProperties, GetBackstageElement());
    set => UpdateField(ref _ChartShapeProperties, value, nameof(ChartShapeProperties));
  }

  private ChartShapeProperties? _ChartShapeProperties;

  /// <summary>
  ///   Type of trendline, such as linear, exponential, or polynomial.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.TrendlineType))]
  public TrendlineType? TrendlineType
  {
    get => GetElement<TrendlineType?, DXDC.TrendlineType>(ref _TrendlineType, GetBackstageElement());
    set => UpdateField(ref _TrendlineType, value, nameof(TrendlineType));
  }

  private TrendlineType? _TrendlineType;

  /// <summary>
  ///   Order of the polynomial trendline, if applicable.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.PolynomialOrder))]
  public Byte? PolynomialOrder
  {
    get => GetElement<Byte?, DXDC.PolynomialOrder>(ref _PolynomialOrder, GetBackstageElement());
    set => UpdateField(ref _PolynomialOrder, value, nameof(PolynomialOrder));
  }

  private Byte? _PolynomialOrder;

  /// <summary>
  ///   Period for moving average or similar trendline types.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Period))]
  public UInt32? Period
  {
    get => GetElement<UInt32?, DXDC.Period>(ref _Period, GetBackstageElement());
    set => UpdateField(ref _Period, value, nameof(Period));
  }

  private UInt32? _Period;

  /// <summary>
  ///   Number of units the trendline is extended forward beyond the data.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Forward))]
  public Double? Forward
  {
    get => GetElement<Double?, DXDC.Forward>(ref _Forward, GetBackstageElement());
    set => UpdateField(ref _Forward, value, nameof(Forward));
  }

  private Double? _Forward;

  /// <summary>
  ///   Number of units the trendline is extended backward before the data.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Backward))]
  public Double? Backward
  {
    get => GetElement<Double?, DXDC.Backward>(ref _Backward, GetBackstageElement());
    set => UpdateField(ref _Backward, value, nameof(Backward));
  }

  private Double? _Backward;

  /// <summary>
  ///   Intercept value for the trendline, if specified.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Intercept))]
  public Double? Intercept
  {
    get => GetElement<Double?, DXDC.Intercept>(ref _Intercept, GetBackstageElement());
    set => UpdateField(ref _Intercept, value, nameof(Intercept));
  }

  private Double? _Intercept;

  /// <summary>
  ///   Indicates whether the R-squared value is displayed on the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.DisplayRSquaredValue))]
  public bool? DisplayRSquaredValue
  {
    get => GetElement<bool?, DXDC.DisplayRSquaredValue>(ref _DisplayRSquaredValue, GetBackstageElement());
    set => UpdateField(ref _DisplayRSquaredValue, value, nameof(DisplayRSquaredValue));
  }

  private bool? _DisplayRSquaredValue;

  /// <summary>
  ///   Indicates whether the trendline equation is displayed on the chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.DisplayEquation))]
  public bool? DisplayEquation
  {
    get => GetElement<bool?, DXDC.DisplayEquation>(ref _DisplayEquation, GetBackstageElement());
    set => UpdateField(ref _DisplayEquation, value, nameof(DisplayEquation));
  }

  private bool? _DisplayEquation;

  /// <summary>
  ///   Label for the trendline, providing additional information or customization.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.TrendlineLabel))]
  public TrendlineLabel? TrendlineLabel
  {
    get => GetElement<TrendlineLabel, DXDC.TrendlineLabel>(ref _TrendlineLabel, GetBackstageElement());
    set => UpdateField(ref _TrendlineLabel, value, nameof(TrendlineLabel));
  }

  private TrendlineLabel? _TrendlineLabel;

  /// <summary>
  ///   Collection of extension elements for additional trendline customization.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetElement<IExtensionList, DXDC.ExtensionList>(ref _ExtensionList, GetBackstageElement());
    set => UpdateField(ref _ExtensionList, value, nameof(ExtensionList));
  }

  private IExtensionList? _ExtensionList;
}