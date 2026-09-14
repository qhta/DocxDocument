namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents a value axis for a chart, including crossing behavior, major and minor units, display units, and extension list.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.ChartShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.Charts.DisplayUnits</description></item>
/// <item><description>DocumentModel.Drawings.Charts.MajorGridlines</description></item>
/// <item><description>DocumentModel.Drawings.Charts.MinorGridlines</description></item>
/// <item><description>DocumentModel.Drawings.Charts.NumberingFormat</description></item>
/// <item><description>DocumentModel.Drawings.Charts.Scaling</description></item>
/// <item><description>DocumentModel.Drawings.Charts.TextProperties</description></item>
/// <item><description>DocumentModel.Drawings.Charts.Title</description></item>
/// <item><description>DocumentModel.Drawings.Charts.ValAxExtensionList</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.ValueAxis))]
[DataContract]
[XmlRoot("ValueAxis", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(PlotArea))]
public partial class ValueAxis : AbstractAxis<DXDC.ValueAxis>
{
 /// <summary>
 ///   Specifies how the axis crosses between categories or data points.
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXDC.CrossBetween))]
 public CrossBetween? CrossBetween
 {
   get => GetElement<CrossBetween?, DXDC.CrossBetween>(ref _CrossBetween, GetBackstageObject());
   set => SetProperty(ref _CrossBetween, value);
 }
 private CrossBetween? _CrossBetween;

 /// <summary>
 ///   Major unit value for the axis.
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXDC.MajorUnit))]
 public Double? MajorUnit
 {
   get => GetElement<Double?, DXDC.MajorUnit>(ref _MajorUnit, GetBackstageObject());
   set => SetProperty(ref _MajorUnit, value);
 }
 private Double? _MajorUnit;

 /// <summary>
 ///   Minor unit value for the axis.
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXDC.MinorUnit))]
 public Double? MinorUnit
 {
   get => GetElement<Double?, DXDC.MinorUnit>(ref _MinorUnit, GetBackstageObject());
   set => SetProperty(ref _MinorUnit, value);
 }
 private Double? _MinorUnit;

 /// <summary>
 ///   Display units configuration for the axis.
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXDC.DisplayUnits))]
 public DisplayUnits? DisplayUnits
 {
   get => GetElement<DisplayUnits?, DXDC.DisplayUnits>(ref _DisplayUnits, GetBackstageObject());
   set => SetProperty(ref _DisplayUnits, value);
 }
 private DisplayUnits? _DisplayUnits;

 /// <summary>
 ///   Extension list for additional value axis properties.
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXDC.ValAxExtensionList))]
 public ValAxExtensionList? ValAxExtensionList
 {
   get => GetElement<ValAxExtensionList?, DXDC.ValAxExtensionList>(ref _ValAxExtensionList, GetBackstageObject());
   set => SetProperty(ref _ValAxExtensionList, value);
 }
 private ValAxExtensionList? _ValAxExtensionList;
}
