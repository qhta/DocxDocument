namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the BackstageComboBox Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:comboBox.</para>
/// </summary>
/// <remark>
/// <para>The following table lists the possible child types:</para>
/// <list type="bullet">
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.ItemBackstageItem"/> <c>&lt;mso14:item&gt;</c></description></item>
/// </list>
/// </remark>
[OpenXmlType(typeof(DXO10CUI.BackstageComboBox))]
[DataContract]
[XmlRoot("BackstageComboBox", Namespace = "DocumentModel.CustomUI")]
public partial class BackstageComboBox : ModelElement<DXO10CUI.BackstageComboBox>
{
  /// <summary>
  /// Specifies the unique identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageComboBox.Id))]
  public String? Id
  {
    get => GetProperty(ref _Id, GetBackstageElement()?.Id);
    set => UpdateField(ref _Id, value);
  }
  private String? _Id;

  /// <summary>
  /// Specifies the qualified identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageComboBox.QualifiedId))]
  public String? QualifiedId
  {
    get => GetProperty(ref _QualifiedId, GetBackstageElement()?.QualifiedId);
    set => UpdateField(ref _QualifiedId, value);
  }
  private String? _QualifiedId;

  /// <summary>
  /// Specifies an application-defined tag for the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageComboBox.Tag))]
  public String? Tag
  {
    get => GetProperty(ref _Tag, GetBackstageElement()?.Tag);
    set => UpdateField(ref _Tag, value);
  }
  private String? _Tag;

  /// <summary>
  /// Specifies the alignment of the control label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageComboBox.AlignLabel))]
  public Expand? AlignLabel
  {
    get => GetValueProperty<Expand>(ref _AlignLabel, GetBackstageElement()?.AlignLabel);
    set => UpdateField(ref _AlignLabel, value);
  }
  private Expand? _AlignLabel;

  /// <summary>
  /// Specifies the expansion position of the control in layout.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageComboBox.Expand))]
  public Expand? Expand
  {
    get => GetValueProperty<Expand>(ref _Expand, GetBackstageElement()?.Expand);
    set => UpdateField(ref _Expand, value);
  }
  private Expand? _Expand;

  /// <summary>
  /// Specifies whether the control is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageComboBox.Enabled))]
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
  [OpenXmlProperty(nameof(DXO10CUI.BackstageComboBox.GetEnabled))]
  public String? GetEnabled
  {
    get => GetProperty(ref _GetEnabled, GetBackstageElement()?.GetEnabled);
    set => UpdateField(ref _GetEnabled, value);
  }
  private String? _GetEnabled;

  /// <summary>
  /// Specifies the display label of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageComboBox.Label))]
  public String? Label
  {
    get => GetProperty(ref _Label, GetBackstageElement()?.Label);
    set => UpdateField(ref _Label, value);
  }
  private String? _Label;

  /// <summary>
  /// Specifies the callback that returns the control label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageComboBox.GetLabel))]
  public String? GetLabel
  {
    get => GetProperty(ref _GetLabel, GetBackstageElement()?.GetLabel);
    set => UpdateField(ref _GetLabel, value);
  }
  private String? _GetLabel;

  /// <summary>
  /// Specifies whether the control is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageComboBox.Visible))]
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
  [OpenXmlProperty(nameof(DXO10CUI.BackstageComboBox.GetVisible))]
  public String? GetVisible
  {
    get => GetProperty(ref _GetVisible, GetBackstageElement()?.GetVisible);
    set => UpdateField(ref _GetVisible, value);
  }
  private String? _GetVisible;

  /// <summary>
  /// Specifies the keyboard tip shown for quick access.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageComboBox.Keytip))]
  public String? Keytip
  {
    get => GetProperty(ref _Keytip, GetBackstageElement()?.Keytip);
    set => UpdateField(ref _Keytip, value);
  }
  private String? _Keytip;

  /// <summary>
  /// Specifies the callback that returns the keyboard tip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageComboBox.GetKeytip))]
  public String? GetKeytip
  {
    get => GetProperty(ref _GetKeytip, GetBackstageElement()?.GetKeytip);
    set => UpdateField(ref _GetKeytip, value);
  }
  private String? _GetKeytip;

  /// <summary>
  /// Specifies the callback that returns the current text value.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageComboBox.GetText))]
  public String? GetText
  {
    get => GetProperty(ref _GetText, GetBackstageElement()?.GetText);
    set => UpdateField(ref _GetText, value);
  }
  private String? _GetText;

  /// <summary>
  /// Specifies the callback invoked when the text value changes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageComboBox.OnChange))]
  public String? OnChange
  {
    get => GetProperty(ref _OnChange, GetBackstageElement()?.OnChange);
    set => UpdateField(ref _OnChange, value);
  }
  private String? _OnChange;

  /// <summary>
  /// Specifies sample text used to size the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageComboBox.SizeString))]
  public String? SizeString
  {
    get => GetProperty(ref _SizeString, GetBackstageElement()?.SizeString);
    set => UpdateField(ref _SizeString, value);
  }
  private String? _SizeString;

  /// <summary>
  /// Specifies the callback that returns the number of available items.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageComboBox.GetItemCount))]
  public String? GetItemCount
  {
    get => GetProperty(ref _GetItemCount, GetBackstageElement()?.GetItemCount);
    set => UpdateField(ref _GetItemCount, value);
  }
  private String? _GetItemCount;

  /// <summary>
  /// Specifies the callback that returns an item label by index.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageComboBox.GetItemLabel))]
  public String? GetItemLabel
  {
    get => GetProperty(ref _GetItemLabel, GetBackstageElement()?.GetItemLabel);
    set => UpdateField(ref _GetItemLabel, value);
  }
  private String? _GetItemLabel;

  /// <summary>
  /// Specifies the callback that returns an item identifier by index.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageComboBox.GetItemID))]
  public String? GetItemID
  {
    get => GetProperty(ref _GetItemID, GetBackstageElement()?.GetItemID);
    set => UpdateField(ref _GetItemID, value);
  }
  private String? _GetItemID;
}