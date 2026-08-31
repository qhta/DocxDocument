namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the MenuWithTitle Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:menu.</para>
/// </summary>
/// <remark>
/// <para>The following table lists the possible child types:</para>
/// <list type="bullet">
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.ButtonRegular"/> <c>&lt;mso14:button&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.CheckBox"/> <c>&lt;mso14:checkBox&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.ControlCloneRegular"/> <c>&lt;mso14:control&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.DynamicMenuRegular"/> <c>&lt;mso14:dynamicMenu&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.GalleryRegular"/> <c>&lt;mso14:gallery&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.MenuSeparator"/> <c>&lt;mso14:menuSeparator&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.MenuWithTitle"/> <c>&lt;mso14:menu&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.SplitButtonWithTitle"/> <c>&lt;mso14:splitButton&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.ToggleButtonRegular"/> <c>&lt;mso14:toggleButton&gt;</c></description></item>
/// </list>
/// </remark>
[OpenXmlType(typeof(DXO10CUI.MenuWithTitle))]
[DataContract]
[XmlRoot("MenuWithTitle", Namespace = "DocumentModel.CustomUI")]
public partial class MenuWithTitle : ModelElement<DXO10CUI.MenuWithTitle>
{
  /// <summary>
  /// Specifies the unique identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.MenuWithTitle.Id))]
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
  [OpenXmlProperty(nameof(DXO10CUI.MenuWithTitle.QualifiedId))]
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
  [OpenXmlProperty(nameof(DXO10CUI.MenuWithTitle.Tag))]
  public String? Tag
  {
    get => _Tag ??= (String?)GetProperty<String?>(GetBackstageElement()?.Tag);
    set => UpdateField(ref _Tag, value, nameof(Tag));
  }
  private String? _Tag;

  /// <summary>
  /// Specifies the identifier of a built-in Office control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.MenuWithTitle.IdMso))]
  public String? IdMso
  {
    get => _IdMso ??= (String?)GetProperty<String?>(GetBackstageElement()?.IdMso);
    set => UpdateField(ref _IdMso, value, nameof(IdMso));
  }
  private String? _IdMso;

  /// <summary>
  /// Specifies the item size mode used by the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.MenuWithTitle.ItemSize))]
  public ItemSize? ItemSize
  {
    get => _ItemSize ??= (ItemSize?)GetProperty<ItemSize?>(GetBackstageElement()?.ItemSize);
    set => UpdateField(ref _ItemSize, value, nameof(ItemSize));
  }
  private ItemSize? _ItemSize;

  /// <summary>
  /// Specifies the title.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.MenuWithTitle.Title))]
  public String? Title
  {
    get => _Title ??= (String?)GetProperty<String?>(GetBackstageElement()?.Title);
    set => UpdateField(ref _Title, value, nameof(Title));
  }
  private String? _Title;

  /// <summary>
  /// Specifies the callback that returns title.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.MenuWithTitle.GetTitle))]
  public String? GetTitle
  {
    get => _GetTitle ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetTitle);
    set => UpdateField(ref _GetTitle, value, nameof(GetTitle));
  }
  private String? _GetTitle;

  /// <summary>
  /// Specifies a custom image resource identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.MenuWithTitle.Image))]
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
  [OpenXmlProperty(nameof(DXO10CUI.MenuWithTitle.ImageMso))]
  public String? ImageMso
  {
    get => _ImageMso ??= (String?)GetProperty<String?>(GetBackstageElement()?.ImageMso);
    set => UpdateField(ref _ImageMso, value, nameof(ImageMso));
  }
  private String? _ImageMso;

  /// <summary>
  /// Specifies the callback that returns image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.MenuWithTitle.GetImage))]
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
  [OpenXmlProperty(nameof(DXO10CUI.MenuWithTitle.Screentip))]
  public String? Screentip
  {
    get => _Screentip ??= (String?)GetProperty<String?>(GetBackstageElement()?.Screentip);
    set => UpdateField(ref _Screentip, value, nameof(Screentip));
  }
  private String? _Screentip;

  /// <summary>
  /// Specifies the callback that returns screentip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.MenuWithTitle.GetScreentip))]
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
  [OpenXmlProperty(nameof(DXO10CUI.MenuWithTitle.Supertip))]
  public String? Supertip
  {
    get => _Supertip ??= (String?)GetProperty<String?>(GetBackstageElement()?.Supertip);
    set => UpdateField(ref _Supertip, value, nameof(Supertip));
  }
  private String? _Supertip;

  /// <summary>
  /// Specifies the callback that returns supertip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.MenuWithTitle.GetSupertip))]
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
  [OpenXmlProperty(nameof(DXO10CUI.MenuWithTitle.Enabled))]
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
  [OpenXmlProperty(nameof(DXO10CUI.MenuWithTitle.GetEnabled))]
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
  [OpenXmlProperty(nameof(DXO10CUI.MenuWithTitle.Label))]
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
  [OpenXmlProperty(nameof(DXO10CUI.MenuWithTitle.GetLabel))]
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
  [OpenXmlProperty(nameof(DXO10CUI.MenuWithTitle.InsertAfterMso))]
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
  [OpenXmlProperty(nameof(DXO10CUI.MenuWithTitle.InsertBeforeMso))]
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
  [OpenXmlProperty(nameof(DXO10CUI.MenuWithTitle.InsertAfterQulifiedId))]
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
  [OpenXmlProperty(nameof(DXO10CUI.MenuWithTitle.InsertBeforeQulifiedId))]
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
  [OpenXmlProperty(nameof(DXO10CUI.MenuWithTitle.Visible))]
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
  [OpenXmlProperty(nameof(DXO10CUI.MenuWithTitle.GetVisible))]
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
  [OpenXmlProperty(nameof(DXO10CUI.MenuWithTitle.Keytip))]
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
  [OpenXmlProperty(nameof(DXO10CUI.MenuWithTitle.GetKeytip))]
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
  [OpenXmlProperty(nameof(DXO10CUI.MenuWithTitle.ShowLabel))]
  public Boolean? ShowLabel
  {
    get => _ShowLabel ??= (Boolean?)GetProperty<Boolean?>(GetBackstageElement()?.ShowLabel);
    set => UpdateField(ref _ShowLabel, value, nameof(ShowLabel));
  }
  private Boolean? _ShowLabel;

  /// <summary>
  /// Specifies the callback that returns show label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.MenuWithTitle.GetShowLabel))]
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
  [OpenXmlProperty(nameof(DXO10CUI.MenuWithTitle.ShowImage))]
  public Boolean? ShowImage
  {
    get => _ShowImage ??= (Boolean?)GetProperty<Boolean?>(GetBackstageElement()?.ShowImage);
    set => UpdateField(ref _ShowImage, value, nameof(ShowImage));
  }
  private Boolean? _ShowImage;

  /// <summary>
  /// Specifies the callback that returns show image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.MenuWithTitle.GetShowImage))]
  public String? GetShowImage
  {
    get => _GetShowImage ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetShowImage);
    set => UpdateField(ref _GetShowImage, value, nameof(GetShowImage));
  }
  private String? _GetShowImage;
}