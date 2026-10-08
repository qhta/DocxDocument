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
  [OpenXmlElement(typeof(DXDC.CustomDisplayUnit), Order = 0)]
  public Double? CustomDisplayUnit { get => GetProperty(ref _CustomDisplayUnit); set => SetProperty(ref _CustomDisplayUnit, value); }

  private Double? _CustomDisplayUnit;
  /// <summary>
  /// Specifies a built-in display unit for the axis.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.BuiltInUnit), Order = 1)]
  public BuiltInUnit? BuiltInUnit { get => GetProperty(ref _BuiltInUnit); set => SetProperty(ref _BuiltInUnit, value); }

  private BuiltInUnit? _BuiltInUnit;
  /// <summary>
  /// Specifies the display units label configuration.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.DisplayUnitsLabel), Order = 2)]
  public DisplayUnitsLabel? DisplayUnitsLabel { get => GetProperty(ref _DisplayUnitsLabel); set => SetProperty(ref _DisplayUnitsLabel, value); }

  private DisplayUnitsLabel? _DisplayUnitsLabel;
  /// <summary>
  /// Specifies the extension list for additional display unit settings.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ExtensionList), Order = 3)]
  public IExtensionList? ExtensionList { get => GetProperty(ref _ExtensionList); set => SetProperty(ref _ExtensionList, value); }

  private IExtensionList? _ExtensionList;
}