namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents a collection of error bar definitions for a chart series or data points.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.ChartShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.Charts.Minus</description></item>
/// <item><description>DocumentModel.Drawings.Charts.Plus</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.ErrorBars))]
[DataContract]
[XmlRoot("ErrorBars", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(AreaChartSeries))]
[ChildOf(typeof(BarChartSeries))]
[ChildOf(typeof(BubbleChartSeries))]
[ChildOf(typeof(LineChartSeries))]
[ChildOf(typeof(ScatterChartSeries))]
public partial class ErrorBars : ModelElement<DXDC.ErrorBars>
{
  /// <summary>
  ///   Direction of the error bar (e.g., X, Y, or both).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ErrorDirection), Order = 0)]
  public XlErrorBarDirection? ErrorDirection { get => GetProperty(ref _ErrorDirection); set => SetProperty(ref _ErrorDirection, value); }

  private XlErrorBarDirection? _ErrorDirection;
  /// <summary>
  ///   Type of error bar, such as fixed value, percentage, or standard deviation.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ErrorBarType), Order = 1)]
  public XlErrorBarType? ErrorBarType { get => GetProperty(ref _ErrorBarType); set => SetProperty(ref _ErrorBarType, value); }

  private XlErrorBarType? _ErrorBarType;
  /// <summary>
  ///   Value type for the error bar, such as custom, standard error, or standard deviation.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ErrorBarValueType), Order = 2)]
  public ErrorType? ErrorBarValueType { get => GetProperty(ref _ErrorBarValueType); set => SetProperty(ref _ErrorBarValueType, value); }

  private ErrorType? _ErrorBarValueType;
  /// <summary>
  ///   Indicates whether the error bar is rendered without an end cap.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.NoEndCap), Order = 3)]
  public bool? NoEndCap { get => GetProperty(ref _NoEndCap); set => SetProperty(ref _NoEndCap, value); }

  private bool? _NoEndCap;
  /// <summary>
  ///   Positive error range for the error bar.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Plus), Order = 4)]
  public Plus? Plus { get => GetProperty(ref _Plus); set => SetProperty(ref _Plus, value); }

  private Plus? _Plus;
  /// <summary>
  ///   Negative error range for the error bar.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Minus), Order = 5)]
  public Minus? Minus { get => GetProperty(ref _Minus); set => SetProperty(ref _Minus, value); }

  private Minus? _Minus;
  /// <summary>
  ///   Fixed value for the error bar, if applicable.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ErrorBarValue), Order = 6)]
  public Double? ErrorBarValue { get => GetProperty(ref _ErrorBarValue); set => SetProperty(ref _ErrorBarValue, value); }

  private Double? _ErrorBarValue;
  /// <summary>
  ///   Shape and visual properties for the error bar.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ChartShapeProperties), Order = 7)]
  public ChartShapeProperties? ChartShapeProperties { get => GetProperty(ref _ChartShapeProperties); set => SetProperty(ref _ChartShapeProperties, value); }

  private ChartShapeProperties? _ChartShapeProperties;
  /// <summary>
  ///   Collection of extension elements for additional error bar customization.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ExtensionList), Order = 8)]
  public IExtensionList? ExtensionList { get => GetProperty(ref _ExtensionList); set => SetProperty(ref _ExtensionList, value); }

  private IExtensionList? _ExtensionList;
}