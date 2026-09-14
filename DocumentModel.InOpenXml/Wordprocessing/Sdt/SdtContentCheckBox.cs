namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents the configuration for a checkbox content control in a structured document tag (SDT) in a Wordprocessing document.
/// This class provides properties for checked state, checked symbol, and unchecked symbol, enabling advanced customization and management of checkbox controls in SDTs.
/// </summary>
[OpenXmlType(typeof(DXO10W.SdtContentCheckBox))]
[DataContract]
[XmlRoot("SdtContentCheckBox", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DMD.GraphicData))]
[ChildOf(typeof(SdtProperties))]
public partial class SdtContentCheckBox: ModelElement<DXO10W.SdtContentCheckBox>
{
  /// <summary>
  /// Indicates whether the checkbox is checked.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.SdtContentCheckBox.Checked))]
  public Boolean? Checked
  {
    get => GetProperty<bool>(ref _Checked, GetBackstageObject()?.Checked);
    set => SetProperty(ref _Checked, value);
  }
  private Boolean? _Checked;

  /// <summary>
  /// Symbol used to represent the checked state of the checkbox.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.SdtContentCheckBox.CheckedState))]
  public CheckBoxSymbolType? CheckedState
  {
    get => GetProperty<CheckBoxSymbolType>(ref _CheckedState, GetBackstageObject()?.CheckedState);
    set => SetProperty(ref _CheckedState, value);
  }
  private CheckBoxSymbolType? _CheckedState;

  /// <summary>
  /// Symbol used to represent the unchecked state of the checkbox.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.SdtContentCheckBox.UncheckedState))]
  public CheckBoxSymbolType? UncheckedState
  {
    get => GetProperty<CheckBoxSymbolType>(ref _UncheckedState, GetBackstageObject()?.UncheckedState);
    set => SetProperty(ref _UncheckedState, value);
  }
  private CheckBoxSymbolType? _UncheckedState;
}