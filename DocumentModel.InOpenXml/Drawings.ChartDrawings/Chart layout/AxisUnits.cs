using DocumentModel.Drawings.Charts;

namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Represents the unit display information for a chart axis.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.AxisUnitsLabel</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.AxisUnits))]
[DataContract]
[XmlRoot("AxisUnits", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(Axis))]
public partial class AxisUnits: ModelElement<DXO16DCD.AxisUnits>
{
  /// <summary>
  /// Specifies the unit.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.AxisUnits.Unit))]
  public AxisUnit? Unit
  {
    get => GetProperty<AxisUnit>(ref _Unit, GetBackstageObject()?.Unit);
    set => SetProperty(ref _Unit, value);
  }
  private AxisUnit? _Unit;

  /// <summary>
  /// Specifies the axis units label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.AxisUnits.AxisUnitsLabel))]
  public AxisUnitsLabel? AxisUnitsLabel
  {
    get => GetProperty<AxisUnitsLabel>(ref _AxisUnitsLabel, GetBackstageObject()?.AxisUnitsLabel);
    set => SetProperty(ref _AxisUnitsLabel, value);
  }
  private AxisUnitsLabel? _AxisUnitsLabel;

  /// <summary>
  /// Specifies the extension list.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.AxisUnits.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}
