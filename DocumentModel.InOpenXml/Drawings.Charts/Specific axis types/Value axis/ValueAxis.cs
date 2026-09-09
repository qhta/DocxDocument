namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents a value axis for a chart, including crossing behavior, major and minor units, display units, and extension list.
/// </summary>
[OpenXmlType(typeof(DXDC.ValueAxis))]
[DataContract]
[XmlRoot("ValueAxis", Namespace = "DocumentModel.Drawings.Charts")]
public partial class ValueAxis : AbstractAxis<DXDC.ValueAxis>
{
 /// <summary>
 ///   Specifies how the axis crosses between categories or data points.
 /// </summary>
 [DataMember]
  [OpenXmlElement(typeof(DXDC.CrossBetween))]
 public CrossBetween? CrossBetween
 {
   get => GetElement<CrossBetween?, DXDC.CrossBetween>(ref _CrossBetween, GetBackstageElement());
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
   get => GetElement<Double?, DXDC.MajorUnit>(ref _MajorUnit, GetBackstageElement());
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
   get => GetElement<Double?, DXDC.MinorUnit>(ref _MinorUnit, GetBackstageElement());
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
   get => GetElement<DisplayUnits?, DXDC.DisplayUnits>(ref _DisplayUnits, GetBackstageElement());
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
   get => GetElement<ValAxExtensionList?, DXDC.ValAxExtensionList>(ref _ValAxExtensionList, GetBackstageElement());
   set => SetProperty(ref _ValAxExtensionList, value);
 }
 private ValAxExtensionList? _ValAxExtensionList;
}