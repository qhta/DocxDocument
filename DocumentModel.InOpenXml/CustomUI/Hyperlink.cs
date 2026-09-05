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
    get => _Id ??= GetStringProperty(GetBackstageElement()?.Id);
    set => UpdateStringField(ref _Id, value, nameof(Id));
  }
  private String? _Id;

  /// <summary>
  /// Specifies the qualified identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.QualifiedId))]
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
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.Tag))]
  public String? Tag
  {
    get => _Tag ??= GetStringProperty(GetBackstageElement()?.Tag);
    set => UpdateStringField(ref _Tag, value, nameof(Tag));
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
    get => _GetEnabled ??= GetStringProperty(GetBackstageElement()?.GetEnabled);
    set => UpdateStringField(ref _GetEnabled, value, nameof(GetEnabled));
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
    get => _GetVisible ??= GetStringProperty(GetBackstageElement()?.GetVisible);
    set => UpdateStringField(ref _GetVisible, value, nameof(GetVisible));
  }
  private String? _GetVisible;

  /// <summary>
  /// Specifies the keyboard tip shown for quick access.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.Keytip))]
  public String? Keytip
  {
    get => _Keytip ??= GetStringProperty(GetBackstageElement()?.Keytip);
    set => UpdateStringField(ref _Keytip, value, nameof(Keytip));
  }
  private String? _Keytip;

  /// <summary>
  /// Specifies the callback that returns keytip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.GetKeytip))]
  public String? GetKeytip
  {
    get => _GetKeytip ??= GetStringProperty(GetBackstageElement()?.GetKeytip);
    set => UpdateStringField(ref _GetKeytip, value, nameof(GetKeytip));
  }
  private String? _GetKeytip;

  /// <summary>
  /// Specifies the display label of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.Label))]
  public String? Label
  {
    get => _Label ??= GetStringProperty(GetBackstageElement()?.Label);
    set => UpdateStringField(ref _Label, value, nameof(Label));
  }
  private String? _Label;

  /// <summary>
  /// Specifies the callback that returns label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.GetLabel))]
  public String? GetLabel
  {
    get => _GetLabel ??= GetStringProperty(GetBackstageElement()?.GetLabel);
    set => UpdateStringField(ref _GetLabel, value, nameof(GetLabel));
  }
  private String? _GetLabel;

  /// <summary>
  /// Specifies the callback invoked when action occurs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.OnAction))]
  public String? OnAction
  {
    get => _OnAction ??= GetStringProperty(GetBackstageElement()?.OnAction);
    set => UpdateStringField(ref _OnAction, value, nameof(OnAction));
  }
  private String? _OnAction;

  /// <summary>
  /// Specifies a custom image resource identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.Image))]
  public String? Image
  {
    get => _Image ??= GetStringProperty(GetBackstageElement()?.Image);
    set => UpdateStringField(ref _Image, value, nameof(Image));
  }
  private String? _Image;

  /// <summary>
  /// Specifies the built-in Office image identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.ImageMso))]
  public String? ImageMso
  {
    get => _ImageMso ??= GetStringProperty(GetBackstageElement()?.ImageMso);
    set => UpdateStringField(ref _ImageMso, value, nameof(ImageMso));
  }
  private String? _ImageMso;

  /// <summary>
  /// Specifies the callback that returns image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.GetImage))]
  public String? GetImage
  {
    get => _GetImage ??= GetStringProperty(GetBackstageElement()?.GetImage);
    set => UpdateStringField(ref _GetImage, value, nameof(GetImage));
  }
  private String? _GetImage;

  /// <summary>
  /// Specifies the short screen tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.Screentip))]
  public String? Screentip
  {
    get => _Screentip ??= GetStringProperty(GetBackstageElement()?.Screentip);
    set => UpdateStringField(ref _Screentip, value, nameof(Screentip));
  }
  private String? _Screentip;

  /// <summary>
  /// Specifies the callback that returns screentip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.GetScreentip))]
  public String? GetScreentip
  {
    get => _GetScreentip ??= GetStringProperty(GetBackstageElement()?.GetScreentip);
    set => UpdateStringField(ref _GetScreentip, value, nameof(GetScreentip));
  }
  private String? _GetScreentip;

  /// <summary>
  /// Specifies the extended super tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.Supertip))]
  public String? Supertip
  {
    get => _Supertip ??= GetStringProperty(GetBackstageElement()?.Supertip);
    set => UpdateStringField(ref _Supertip, value, nameof(Supertip));
  }
  private String? _Supertip;

  /// <summary>
  /// Specifies the callback that returns supertip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.GetSupertip))]
  public String? GetSupertip
  {
    get => _GetSupertip ??= GetStringProperty(GetBackstageElement()?.GetSupertip);
    set => UpdateStringField(ref _GetSupertip, value, nameof(GetSupertip));
  }
  private String? _GetSupertip;

  /// <summary>
  /// Specifies the target.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.Target))]
  public String? Target
  {
    get => _Target ??= GetStringProperty(GetBackstageElement()?.Target);
    set => UpdateStringField(ref _Target, value, nameof(Target));
  }
  private String? _Target;

  /// <summary>
  /// Specifies the callback that returns target.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Hyperlink.GetTarget))]
  public String? GetTarget
  {
    get => _GetTarget ??= GetStringProperty(GetBackstageElement()?.GetTarget);
    set => UpdateStringField(ref _GetTarget, value, nameof(GetTarget));
  }
  private String? _GetTarget;
}