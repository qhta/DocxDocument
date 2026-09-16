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
  [OpenXmlElement(typeof(DXDC.ErrorDirection))]
 public XlErrorBarDirection? ErrorDirection
 {
   get => GetElement(ref _ErrorDirection, GetBackstageObject(), typeof(DXDC.ErrorDirection));
   set => SetProperty(ref _ErrorDirection, value);
 }
 private XlErrorBarDirection? _ErrorDirection;

 /// <summary>
 ///   Type of error bar, such as fixed value, percentage, or standard deviation.
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXDC.ErrorBarType))]
 public XlErrorBarType? ErrorBarType
 {
   get => GetElement(ref _ErrorBarType, GetBackstageObject(), typeof(DXDC.ErrorBarType));
   set => SetProperty(ref _ErrorBarType, value);
 }
 private XlErrorBarType? _ErrorBarType;

 /// <summary>
 ///   Value type for the error bar, such as custom, standard error, or standard deviation.
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXDC.ErrorBarValueType))]
 public ErrorType? ErrorBarValueType
 {
   get => GetElement(ref _ErrorBarValueType, GetBackstageObject(), typeof(DXDC.ErrorBarValueType));
   set => SetProperty(ref _ErrorBarValueType, value);
 }
 private ErrorType? _ErrorBarValueType;

 /// <summary>
 ///   Indicates whether the error bar is rendered without an end cap.
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXDC.NoEndCap))]
 public bool? NoEndCap
 {
   get => GetElement(ref _NoEndCap, GetBackstageObject(), typeof(DXDC.NoEndCap));
   set => SetProperty(ref _NoEndCap, value);
 }
 private bool? _NoEndCap;

 /// <summary>
 ///   Positive error range for the error bar.
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXDC.Plus))]
 public Plus? Plus
 {
   get => GetElement(ref _Plus, GetBackstageObject(), typeof(DXDC.Plus));
   set => SetProperty(ref _Plus, value);
 }
 private Plus? _Plus;

 /// <summary>
 ///   Negative error range for the error bar.
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXDC.Minus))]
 public Minus? Minus
 {
   get => GetElement(ref _Minus, GetBackstageObject(), typeof(DXDC.Minus));
   set => SetProperty(ref _Minus, value);
 }
 private Minus? _Minus;

 /// <summary>
 ///   Fixed value for the error bar, if applicable.
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXDC.ErrorBarValue))]
 public Double? ErrorBarValue
 {
   get => GetElement(ref _ErrorBarValue, GetBackstageObject(), typeof(DXDC.ErrorBarValue));
   set => SetProperty(ref _ErrorBarValue, value);
 }
 private Double? _ErrorBarValue;

 /// <summary>
 ///   Shape and visual properties for the error bar.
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
 ///   Collection of extension elements for additional error bar customization.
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
