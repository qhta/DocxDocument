namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the ControlCloneQat Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:control.</para>
/// </summary>
[OpenXmlType(typeof(DXO10CUI.ControlCloneQat))]
[DataContract]
[XmlRoot("ControlCloneQat", Namespace = "DocumentModel.CustomUI")]
public partial class ControlCloneQat: ModelElement<DXO10CUI.ControlCloneQat>
{
  /// <summary>
  /// Specifies the unique identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ControlCloneQat.Id))]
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
  [OpenXmlProperty(nameof(DXO10CUI.ControlCloneQat.IdQ))]
  public String? IdQ
  {
    get => _IdQ ??= (String?)GetProperty<String?>(GetBackstageElement()?.IdQ);
    set => UpdateField(ref _IdQ, value, nameof(IdQ));
  }

  private String? _IdQ;

  /// <summary>
  /// Specifies the identifier of a built-in Office control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ControlCloneQat.IdMso))]
  public String? IdMso
  {
    get => _IdMso ??= (String?)GetProperty<String?>(GetBackstageElement()?.IdMso);
    set => UpdateField(ref _IdMso, value, nameof(IdMso));
  }

  private String? _IdMso;

  /// <summary>
  /// Specifies descriptive text associated with the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ControlCloneQat.Description))]
  public String? Description
  {
    get => _Description ??= (String?)GetProperty<String?>(GetBackstageElement()?.Description);
    set => UpdateField(ref _Description, value, nameof(Description));
  }

  private String? _Description;

  /// <summary>
  /// Specifies the callback that returns the description text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ControlCloneQat.GetDescription))]
  public String? GetDescription
  {
    get => _GetDescription ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetDescription);
    set => UpdateField(ref _GetDescription, value, nameof(GetDescription));
  }

  private String? _GetDescription;

  /// <summary>
  /// Specifies the size mode of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ControlCloneQat.Size))]
  public Size? Size
  {
    get => _Size ??= (Size?)GetProperty<Size?>(GetBackstageElement()?.Size);
    set => UpdateField(ref _Size, value, nameof(Size));
  }

  private Size? _Size;

  /// <summary>
  /// Specifies the callback that returns the control size.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ControlCloneQat.GetSize))]
  public String? GetSize
  {
    get => _GetSize ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetSize);
    set => UpdateField(ref _GetSize, value, nameof(GetSize));
  }

  private String? _GetSize;

  /// <summary>
  /// Specifies a custom image resource identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ControlCloneQat.Image))]
  public String? Image
  {
    get => _Image ??= (String?)GetProperty<String?>(GetBackstageElement()?.Image);
    set => UpdateField(ref _Image, value, nameof(Image));
  }

  private String? _Image;

  /// <summary>
  /// Specifies the built-in Office image identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ControlCloneQat.ImageMso))]
  public String? ImageMso
  {
    get => _ImageMso ??= (String?)GetProperty<String?>(GetBackstageElement()?.ImageMso);
    set => UpdateField(ref _ImageMso, value, nameof(ImageMso));
  }

  private String? _ImageMso;

  /// <summary>
  /// Specifies the callback that returns the control image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ControlCloneQat.GetImage))]
  public String? GetImage
  {
    get => _GetImage ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetImage);
    set => UpdateField(ref _GetImage, value, nameof(GetImage));
  }

  private String? _GetImage;

  /// <summary>
  /// Specifies the short screen tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ControlCloneQat.Screentip))]
  public String? Screentip
  {
    get => _Screentip ??= (String?)GetProperty<String?>(GetBackstageElement()?.Screentip);
    set => UpdateField(ref _Screentip, value, nameof(Screentip));
  }

  private String? _Screentip;

  /// <summary>
  /// Specifies the callback that returns screen tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ControlCloneQat.GetScreentip))]
  public String? GetScreentip
  {
    get => _GetScreentip ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetScreentip);
    set => UpdateField(ref _GetScreentip, value, nameof(GetScreentip));
  }

  private String? _GetScreentip;

  /// <summary>
  /// Specifies the extended super tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ControlCloneQat.Supertip))]
  public String? Supertip
  {
    get => _Supertip ??= (String?)GetProperty<String?>(GetBackstageElement()?.Supertip);
    set => UpdateField(ref _Supertip, value, nameof(Supertip));
  }

  private String? _Supertip;

  /// <summary>
  /// Specifies the callback that returns super tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ControlCloneQat.GetSupertip))]
  public String? GetSupertip
  {
    get => _GetSupertip ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetSupertip);
    set => UpdateField(ref _GetSupertip, value, nameof(GetSupertip));
  }

  private String? _GetSupertip;

  /// <summary>
  /// Specifies whether the control is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ControlCloneQat.Enabled))]
  public Boolean? Enabled
  {
    get => _Enabled ??= (Boolean?)GetProperty<Boolean?>(GetBackstageElement()?.Enabled);
    set => UpdateField(ref _Enabled, value, nameof(Enabled));
  }

  private Boolean? _Enabled;

  /// <summary>
  /// Specifies the callback that returns whether the control is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ControlCloneQat.GetEnabled))]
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
  [OpenXmlProperty(nameof(DXO10CUI.ControlCloneQat.Label))]
  public String? Label
  {
    get => _Label ??= (String?)GetProperty<String?>(GetBackstageElement()?.Label);
    set => UpdateField(ref _Label, value, nameof(Label));
  }

  private String? _Label;

  /// <summary>
  /// Specifies the callback that returns the control label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ControlCloneQat.GetLabel))]
  public String? GetLabel
  {
    get => _GetLabel ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetLabel);
    set => UpdateField(ref _GetLabel, value, nameof(GetLabel));
  }

  private String? _GetLabel;

  /// <summary>
  /// Specifies a built-in control after which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ControlCloneQat.InsertAfterMso))]
  public String? InsertAfterMso
  {
    get => _InsertAfterMso ??= (String?)GetProperty<String?>(GetBackstageElement()?.InsertAfterMso);
    set => UpdateField(ref _InsertAfterMso, value, nameof(InsertAfterMso));
  }

  private String? _InsertAfterMso;

  /// <summary>
  /// Specifies a built-in control before which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ControlCloneQat.InsertBeforeMso))]
  public String? InsertBeforeMso
  {
    get => _InsertBeforeMso ??= (String?)GetProperty<String?>(GetBackstageElement()?.InsertBeforeMso);
    set => UpdateField(ref _InsertBeforeMso, value, nameof(InsertBeforeMso));
  }

  private String? _InsertBeforeMso;

  /// <summary>
  /// Specifies a qualified control identifier after which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ControlCloneQat.InsertAfterQulifiedId))]
  public String? InsertAfterQualifiedId
  {
    get => _InsertAfterQualifiedId ??= (String?)GetProperty<String?>(GetBackstageElement()?.InsertAfterQulifiedId);
    set => UpdateField(ref _InsertAfterQualifiedId, value, nameof(InsertAfterQualifiedId));
  }

  private String? _InsertAfterQualifiedId;

  /// <summary>
  /// Specifies a qualified control identifier before which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ControlCloneQat.InsertBeforeQulifiedId))]
  public String? InsertBeforeQualifiedId
  {
    get => _InsertBeforeQualifiedId ??= (String?)GetProperty<String?>(GetBackstageElement()?.InsertBeforeQulifiedId);
    set => UpdateField(ref _InsertBeforeQualifiedId, value, nameof(InsertBeforeQualifiedId));
  }

  private String? _InsertBeforeQualifiedId;

  /// <summary>
  /// Specifies whether the control is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ControlCloneQat.Visible))]
  public Boolean? Visible
  {
    get => _Visible ??= (Boolean?)GetProperty<Boolean?>(GetBackstageElement()?.Visible);
    set => UpdateField(ref _Visible, value, nameof(Visible));
  }

  private Boolean? _Visible;

  /// <summary>
  /// Specifies the callback that returns whether the control is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ControlCloneQat.GetVisible))]
  public String? GetVisible
  {
    get => _GetVisible ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetVisible);
    set => UpdateField(ref _GetVisible, value, nameof(GetVisible));
  }

  private String? _GetVisible;

  /// <summary>
  /// Specifies the keyboard tip shown for quick access.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ControlCloneQat.Keytip))]
  public String? Keytip
  {
    get => _Keytip ??= (String?)GetProperty<String?>(GetBackstageElement()?.Keytip);
    set => UpdateField(ref _Keytip, value, nameof(Keytip));
  }

  private String? _Keytip;

  /// <summary>
  /// Specifies the callback that returns the keyboard tip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ControlCloneQat.GetKeytip))]
  public String? GetKeytip
  {
    get => _GetKeytip ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetKeytip);
    set => UpdateField(ref _GetKeytip, value, nameof(GetKeytip));
  }

  private String? _GetKeytip;

  /// <summary>
  /// Specifies whether the label is shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ControlCloneQat.ShowLabel))]
  public Boolean? ShowLabel
  {
    get => _ShowLabel ??= (Boolean?)GetProperty<Boolean?>(GetBackstageElement()?.ShowLabel);
    set => UpdateField(ref _ShowLabel, value, nameof(ShowLabel));
  }

  private Boolean? _ShowLabel;

  /// <summary>
  /// Specifies the callback that returns whether the label is shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ControlCloneQat.GetShowLabel))]
  public String? GetShowLabel
  {
    get => _GetShowLabel ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetShowLabel);
    set => UpdateField(ref _GetShowLabel, value, nameof(GetShowLabel));
  }

  private String? _GetShowLabel;

  /// <summary>
  /// Specifies whether the image is shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ControlCloneQat.ShowImage))]
  public Boolean? ShowImage
  {
    get => _ShowImage ??= (Boolean?)GetProperty<Boolean?>(GetBackstageElement()?.ShowImage);
    set => UpdateField(ref _ShowImage, value, nameof(ShowImage));
  }

  private Boolean? _ShowImage;

  /// <summary>
  /// Specifies the callback that returns whether the image is shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ControlCloneQat.GetShowImage))]
  public String? GetShowImage
  {
    get => _GetShowImage ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetShowImage);
    set => UpdateField(ref _GetShowImage, value, nameof(GetShowImage));
  }

  private String? _GetShowImage;
}