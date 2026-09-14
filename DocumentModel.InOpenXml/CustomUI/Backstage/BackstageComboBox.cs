namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the BackstageComboBox Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:comboBox.</para>
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.CustomUI.ItemBackstageItem</description></item>
/// </list>
/// </remarks>
/// <remark>
/// <para>The following table lists the possible child types:</para>
/// <list type="bullet">
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.ItemBackstageItem"/> <c>&lt;mso14:item&gt;</c></description></item>
/// </list>
/// </remark>
[OpenXmlType(typeof(DXO10CUI.BackstageComboBox))]
[DataContract]
[XmlRoot("BackstageComboBox", Namespace = "DocumentModel.CustomUI")]
[ChildOf(typeof(BottomItemsGroupControls))]
[ChildOf(typeof(GroupBox))]
[ChildOf(typeof(LayoutContainer))]
[ChildOf(typeof(TopItemsGroupControls))]
public partial class BackstageComboBox : ModelElement<DXO10CUI.BackstageComboBox>
{
  /// <summary>
  /// Specifies the unique identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageComboBox.Id))]
  public String? Id
  {
    get => GetProperty(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private String? _Id;

  /// <summary>
  /// Specifies the qualified identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageComboBox.QualifiedId))]
  public String? QualifiedId
  {
    get => GetProperty(ref _QualifiedId, GetBackstageObject()?.QualifiedId);
    set => SetProperty(ref _QualifiedId, value);
  }
  private String? _QualifiedId;

  /// <summary>
  /// Specifies an application-defined tag for the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageComboBox.Tag))]
  public String? Tag
  {
    get => GetProperty(ref _Tag, GetBackstageObject()?.Tag);
    set => SetProperty(ref _Tag, value);
  }
  private String? _Tag;

  /// <summary>
  /// Specifies the alignment of the control label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageComboBox.AlignLabel))]
  public Expand? AlignLabel
  {
    get => GetProperty<Expand>(ref _AlignLabel, GetBackstageObject()?.AlignLabel);
    set => SetProperty(ref _AlignLabel, value);
  }
  private Expand? _AlignLabel;

  /// <summary>
  /// Specifies the expansion position of the control in layout.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageComboBox.Expand))]
  public Expand? Expand
  {
    get => GetProperty<Expand>(ref _Expand, GetBackstageObject()?.Expand);
    set => SetProperty(ref _Expand, value);
  }
  private Expand? _Expand;

  /// <summary>
  /// Specifies whether the control is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageComboBox.Enabled))]
  public Boolean? Enabled
  {
    get => GetProperty<bool>(ref _Enabled, GetBackstageObject()?.Enabled);
    set => SetProperty(ref _Enabled, value);
  }
  private Boolean? _Enabled;

  /// <summary>
  /// Specifies the callback that returns whether the control is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageComboBox.GetEnabled))]
  public String? GetEnabled
  {
    get => GetProperty(ref _GetEnabled, GetBackstageObject()?.GetEnabled);
    set => SetProperty(ref _GetEnabled, value);
  }
  private String? _GetEnabled;

  /// <summary>
  /// Specifies the display label of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageComboBox.Label))]
  public String? Label
  {
    get => GetProperty(ref _Label, GetBackstageObject()?.Label);
    set => SetProperty(ref _Label, value);
  }
  private String? _Label;

  /// <summary>
  /// Specifies the callback that returns the control label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageComboBox.GetLabel))]
  public String? GetLabel
  {
    get => GetProperty(ref _GetLabel, GetBackstageObject()?.GetLabel);
    set => SetProperty(ref _GetLabel, value);
  }
  private String? _GetLabel;

  /// <summary>
  /// Specifies whether the control is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageComboBox.Visible))]
  public Boolean? Visible
  {
    get => GetProperty<bool>(ref _Visible, GetBackstageObject()?.Visible);
    set => SetProperty(ref _Visible, value);
  }
  private Boolean? _Visible;

  /// <summary>
  /// Specifies the callback that returns whether the control is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageComboBox.GetVisible))]
  public String? GetVisible
  {
    get => GetProperty(ref _GetVisible, GetBackstageObject()?.GetVisible);
    set => SetProperty(ref _GetVisible, value);
  }
  private String? _GetVisible;

  /// <summary>
  /// Specifies the keyboard tip shown for quick access.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageComboBox.Keytip))]
  public String? Keytip
  {
    get => GetProperty(ref _Keytip, GetBackstageObject()?.Keytip);
    set => SetProperty(ref _Keytip, value);
  }
  private String? _Keytip;

  /// <summary>
  /// Specifies the callback that returns the keyboard tip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageComboBox.GetKeytip))]
  public String? GetKeytip
  {
    get => GetProperty(ref _GetKeytip, GetBackstageObject()?.GetKeytip);
    set => SetProperty(ref _GetKeytip, value);
  }
  private String? _GetKeytip;

  /// <summary>
  /// Specifies the callback that returns the current text value.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageComboBox.GetText))]
  public String? GetText
  {
    get => GetProperty(ref _GetText, GetBackstageObject()?.GetText);
    set => SetProperty(ref _GetText, value);
  }
  private String? _GetText;

  /// <summary>
  /// Specifies the callback invoked when the text value changes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageComboBox.OnChange))]
  public String? OnChange
  {
    get => GetProperty(ref _OnChange, GetBackstageObject()?.OnChange);
    set => SetProperty(ref _OnChange, value);
  }
  private String? _OnChange;

  /// <summary>
  /// Specifies sample text used to size the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageComboBox.SizeString))]
  public String? SizeString
  {
    get => GetProperty(ref _SizeString, GetBackstageObject()?.SizeString);
    set => SetProperty(ref _SizeString, value);
  }
  private String? _SizeString;

  /// <summary>
  /// Specifies the callback that returns the number of available items.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageComboBox.GetItemCount))]
  public String? GetItemCount
  {
    get => GetProperty(ref _GetItemCount, GetBackstageObject()?.GetItemCount);
    set => SetProperty(ref _GetItemCount, value);
  }
  private String? _GetItemCount;

  /// <summary>
  /// Specifies the callback that returns an item label by index.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageComboBox.GetItemLabel))]
  public String? GetItemLabel
  {
    get => GetProperty(ref _GetItemLabel, GetBackstageObject()?.GetItemLabel);
    set => SetProperty(ref _GetItemLabel, value);
  }
  private String? _GetItemLabel;

  /// <summary>
  /// Specifies the callback that returns an item identifier by index.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageComboBox.GetItemID))]
  public String? GetItemID
  {
    get => GetProperty(ref _GetItemID, GetBackstageObject()?.GetItemID);
    set => SetProperty(ref _GetItemID, value);
  }
  private String? _GetItemID;
}
