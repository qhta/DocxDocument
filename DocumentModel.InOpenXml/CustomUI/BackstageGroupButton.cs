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
    get => _Expand ??= GetValueProperty<Expand>(GetBackstageElement()?.Expand);
    set => UpdateField(ref _Expand, value, nameof(Expand));
  }
  private Expand? _Expand;

  /// <summary>
  /// Specifies the visual style applied to the button.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.Style))]
  public ButtonStyle? Style
  {
    get => _Style ??= GetValueProperty<ButtonStyle>(GetBackstageElement()?.Style);
    set => UpdateField(ref _Style, value, nameof(Style));
  }
  private ButtonStyle? _Style;

  /// <summary>
  /// Specifies the short screen tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.Screentip))]
  public String? Screentip
  {
    get => _Screentip ??= GetObjectProperty<string>(GetBackstageElement()?.Screentip);
    set => UpdateField(ref _Screentip, value, nameof(Screentip));
  }
  private String? _Screentip;

  /// <summary>
  /// Specifies the callback that returns screen tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.GetScreentip))]
  public String? GetScreentip
  {
    get => _GetScreentip ??= GetObjectProperty<string>(GetBackstageElement()?.GetScreentip);
    set => UpdateField(ref _GetScreentip, value, nameof(GetScreentip));
  }
  private String? _GetScreentip;

  /// <summary>
  /// Specifies the extended super tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.Supertip))]
  public String? Supertip
  {
    get => _Supertip ??= GetObjectProperty<string>(GetBackstageElement()?.Supertip);
    set => UpdateField(ref _Supertip, value, nameof(Supertip));
  }
  private String? _Supertip;

  /// <summary>
  /// Specifies the callback that returns super tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.GetSupertip))]
  public String? GetSupertip
  {
    get => _GetSupertip ??= GetObjectProperty<string>(GetBackstageElement()?.GetSupertip);
    set => UpdateField(ref _GetSupertip, value, nameof(GetSupertip));
  }
  private String? _GetSupertip;

  /// <summary>
  /// Specifies the unique identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.Id))]
  public String? Id
  {
    get => _Id ??= GetObjectProperty<string>(GetBackstageElement()?.Id);
    set => UpdateField(ref _Id, value, nameof(Id));
  }
  private String? _Id;

  /// <summary>
  /// Specifies the qualified identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.QualifiedId))]
  public String? QualifiedId
  {
    get => _QualifiedId ??= GetObjectProperty<string>(GetBackstageElement()?.QualifiedId);
    set => UpdateField(ref _QualifiedId, value, nameof(QualifiedId));
  }
  private String? _QualifiedId;

  /// <summary>
  /// Specifies an application-defined tag for the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.Tag))]
  public String? Tag
  {
    get => _Tag ??= GetObjectProperty<string>(GetBackstageElement()?.Tag);
    set => UpdateField(ref _Tag, value, nameof(Tag));
  }
  private String? _Tag;

  /// <summary>
  /// Specifies the callback invoked when the control action occurs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.OnAction))]
  public String? OnAction
  {
    get => _OnAction ??= GetObjectProperty<string>(GetBackstageElement()?.OnAction);
    set => UpdateField(ref _OnAction, value, nameof(OnAction));
  }
  private String? _OnAction;

  /// <summary>
  /// Specifies whether the action is marked as definitive.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.IsDefinitive))]
  public Boolean? IsDefinitive
  {
    get => _IsDefinitive ??= GetValueProperty<bool>(GetBackstageElement()?.IsDefinitive);
    set => UpdateField(ref _IsDefinitive, value, nameof(IsDefinitive));
  }
  private Boolean? _IsDefinitive;

  /// <summary>
  /// Specifies whether the control is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.Enabled))]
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
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.GetEnabled))]
  public String? GetEnabled
  {
    get => _GetEnabled ??= GetObjectProperty<string>(GetBackstageElement()?.GetEnabled);
    set => UpdateField(ref _GetEnabled, value, nameof(GetEnabled));
  }
  private String? _GetEnabled;

  /// <summary>
  /// Specifies the display label of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.Label))]
  public String? Label
  {
    get => _Label ??= GetObjectProperty<string>(GetBackstageElement()?.Label);
    set => UpdateField(ref _Label, value, nameof(Label));
  }
  private String? _Label;

  /// <summary>
  /// Specifies the callback that returns the control label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.GetLabel))]
  public String? GetLabel
  {
    get => _GetLabel ??= GetObjectProperty<string>(GetBackstageElement()?.GetLabel);
    set => UpdateField(ref _GetLabel, value, nameof(GetLabel));
  }
  private String? _GetLabel;

  /// <summary>
  /// Specifies whether the control is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.Visible))]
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
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.GetVisible))]
  public String? GetVisible
  {
    get => _GetVisible ??= GetObjectProperty<string>(GetBackstageElement()?.GetVisible);
    set => UpdateField(ref _GetVisible, value, nameof(GetVisible));
  }
  private String? _GetVisible;

  /// <summary>
  /// Specifies the keyboard tip shown for quick access.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.Keytip))]
  public String? Keytip
  {
    get => _Keytip ??= GetObjectProperty<string>(GetBackstageElement()?.Keytip);
    set => UpdateField(ref _Keytip, value, nameof(Keytip));
  }
  private String? _Keytip;

  /// <summary>
  /// Specifies the callback that returns the keyboard tip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.GetKeytip))]
  public String? GetKeytip
  {
    get => _GetKeytip ??= GetObjectProperty<string>(GetBackstageElement()?.GetKeytip);
    set => UpdateField(ref _GetKeytip, value, nameof(GetKeytip));
  }
  private String? _GetKeytip;

  /// <summary>
  /// Specifies a custom image resource identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.Image))]
  public String? Image
  {
    get => _Image ??= GetObjectProperty<string>(GetBackstageElement()?.Image);
    set => UpdateField(ref _Image, value, nameof(Image));
  }
  private String? _Image;

  /// <summary>
  /// Specifies the built-in Office image identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.ImageMso))]
  public String? ImageMso
  {
    get => _ImageMso ??= GetObjectProperty<string>(GetBackstageElement()?.ImageMso);
    set => UpdateField(ref _ImageMso, value, nameof(ImageMso));
  }
  private String? _ImageMso;

  /// <summary>
  /// Specifies the callback that returns the control image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageGroupButton.GetImage))]
  public String? GetImage
  {
    get => _GetImage ??= GetObjectProperty<string>(GetBackstageElement()?.GetImage);
    set => UpdateField(ref _GetImage, value, nameof(GetImage));
  }
  private String? _GetImage;
}