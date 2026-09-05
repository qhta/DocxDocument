namespace DocumentModel.CustomUI;

/// <summary>
///   Defines the BackstageDropDown Class.
/// </summary>
[OpenXmlType(typeof(DXO10CUI.BackstageDropDown))]
[DataContract]
[XmlRoot("BackstageDropDown", Namespace = "DocumentModel.CustomUI")]
public partial class BackstageDropDown : ModelElement<DXO10CUI.BackstageDropDown>
{
  /// <summary>
  /// Specifies the unique identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageDropDown.Id))]
  public string? Id
  {
    get => GetStringProperty(ref _Id, GetBackstageElement()?.Id);
    set => UpdateStringField(ref _Id, value);
  }
  private string? _Id;

  /// <summary>
  /// Specifies the qualified identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageDropDown.QualifiedId))]
  public string? QualifiedId
  {
    get => GetStringProperty(ref _QualifiedId, GetBackstageElement()?.QualifiedId);
    set => UpdateStringField(ref _QualifiedId, value);
  }
  private string? _QualifiedId;

  /// <summary>
  /// Specifies an application-defined tag for the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageDropDown.Tag))]
  public string? Tag
  {
    get => GetStringProperty(ref _Tag, GetBackstageElement()?.Tag);
    set => UpdateStringField(ref _Tag, value);
  }
  private string? _Tag;

  /// <summary>
  /// Specifies the alignment of the control label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageDropDown.AlignLabel))]
  public Expand? AlignLabel
  {
    get => GetValueProperty<Expand>(ref _AlignLabel, GetBackstageElement()?.AlignLabel);
    set => UpdateField(ref _AlignLabel, value);
  }
  private Expand? _AlignLabel;

  /// <summary>
  /// Specifies the expansion position in the Backstage layout.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageDropDown.Expand))]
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
  [OpenXmlProperty(nameof(DXO10CUI.BackstageDropDown.Enabled))]
  public bool? Enabled
  {
    get => GetValueProperty<bool>(ref _Enabled, GetBackstageElement()?.Enabled);
    set => UpdateField(ref _Enabled, value);
  }
  private bool? _Enabled;

  /// <summary>
  /// Specifies the callback that returns whether the control is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageDropDown.GetEnabled))]
  public string? GetEnabled
  {
    get => GetStringProperty(ref _GetEnabled, GetBackstageElement()?.GetEnabled);
    set => UpdateStringField(ref _GetEnabled, value);
  }
  private string? _GetEnabled;

  /// <summary>
  /// Specifies the display label of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageDropDown.Label))]
  public string? Label
  {
    get => GetStringProperty(ref _Label, GetBackstageElement()?.Label);
    set => UpdateStringField(ref _Label, value);
  }
  private string? _Label;

  /// <summary>
  /// Specifies the callback that returns the control label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageDropDown.GetLabel))]
  public string? GetLabel
  {
    get => GetStringProperty(ref _GetLabel, GetBackstageElement()?.GetLabel);
    set => UpdateStringField(ref _GetLabel, value);
  }
  private string? _GetLabel;

  /// <summary>
  /// Specifies whether the control is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageDropDown.Visible))]
  public bool? Visible
  {
    get => GetValueProperty<bool>(ref _Visible, GetBackstageElement()?.Visible);
    set => UpdateField(ref _Visible, value);
  }
  private bool? _Visible;

  /// <summary>
  /// Specifies the callback that returns whether the control is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageDropDown.GetVisible))]
  public string? GetVisible
  {
    get => GetStringProperty(ref _GetVisible, GetBackstageElement()?.GetVisible);
    set => UpdateStringField(ref _GetVisible, value);
  }
  private string? _GetVisible;

  /// <summary>
  /// Specifies the callback invoked when the control action occurs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageDropDown.OnAction))]
  public string? OnAction
  {
    get => GetStringProperty(ref _OnAction, GetBackstageElement()?.OnAction);
    set => UpdateStringField(ref _OnAction, value);
  }
  private string? _OnAction;

  /// <summary>
  /// Specifies the short screen tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageDropDown.Screentip))]
  public string? Screentip
  {
    get => GetStringProperty(ref _Screentip, GetBackstageElement()?.Screentip);
    set => UpdateStringField(ref _Screentip, value);
  }
  private string? _Screentip;

  /// <summary>
  /// Specifies the callback that returns screen tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageDropDown.GetScreentip))]
  public string? GetScreentip
  {
    get => GetStringProperty(ref _GetScreentip, GetBackstageElement()?.GetScreentip);
    set => UpdateStringField(ref _GetScreentip, value);
  }
  private string? _GetScreentip;

  /// <summary>
  /// Specifies the extended super tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageDropDown.Supertip))]
  public string? Supertip
  {
    get => GetStringProperty(ref _Supertip, GetBackstageElement()?.Supertip);
    set => UpdateStringField(ref _Supertip, value);
  }
  private string? _Supertip;

  /// <summary>
  /// Specifies the callback that returns super tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageDropDown.GetSupertip))]
  public string? GetSupertip
  {
    get => GetStringProperty(ref _GetSupertip, GetBackstageElement()?.GetSupertip);
    set => UpdateStringField(ref _GetSupertip, value);
  }
  private string? _GetSupertip;

  /// <summary>
  /// Specifies the keyboard tip shown for quick access.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageDropDown.Keytip))]
  public string? Keytip
  {
    get => GetStringProperty(ref _Keytip, GetBackstageElement()?.Keytip);
    set => UpdateStringField(ref _Keytip, value);
  }
  private string? _Keytip;

  /// <summary>
  /// Specifies the callback that returns the keyboard tip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageDropDown.GetKeytip))]
  public string? GetKeytip
  {
    get => GetStringProperty(ref _GetKeytip, GetBackstageElement()?.GetKeytip);
    set => UpdateStringField(ref _GetKeytip, value);
  }
  private string? _GetKeytip;

  /// <summary>
  /// Specifies the callback that returns the selected item index.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageDropDown.GetSelectedItemIndex))]
  public string? GetSelectedItemIndex
  {
    get => GetStringProperty(ref _GetSelectedItemIndex, GetBackstageElement()?.GetSelectedItemIndex);
    set => UpdateStringField(ref _GetSelectedItemIndex, value);
  }
  private string? _GetSelectedItemIndex;

  /// <summary>
  /// Specifies sample text used to size the dropdown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageDropDown.SizeString))]
  public string? SizeString
  {
    get => GetStringProperty(ref _SizeString, GetBackstageElement()?.SizeString);
    set => UpdateStringField(ref _SizeString, value);
  }
  private string? _SizeString;

  /// <summary>
  /// Specifies the callback that returns the number of items.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageDropDown.GetItemCount))]
  public string? GetItemCount
  {
    get => GetStringProperty(ref _GetItemCount, GetBackstageElement()?.GetItemCount);
    set => UpdateStringField(ref _GetItemCount, value);
  }
  private string? _GetItemCount;

  /// <summary>
  /// Specifies the callback that returns an item label by index.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageDropDown.GetItemLabel))]
  public string? GetItemLabel
  {
    get => GetStringProperty(ref _GetItemLabel, GetBackstageElement()?.GetItemLabel);
    set => UpdateStringField(ref _GetItemLabel, value);
  }
  private string? _GetItemLabel;

  /// <summary>
  /// Specifies the callback that returns an item identifier by index.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageDropDown.GetItemID))]
  public string? GetItemID
  {
    get => GetStringProperty(ref _GetItemID, GetBackstageElement()?.GetItemID);
    set => UpdateStringField(ref _GetItemID, value);
  }
  private string? _GetItemID;

  /// <summary>
  /// Specifies the collection of static dropdown items.
  /// </summary>
  public Collection<BackstageItemType>? ItemBackstageItems
  {
    get => _ItemBackstageItems;
    set => UpdateField(ref _ItemBackstageItems, value);
  }
  private Collection<BackstageItemType>? _ItemBackstageItems;
}