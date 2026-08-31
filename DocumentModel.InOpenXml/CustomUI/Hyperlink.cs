namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the Hyperlink Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:hyperlink.</para>
/// </summary>
[OpenXmlType(typeof(DXO10CUI.Hyperlink))]
[DataContract]
[XmlRoot("Hyperlink", Namespace = "DocumentModel.CustomUI")]
public partial class Hyperlink: ModelElement<DXO10CUI.Hyperlink>
{
  /// <summary>
  /// Specifies the unique identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.Id))]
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
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.QualifiedId))]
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
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.Tag))]
  public String? Tag
  {
    get => _Tag ??= GetObjectProperty<string>(GetBackstageElement()?.Tag);
    set => UpdateField(ref _Tag, value, nameof(Tag));
  }
  private String? _Tag;

  /// <summary>
  /// Specifies the alignment setting for the control label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.AlignLabel))]
  public Expand? AlignLabel
  {
    get => _AlignLabel ??= GetValueProperty<Expand>(GetBackstageElement()?.AlignLabel);
    set => UpdateField(ref _AlignLabel, value, nameof(AlignLabel));
  }
  private Expand? _AlignLabel;

  /// <summary>
  /// Specifies the expansion position in the layout.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.Expand))]
  public Expand? Expand
  {
    get => _Expand ??= GetValueProperty<Expand>(GetBackstageElement()?.Expand);
    set => UpdateField(ref _Expand, value, nameof(Expand));
  }
  private Expand? _Expand;

  /// <summary>
  /// Specifies whether the control is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.Enabled))]
  public Boolean? Enabled
  {
    get => _Enabled ??= GetValueProperty<bool>(GetBackstageElement()?.Enabled);
    set => UpdateField(ref _Enabled, value, nameof(Enabled));
  }
  private Boolean? _Enabled;

  /// <summary>
  /// Specifies the callback that returns enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.GetEnabled))]
  public String? GetEnabled
  {
    get => _GetEnabled ??= GetObjectProperty<string>(GetBackstageElement()?.GetEnabled);
    set => UpdateField(ref _GetEnabled, value, nameof(GetEnabled));
  }
  private String? _GetEnabled;

  /// <summary>
  /// Specifies whether the control is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.Visible))]
  public Boolean? Visible
  {
    get => _Visible ??= GetValueProperty<bool>(GetBackstageElement()?.Visible);
    set => UpdateField(ref _Visible, value, nameof(Visible));
  }
  private Boolean? _Visible;

  /// <summary>
  /// Specifies the callback that returns visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.GetVisible))]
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
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.Keytip))]
  public String? Keytip
  {
    get => _Keytip ??= GetObjectProperty<string>(GetBackstageElement()?.Keytip);
    set => UpdateField(ref _Keytip, value, nameof(Keytip));
  }
  private String? _Keytip;

  /// <summary>
  /// Specifies the callback that returns keytip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.GetKeytip))]
  public String? GetKeytip
  {
    get => _GetKeytip ??= GetObjectProperty<string>(GetBackstageElement()?.GetKeytip);
    set => UpdateField(ref _GetKeytip, value, nameof(GetKeytip));
  }
  private String? _GetKeytip;

  /// <summary>
  /// Specifies the display label of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.Label))]
  public String? Label
  {
    get => _Label ??= GetObjectProperty<string>(GetBackstageElement()?.Label);
    set => UpdateField(ref _Label, value, nameof(Label));
  }
  private String? _Label;

  /// <summary>
  /// Specifies the callback that returns label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.GetLabel))]
  public String? GetLabel
  {
    get => _GetLabel ??= GetObjectProperty<string>(GetBackstageElement()?.GetLabel);
    set => UpdateField(ref _GetLabel, value, nameof(GetLabel));
  }
  private String? _GetLabel;

  /// <summary>
  /// Specifies the callback invoked when action occurs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.OnAction))]
  public String? OnAction
  {
    get => _OnAction ??= GetObjectProperty<string>(GetBackstageElement()?.OnAction);
    set => UpdateField(ref _OnAction, value, nameof(OnAction));
  }
  private String? _OnAction;

  /// <summary>
  /// Specifies a custom image resource identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.Image))]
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
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.ImageMso))]
  public String? ImageMso
  {
    get => _ImageMso ??= GetObjectProperty<string>(GetBackstageElement()?.ImageMso);
    set => UpdateField(ref _ImageMso, value, nameof(ImageMso));
  }
  private String? _ImageMso;

  /// <summary>
  /// Specifies the callback that returns image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.GetImage))]
  public String? GetImage
  {
    get => _GetImage ??= GetObjectProperty<string>(GetBackstageElement()?.GetImage);
    set => UpdateField(ref _GetImage, value, nameof(GetImage));
  }
  private String? _GetImage;

  /// <summary>
  /// Specifies the short screen tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.Screentip))]
  public String? Screentip
  {
    get => _Screentip ??= GetObjectProperty<string>(GetBackstageElement()?.Screentip);
    set => UpdateField(ref _Screentip, value, nameof(Screentip));
  }
  private String? _Screentip;

  /// <summary>
  /// Specifies the callback that returns screentip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.GetScreentip))]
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
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.Supertip))]
  public String? Supertip
  {
    get => _Supertip ??= GetObjectProperty<string>(GetBackstageElement()?.Supertip);
    set => UpdateField(ref _Supertip, value, nameof(Supertip));
  }
  private String? _Supertip;

  /// <summary>
  /// Specifies the callback that returns supertip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.GetSupertip))]
  public String? GetSupertip
  {
    get => _GetSupertip ??= GetObjectProperty<string>(GetBackstageElement()?.GetSupertip);
    set => UpdateField(ref _GetSupertip, value, nameof(GetSupertip));
  }
  private String? _GetSupertip;

  /// <summary>
  /// Specifies the target.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.Target))]
  public String? Target
  {
    get => _Target ??= GetObjectProperty<string>(GetBackstageElement()?.Target);
    set => UpdateField(ref _Target, value, nameof(Target));
  }
  private String? _Target;

  /// <summary>
  /// Specifies the callback that returns target.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.GetTarget))]
  public String? GetTarget
  {
    get => _GetTarget ??= GetObjectProperty<string>(GetBackstageElement()?.GetTarget);
    set => UpdateField(ref _GetTarget, value, nameof(GetTarget));
  }
  private String? _GetTarget;
}