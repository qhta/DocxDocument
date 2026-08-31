namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the RadioGroup Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:radioGroup.</para>
/// </summary>
/// <remark>
/// <para>The following table lists the possible child types:</para>
/// <list type="bullet">
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.RadioButtonBackstageItem"/> <c>&lt;mso14:radioButton&gt;</c></description></item>
/// </list>
/// </remark>
[OpenXmlType(typeof(DXO10CUI.RadioGroup))]
[DataContract]
[XmlRoot("RadioGroup", Namespace = "DocumentModel.CustomUI")]
public partial class RadioGroup : ModelElement<DXO10CUI.RadioGroup>
{
  /// <summary>
  /// Specifies the unique identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.RadioGroup.Id))]
  public String? Id
  {
    get => _Id ??= (String?)GetProperty<String?>(GetBackstageElement()?.Id);
    set => UpdateField(ref _Id, value, nameof(Id));
  }
  private String? _Id;

  /// <summary>
  /// Specifies the qualified identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.RadioGroup.QualifiedId))]
  public String? QualifiedId
  {
    get => _QualifiedId ??= (String?)GetProperty<String?>(GetBackstageElement()?.QualifiedId);
    set => UpdateField(ref _QualifiedId, value, nameof(QualifiedId));
  }
  private String? _QualifiedId;

  /// <summary>
  /// Specifies an application-defined tag for the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.RadioGroup.Tag))]
  public String? Tag
  {
    get => _Tag ??= (String?)GetProperty<String?>(GetBackstageElement()?.Tag);
    set => UpdateField(ref _Tag, value, nameof(Tag));
  }
  private String? _Tag;

  /// <summary>
  /// Specifies the alignment setting for the control label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.RadioGroup.AlignLabel))]
  public Expand? AlignLabel
  {
    get => _AlignLabel ??= (Expand?)GetProperty<Expand?>(GetBackstageElement()?.AlignLabel);
    set => UpdateField(ref _AlignLabel, value, nameof(AlignLabel));
  }
  private Expand? _AlignLabel;

  /// <summary>
  /// Specifies the expansion position in the layout.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.RadioGroup.Expand))]
  public Expand? Expand
  {
    get => _Expand ??= (Expand?)GetProperty<Expand?>(GetBackstageElement()?.Expand);
    set => UpdateField(ref _Expand, value, nameof(Expand));
  }
  private Expand? _Expand;

  /// <summary>
  /// Specifies whether the control is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.RadioGroup.Enabled))]
  public Boolean? Enabled
  {
    get => _Enabled ??= (Boolean?)GetProperty<Boolean?>(GetBackstageElement()?.Enabled);
    set => UpdateField(ref _Enabled, value, nameof(Enabled));
  }
  private Boolean? _Enabled;

  /// <summary>
  /// Specifies the callback that returns enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.RadioGroup.GetEnabled))]
  public String? GetEnabled
  {
    get => _GetEnabled ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetEnabled);
    set => UpdateField(ref _GetEnabled, value, nameof(GetEnabled));
  }
  private String? _GetEnabled;

  /// <summary>
  /// Specifies the display label of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.RadioGroup.Label))]
  public String? Label
  {
    get => _Label ??= (String?)GetProperty<String?>(GetBackstageElement()?.Label);
    set => UpdateField(ref _Label, value, nameof(Label));
  }
  private String? _Label;

  /// <summary>
  /// Specifies the callback that returns label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.RadioGroup.GetLabel))]
  public String? GetLabel
  {
    get => _GetLabel ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetLabel);
    set => UpdateField(ref _GetLabel, value, nameof(GetLabel));
  }
  private String? _GetLabel;

  /// <summary>
  /// Specifies whether the control is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.RadioGroup.Visible))]
  public Boolean? Visible
  {
    get => _Visible ??= (Boolean?)GetProperty<Boolean?>(GetBackstageElement()?.Visible);
    set => UpdateField(ref _Visible, value, nameof(Visible));
  }
  private Boolean? _Visible;

  /// <summary>
  /// Specifies the callback that returns visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.RadioGroup.GetVisible))]
  public String? GetVisible
  {
    get => _GetVisible ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetVisible);
    set => UpdateField(ref _GetVisible, value, nameof(GetVisible));
  }
  private String? _GetVisible;

  /// <summary>
  /// Specifies the callback invoked when action occurs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.RadioGroup.OnAction))]
  public String? OnAction
  {
    get => _OnAction ??= (String?)GetProperty<String?>(GetBackstageElement()?.OnAction);
    set => UpdateField(ref _OnAction, value, nameof(OnAction));
  }
  private String? _OnAction;

  /// <summary>
  /// Specifies the keyboard tip shown for quick access.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.RadioGroup.Keytip))]
  public String? Keytip
  {
    get => _Keytip ??= (String?)GetProperty<String?>(GetBackstageElement()?.Keytip);
    set => UpdateField(ref _Keytip, value, nameof(Keytip));
  }
  private String? _Keytip;

  /// <summary>
  /// Specifies the callback that returns keytip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.RadioGroup.GetKeytip))]
  public String? GetKeytip
  {
    get => _GetKeytip ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetKeytip);
    set => UpdateField(ref _GetKeytip, value, nameof(GetKeytip));
  }
  private String? _GetKeytip;

  /// <summary>
  /// Specifies the callback that returns selected item index.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.RadioGroup.GetSelectedItemIndex))]
  public String? GetSelectedItemIndex
  {
    get => _GetSelectedItemIndex ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetSelectedItemIndex);
    set => UpdateField(ref _GetSelectedItemIndex, value, nameof(GetSelectedItemIndex));
  }
  private String? _GetSelectedItemIndex;

  /// <summary>
  /// Specifies the callback that returns item count.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.RadioGroup.GetItemCount))]
  public String? GetItemCount
  {
    get => _GetItemCount ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetItemCount);
    set => UpdateField(ref _GetItemCount, value, nameof(GetItemCount));
  }
  private String? _GetItemCount;

  /// <summary>
  /// Specifies the callback that returns item label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.RadioGroup.GetItemLabel))]
  public String? GetItemLabel
  {
    get => _GetItemLabel ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetItemLabel);
    set => UpdateField(ref _GetItemLabel, value, nameof(GetItemLabel));
  }
  private String? _GetItemLabel;

  /// <summary>
  /// Specifies the callback that returns item id.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.RadioGroup.GetItemID))]
  public String? GetItemID
  {
    get => _GetItemID ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetItemID);
    set => UpdateField(ref _GetItemID, value, nameof(GetItemID));
  }
  private String? _GetItemID;
}