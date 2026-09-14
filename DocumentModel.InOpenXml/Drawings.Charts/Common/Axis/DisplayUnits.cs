namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Defines the DisplayUnits Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.DisplayUnitsLabel</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.DisplayUnits))]
[DataContract]
[XmlRoot("DisplayUnits", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(ValueAxis))]
public partial class DisplayUnits : ModelElement<DXDC.DisplayUnits>
{
 /// <summary>
 /// Specifies a custom display unit value for the axis.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXDC.CustomDisplayUnit))]
 public Double? CustomDisplayUnit
 {
   get => GetElement<Double?, DXDC.CustomDisplayUnit>(ref _CustomDisplayUnit, GetBackstageObject());
   set => SetProperty(ref _CustomDisplayUnit, value);
 }
 private Double? _CustomDisplayUnit;

 /// <summary>
 /// Specifies a built-in display unit for the axis.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXDC.BuiltInUnit))]
 public BuiltInUnit? BuiltInUnit
 {
   get => GetElement<BuiltInUnit?, DXDC.BuiltInUnit>(ref _BuiltInUnit, GetBackstageObject());
   set => SetProperty(ref _BuiltInUnit, value);
 }
 private BuiltInUnit? _BuiltInUnit;

 /// <summary>
 /// Specifies the display units label configuration.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXDC.DisplayUnitsLabel))]
 public DisplayUnitsLabel? DisplayUnitsLabel
 {
   get => GetElement<DisplayUnitsLabel?, DXDC.DisplayUnitsLabel>(ref _DisplayUnitsLabel, GetBackstageObject());
   set => SetProperty(ref _DisplayUnitsLabel, value);
 }
 private DisplayUnitsLabel? _DisplayUnitsLabel;

 /// <summary>
 /// Specifies the extension list for additional display unit settings.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXDC.ExtensionList))]
 public IExtensionList? ExtensionList
 {
   get => GetElement<IExtensionList?, DXDC.ExtensionList>(ref _ExtensionList, GetBackstageObject());
   set => SetProperty(ref _ExtensionList, value);
 }
 private IExtensionList? _ExtensionList;
}
