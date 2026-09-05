namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the BackstageMenuCheckBox Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:checkBox.</para>
/// </summary>
[OpenXmlType(typeof(DXO10CUI.BackstageMenuCheckBox))]
[DataContract]
[XmlRoot("BackstageMenuCheckBox", Namespace = "DocumentModel.CustomUI")]
public partial class BackstageMenuCheckBox: ModelElement<DXO10CUI.BackstageMenuCheckBox>
{
  /// <summary>
  /// Specifies descriptive text associated with the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuCheckBox.Description))]
  public String? Description
  {
    get => GetStringProperty(ref _Description, GetBackstageElement()?.Description);
    set => UpdateStringField(ref _Description, value);
  }
  private String? _Description;

  /// <summary>
  /// Specifies the callback that returns the description text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuCheckBox.GetDescription))]
  public String? GetDescription
  {
    get => GetStringProperty(ref _GetDescription, GetBackstageElement()?.GetDescription);
    set => UpdateStringField(ref _GetDescription, value);
  }
  private String? _GetDescription;

  /// <summary>
  /// Specifies the unique identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuCheckBox.Id))]
  public String? Id
  {
    get => GetStringProperty(ref _Id, GetBackstageElement()?.Id);
    set => UpdateStringField(ref _Id, value);
  }
  private String? _Id;

  /// <summary>
  /// Specifies the qualified identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuCheckBox.QualifiedId))]
  public String? QualifiedId
  {
    get => GetStringProperty(ref _QualifiedId, GetBackstageElement()?.QualifiedId);
    set => UpdateStringField(ref _QualifiedId, value);
  }
  private String? _QualifiedId;

  /// <summary>
  /// Specifies an application-defined tag for the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuCheckBox.Tag))]
  public String? Tag
  {
    get => GetStringProperty(ref _Tag, GetBackstageElement()?.Tag);
    set => UpdateStringField(ref _Tag, value);
  }
  private String? _Tag;

  /// <summary>
  /// Specifies the callback invoked when the control action occurs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuCheckBox.OnAction))]
  public String? OnAction
  {
    get => GetStringProperty(ref _OnAction, GetBackstageElement()?.OnAction);
    set => UpdateStringField(ref _OnAction, value);
  }
  private String? _OnAction;

  /// <summary>
  /// Specifies the callback that returns the checked state.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuCheckBox.GetPressed))]
  public String? GetPressed
  {
    get => GetStringProperty(ref _GetPressed, GetBackstageElement()?.GetPressed);
    set => UpdateStringField(ref _GetPressed, value);
  }
  private String? _GetPressed;

  /// <summary>
  /// Specifies whether the control is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuCheckBox.Enabled))]
  public Boolean? Enabled
  {
    get => GetValueProperty<bool>(ref _Enabled, GetBackstageElement()?.Enabled);
    set => UpdateField(ref _Enabled, value);
  }
  private Boolean? _Enabled;

  /// <summary>
  /// Specifies the callback that returns whether the control is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuCheckBox.GetEnabled))]
  public String? GetEnabled
  {
    get => GetStringProperty(ref _GetEnabled, GetBackstageElement()?.GetEnabled);
    set => UpdateStringField(ref _GetEnabled, value);
  }
  private String? _GetEnabled;

  /// <summary>
  /// Specifies the display label of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuCheckBox.Label))]
  public String? Label
  {
    get => GetStringProperty(ref _Label, GetBackstageElement()?.Label);
    set => UpdateStringField(ref _Label, value);
  }
  private String? _Label;

  /// <summary>
  /// Specifies the callback that returns the control label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuCheckBox.GetLabel))]
  public String? GetLabel
  {
    get => GetStringProperty(ref _GetLabel, GetBackstageElement()?.GetLabel);
    set => UpdateStringField(ref _GetLabel, value);
  }
  private String? _GetLabel;

  /// <summary>
  /// Specifies whether the control is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuCheckBox.Visible))]
  public Boolean? Visible
  {
    get => GetValueProperty<bool>(ref _Visible, GetBackstageElement()?.Visible);
    set => UpdateField(ref _Visible, value);
  }
  private Boolean? _Visible;

  /// <summary>
  /// Specifies the callback that returns whether the control is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuCheckBox.GetVisible))]
  public String? GetVisible
  {
    get => GetStringProperty(ref _GetVisible, GetBackstageElement()?.GetVisible);
    set => UpdateStringField(ref _GetVisible, value);
  }
  private String? _GetVisible;

  /// <summary>
  /// Specifies the keyboard tip shown for quick access.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuCheckBox.Keytip))]
  public String? Keytip
  {
    get => GetStringProperty(ref _Keytip, GetBackstageElement()?.Keytip);
    set => UpdateStringField(ref _Keytip, value);
  }
  private String? _Keytip;

  /// <summary>
  /// Specifies the callback that returns the keyboard tip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuCheckBox.GetKeytip))]
  public String? GetKeytip
  {
    get => GetStringProperty(ref _GetKeytip, GetBackstageElement()?.GetKeytip);
    set => UpdateStringField(ref _GetKeytip, value);
  }
  private String? _GetKeytip;
}