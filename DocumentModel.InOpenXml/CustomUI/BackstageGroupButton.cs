namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the BackstageGroupButton Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:button.</para>
/// </summary>
[OpenXmlType(typeof(DXO10CUI.BackstageGroupButton))]
[DataContract]
[XmlRoot("BackstageGroupButton", Namespace = "DocumentModel.CustomUI")]
public partial class BackstageGroupButton : ModelElement<DXO10CUI.BackstageGroupButton>
{
  /// <summary>
  /// Specifies the expansion position in the Backstage layout.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.Expand))]
  public Expand? Expand
  {
    get => GetValueProperty<Expand>(ref _Expand, GetBackstageElement()?.Expand);
    set => UpdateField(ref _Expand, value);
  }
  private Expand? _Expand;

  /// <summary>
  /// Specifies the visual style applied to the button.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.Style))]
  public ButtonStyle? Style
  {
    get => GetValueProperty<ButtonStyle>(ref _Style, GetBackstageElement()?.Style);
    set => UpdateField(ref _Style, value);
  }
  private ButtonStyle? _Style;

  /// <summary>
  /// Specifies the short screen tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.Screentip))]
  public String? Screentip
  {
    get => GetStringProperty(ref _Screentip, GetBackstageElement()?.Screentip);
    set => UpdateStringField(ref _Screentip, value);
  }
  private String? _Screentip;

  /// <summary>
  /// Specifies the callback that returns screen tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.GetScreentip))]
  public String? GetScreentip
  {
    get => GetStringProperty(ref _GetScreentip, GetBackstageElement()?.GetScreentip);
    set => UpdateStringField(ref _GetScreentip, value);
  }
  private String? _GetScreentip;

  /// <summary>
  /// Specifies the extended super tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.Supertip))]
  public String? Supertip
  {
    get => GetStringProperty(ref _Supertip, GetBackstageElement()?.Supertip);
    set => UpdateStringField(ref _Supertip, value);
  }
  private String? _Supertip;

  /// <summary>
  /// Specifies the callback that returns super tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.GetSupertip))]
  public String? GetSupertip
  {
    get => GetStringProperty(ref _GetSupertip, GetBackstageElement()?.GetSupertip);
    set => UpdateStringField(ref _GetSupertip, value);
  }
  private String? _GetSupertip;

  /// <summary>
  /// Specifies the unique identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.Id))]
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
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.QualifiedId))]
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
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.Tag))]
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
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.OnAction))]
  public String? OnAction
  {
    get => GetStringProperty(ref _OnAction, GetBackstageElement()?.OnAction);
    set => UpdateStringField(ref _OnAction, value);
  }
  private String? _OnAction;

  /// <summary>
  /// Specifies whether the action is marked as definitive.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.IsDefinitive))]
  public Boolean? IsDefinitive
  {
    get => GetValueProperty<bool>(ref _IsDefinitive, GetBackstageElement()?.IsDefinitive);
    set => UpdateField(ref _IsDefinitive, value);
  }
  private Boolean? _IsDefinitive;

  /// <summary>
  /// Specifies whether the control is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.Enabled))]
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
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.GetEnabled))]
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
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.Label))]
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
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.GetLabel))]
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
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.Visible))]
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
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.GetVisible))]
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
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.Keytip))]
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
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.GetKeytip))]
  public String? GetKeytip
  {
    get => GetStringProperty(ref _GetKeytip, GetBackstageElement()?.GetKeytip);
    set => UpdateStringField(ref _GetKeytip, value);
  }
  private String? _GetKeytip;

  /// <summary>
  /// Specifies a custom image resource identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.Image))]
  public String? Image
  {
    get => GetStringProperty(ref _Image, GetBackstageElement()?.Image);
    set => UpdateStringField(ref _Image, value);
  }
  private String? _Image;

  /// <summary>
  /// Specifies the built-in Office image identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.ImageMso))]
  public String? ImageMso
  {
    get => GetStringProperty(ref _ImageMso, GetBackstageElement()?.ImageMso);
    set => UpdateStringField(ref _ImageMso, value);
  }
  private String? _ImageMso;

  /// <summary>
  /// Specifies the callback that returns the control image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.GetImage))]
  public String? GetImage
  {
    get => GetStringProperty(ref _GetImage, GetBackstageElement()?.GetImage);
    set => UpdateStringField(ref _GetImage, value);
  }
  private String? _GetImage;
}