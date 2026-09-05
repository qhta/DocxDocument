namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the BackstageCheckBox Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:checkBox.</para>
/// </summary>
[OpenXmlType(typeof(DXO10CUI.BackstageCheckBox))]
[DataContract]
[XmlRoot("BackstageCheckBox", Namespace = "DocumentModel.CustomUI")]
public partial class BackstageCheckBox: ModelElement<DXO10CUI.BackstageCheckBox>
{
  /// <summary>
  /// Specifies the layout expansion position for the checkbox control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageCheckBox.Expand))]
  public Expand? Expand
  {
    get => _Expand ??= GetValueProperty<Expand>(GetBackstageElement()?.Expand);
    set => UpdateField(ref _Expand, value, nameof(Expand));
  }
  private Expand? _Expand;

  /// <summary>
  /// Specifies the descriptive text associated with the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageCheckBox.Description))]
  public String? Description
  {
    get => _Description ??= GetStringProperty(GetBackstageElement()?.Description);
    set => UpdateStringField(ref _Description, value, nameof(Description));
  }
  private String? _Description;

  /// <summary>
  /// Specifies the callback that returns the control description at runtime.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageCheckBox.GetDescription))]
  public String? GetDescription
  {
    get => _GetDescription ??= GetStringProperty(GetBackstageElement()?.GetDescription);
    set => UpdateStringField(ref _GetDescription, value, nameof(GetDescription));
  }
  private String? _GetDescription;

  /// <summary>
  /// Specifies the short screen tip text for the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageCheckBox.Screentip))]
  public String? Screentip
  {
    get => _Screentip ??= GetStringProperty(GetBackstageElement()?.Screentip);
    set => UpdateStringField(ref _Screentip, value, nameof(Screentip));
  }
  private String? _Screentip;

  /// <summary>
  /// Specifies the callback that returns the screen tip text at runtime.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageCheckBox.GetScreentip))]
  public String? GetScreentip
  {
    get => _GetScreentip ??= GetStringProperty(GetBackstageElement()?.GetScreentip);
    set => UpdateStringField(ref _GetScreentip, value, nameof(GetScreentip));
  }
  private String? _GetScreentip;

  /// <summary>
  /// Specifies the extended super tip text for the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageCheckBox.Supertip))]
  public String? Supertip
  {
    get => _Supertip ??= GetStringProperty(GetBackstageElement()?.Supertip);
    set => UpdateStringField(ref _Supertip, value, nameof(Supertip));
  }
  private String? _Supertip;

  /// <summary>
  /// Specifies the callback that returns the super tip text at runtime.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageCheckBox.GetSupertip))]
  public String? GetSupertip
  {
    get => _GetSupertip ??= GetStringProperty(GetBackstageElement()?.GetSupertip);
    set => UpdateStringField(ref _GetSupertip, value, nameof(GetSupertip));
  }
  private String? _GetSupertip;

  /// <summary>
  /// Specifies the unique identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageCheckBox.Id))]
  public String? Id
  {
    get => _Id ??= GetStringProperty(GetBackstageElement()?.Id);
    set => UpdateStringField(ref _Id, value, nameof(Id));
  }
  private String? _Id;

  /// <summary>
  /// Specifies the qualified identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageCheckBox.QualifiedId))]
  public String? QualifiedId
  {
    get => _QualifiedId ??= GetStringProperty(GetBackstageElement()?.QualifiedId);
    set => UpdateStringField(ref _QualifiedId, value, nameof(QualifiedId));
  }
  private String? _QualifiedId;

  /// <summary>
  /// Specifies an application-defined tag for the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageCheckBox.Tag))]
  public String? Tag
  {
    get => _Tag ??= GetStringProperty(GetBackstageElement()?.Tag);
    set => UpdateStringField(ref _Tag, value, nameof(Tag));
  }
  private String? _Tag;

  /// <summary>
  /// Specifies the callback invoked when the control action occurs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageCheckBox.OnAction))]
  public String? OnAction
  {
    get => _OnAction ??= GetStringProperty(GetBackstageElement()?.OnAction);
    set => UpdateStringField(ref _OnAction, value, nameof(OnAction));
  }
  private String? _OnAction;

  /// <summary>
  /// Specifies the callback that returns the pressed state at runtime.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageCheckBox.GetPressed))]
  public String? GetPressed
  {
    get => _GetPressed ??= GetStringProperty(GetBackstageElement()?.GetPressed);
    set => UpdateStringField(ref _GetPressed, value, nameof(GetPressed));
  }
  private String? _GetPressed;

  /// <summary>
  /// Specifies whether the control is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageCheckBox.Enabled))]
  public Boolean? Enabled
  {
    get => _Enabled ??= GetValueProperty<bool>(GetBackstageElement()?.Enabled);
    set => UpdateField(ref _Enabled, value, nameof(Enabled));
  }
  private Boolean? _Enabled;

  /// <summary>
  /// Specifies the callback that returns whether the control is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageCheckBox.GetEnabled))]
  public String? GetEnabled
  {
    get => _GetEnabled ??= GetStringProperty(GetBackstageElement()?.GetEnabled);
    set => UpdateStringField(ref _GetEnabled, value, nameof(GetEnabled));
  }
  private String? _GetEnabled;

  /// <summary>
  /// Specifies the display label of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageCheckBox.Label))]
  public String? Label
  {
    get => _Label ??= GetStringProperty(GetBackstageElement()?.Label);
    set => UpdateStringField(ref _Label, value, nameof(Label));
  }
  private String? _Label;

  /// <summary>
  /// Specifies the callback that returns the control label at runtime.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageCheckBox.GetLabel))]
  public String? GetLabel
  {
    get => _GetLabel ??= GetStringProperty(GetBackstageElement()?.GetLabel);
    set => UpdateStringField(ref _GetLabel, value, nameof(GetLabel));
  }
  private String? _GetLabel;

  /// <summary>
  /// Specifies whether the control is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageCheckBox.Visible))]
  public Boolean? Visible
  {
    get => _Visible ??= GetValueProperty<bool>(GetBackstageElement()?.Visible);
    set => UpdateField(ref _Visible, value, nameof(Visible));
  }
  private Boolean? _Visible;

  /// <summary>
  /// Specifies the callback that returns whether the control is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageCheckBox.GetVisible))]
  public String? GetVisible
  {
    get => _GetVisible ??= GetStringProperty(GetBackstageElement()?.GetVisible);
    set => UpdateStringField(ref _GetVisible, value, nameof(GetVisible));
  }
  private String? _GetVisible;

  /// <summary>
  /// Specifies the keyboard tip shown for quick access.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageCheckBox.Keytip))]
  public String? Keytip
  {
    get => _Keytip ??= GetStringProperty(GetBackstageElement()?.Keytip);
    set => UpdateStringField(ref _Keytip, value, nameof(Keytip));
  }
  private String? _Keytip;

  /// <summary>
  /// Specifies the callback that returns the keyboard tip at runtime.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageCheckBox.GetKeytip))]
  public String? GetKeytip
  {
    get => _GetKeytip ??= GetStringProperty(GetBackstageElement()?.GetKeytip);
    set => UpdateStringField(ref _GetKeytip, value, nameof(GetKeytip));
  }
  private String? _GetKeytip;
}