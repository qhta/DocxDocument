namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents a collection of error bar definitions for a chart series or data points.
/// </summary>
/// <remarks>
/// <para>The following table lists the possible child types:</para>
/// <list type="bullet">
///   <item><description><see cref="T:DocumentFormat.OpenXml.Drawing.Charts.ChartShapeProperties"/> <c>&lt;c:spPr&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Drawing.Charts.NoEndCap"/> <c>&lt;c:noEndCap&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Drawing.Charts.ErrorBarValue"/> <c>&lt;c:val&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Drawing.Charts.ErrorBarType"/> <c>&lt;c:errBarType&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Drawing.Charts.ErrorDirection"/> <c>&lt;c:errDir&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Drawing.Charts.ErrorBarValueType"/> <c>&lt;c:errValType&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Drawing.Charts.ExtensionList"/> <c>&lt;c:extLst&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Drawing.Charts.Plus"/> <c>&lt;c:plus&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Drawing.Charts.Minus"/> <c>&lt;c:minus&gt;</c></description></item>
/// </list>
/// </remarks>
[OpenXmlElement(typeof(DXDC.ErrorBars))]
[DataContract]
[XmlRoot("ErrorBars", Namespace = "DocumentModel.Drawings.Charts")]
public partial class ErrorBars : ModelElement<DXDC.ErrorBars>
{
 /// <summary>
 ///   Direction of the error bar (e.g., X, Y, or both).
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXDC.ErrorDirection))]
 public XlErrorBarDirection? ErrorDirection
 {
   get => GetElement<XlErrorBarDirection?, DXDC.ErrorDirection>(ref _ErrorDirection, GetBackstageElement());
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
   get => GetElement<XlErrorBarType?, DXDC.ErrorBarType>(ref _ErrorBarType, GetBackstageElement());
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
   get => GetElement<ErrorType?, DXDC.ErrorBarValueType>(ref _ErrorBarValueType, GetBackstageElement());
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
   get => GetElement<bool?, DXDC.NoEndCap>(ref _NoEndCap, GetBackstageElement());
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
   get => GetElement<Plus?, DXDC.Plus>(ref _Plus, GetBackstageElement());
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
   get => GetElement<Minus?, DXDC.Minus>(ref _Minus, GetBackstageElement());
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
   get => GetElement<Double?, DXDC.ErrorBarValue>(ref _ErrorBarValue, GetBackstageElement());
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
   get => GetElement<ChartShapeProperties?, DXDC.ChartShapeProperties>(ref _ChartShapeProperties, GetBackstageElement());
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
   get => GetElement<IExtensionList?, DXDC.ExtensionList>(ref _ExtensionList, GetBackstageElement());
   set => SetProperty(ref _ExtensionList, value);
 }
 private IExtensionList? _ExtensionList;
}