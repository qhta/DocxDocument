namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the ImageControl Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:imageControl.</para>
/// </summary>
[OpenXmlType(typeof(DXO10CUI.ImageControl))]
[DataContract]
[XmlRoot("ImageControl", Namespace = "DocumentModel.CustomUI")]
public partial class ImageControl: ModelElement<DXO10CUI.ImageControl>
{
  /// <summary>
  /// Specifies the unique identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ImageControl.Id))]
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
  [OpenXmlProperty(nameof(DXO10CUI.ImageControl.QualifiedId))]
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
  [OpenXmlProperty(nameof(DXO10CUI.ImageControl.Tag))]
  public String? Tag
  {
    get => _Tag ??= GetObjectProperty<string>(GetBackstageElement()?.Tag);
    set => UpdateField(ref _Tag, value, nameof(Tag));
  }
  private String? _Tag;

  /// <summary>
  /// Specifies whether the control is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ImageControl.Enabled))]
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
  [OpenXmlProperty(nameof(DXO10CUI.ImageControl.GetEnabled))]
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
  [OpenXmlProperty(nameof(DXO10CUI.ImageControl.Visible))]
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
  [OpenXmlProperty(nameof(DXO10CUI.ImageControl.GetVisible))]
  public String? GetVisible
  {
    get => _GetVisible ??= GetObjectProperty<string>(GetBackstageElement()?.GetVisible);
    set => UpdateField(ref _GetVisible, value, nameof(GetVisible));
  }
  private String? _GetVisible;

  /// <summary>
  /// Specifies a custom image resource identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ImageControl.Image))]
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
  [OpenXmlProperty(nameof(DXO10CUI.ImageControl.ImageMso))]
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
  [OpenXmlProperty(nameof(DXO10CUI.ImageControl.GetImage))]
  public String? GetImage
  {
    get => _GetImage ??= GetObjectProperty<string>(GetBackstageElement()?.GetImage);
    set => UpdateField(ref _GetImage, value, nameof(GetImage));
  }
  private String? _GetImage;

  /// <summary>
  /// Specifies the alt text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ImageControl.AltText))]
  public String? AltText
  {
    get => _AltText ??= GetObjectProperty<string>(GetBackstageElement()?.AltText);
    set => UpdateField(ref _AltText, value, nameof(AltText));
  }
  private String? _AltText;

  /// <summary>
  /// Specifies the callback that returns alt text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ImageControl.GetAltText))]
  public String? GetAltText
  {
    get => _GetAltText ??= GetObjectProperty<string>(GetBackstageElement()?.GetAltText);
    set => UpdateField(ref _GetAltText, value, nameof(GetAltText));
  }
  private String? _GetAltText;
}