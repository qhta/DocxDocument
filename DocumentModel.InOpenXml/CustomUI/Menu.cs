namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the Menu Class.</para>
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
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.MenuRegular"/> <c>&lt;mso14:menu&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.MenuSeparator"/> <c>&lt;mso14:menuSeparator&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.SplitButtonRegular"/> <c>&lt;mso14:splitButton&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.ToggleButtonRegular"/> <c>&lt;mso14:toggleButton&gt;</c></description></item>
/// </list>
/// </remark>
[OpenXmlType(typeof(DXO10CUI.Menu))]
[DataContract]
[XmlRoot("Menu", Namespace = "DocumentModel.CustomUI")]
public partial class Menu : ModelElement<DXO10CUI.Menu>
{
  /// <summary>
  /// Specifies the size mode of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Menu.Size))]
  public Size? Size
  {
    get => GetValueProperty<Size>(ref _Size, GetBackstageElement()?.Size);
    set => UpdateField(ref _Size, value);
  }
  private Size? _Size;

  /// <summary>
  /// Specifies the callback that returns size.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Menu.GetSize))]
  public String? GetSize
  {
    get => GetStringProperty(ref _GetSize, GetBackstageElement()?.GetSize);
    set => UpdateStringField(ref _GetSize, value);
  }
  private String? _GetSize;

  /// <summary>
  /// Specifies the item size mode used by the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Menu.ItemSize))]
  public ItemSize? ItemSize
  {
    get => GetValueProperty<ItemSize>(ref _ItemSize, GetBackstageElement()?.ItemSize);
    set => UpdateField(ref _ItemSize, value);
  }
  private ItemSize? _ItemSize;

  /// <summary>
  /// Specifies descriptive text associated with the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Menu.Description))]
  public String? Description
  {
    get => GetStringProperty(ref _Description, GetBackstageElement()?.Description);
    set => UpdateStringField(ref _Description, value);
  }
  private String? _Description;

  /// <summary>
  /// Specifies the callback that returns description.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Menu.GetDescription))]
  public String? GetDescription
  {
    get => GetStringProperty(ref _GetDescription, GetBackstageElement()?.GetDescription);
    set => UpdateStringField(ref _GetDescription, value);
  }
  private String? _GetDescription;

  /// <summary>
  /// Specifies the unique identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Menu.Id))]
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
  [OpenXmlProperty(nameof(DXO10CUI.Menu.QualifiedId))]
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
  [OpenXmlProperty(nameof(DXO10CUI.Menu.Tag))]
  public String? Tag
  {
    get => GetStringProperty(ref _Tag, GetBackstageElement()?.Tag);
    set => UpdateStringField(ref _Tag, value);
  }
  private String? _Tag;

  /// <summary>
  /// Specifies the identifier of a built-in Office control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Menu.IdMso))]
  public String? IdMso
  {
    get => GetStringProperty(ref _IdMso, GetBackstageElement()?.IdMso);
    set => UpdateStringField(ref _IdMso, value);
  }
  private String? _IdMso;

  /// <summary>
  /// Specifies a custom image resource identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Menu.Image))]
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
  [OpenXmlProperty(nameof(DXO10CUI.Menu.ImageMso))]
  public String? ImageMso
  {
    get => GetStringProperty(ref _ImageMso, GetBackstageElement()?.ImageMso);
    set => UpdateStringField(ref _ImageMso, value);
  }
  private String? _ImageMso;

  /// <summary>
  /// Specifies the callback that returns image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Menu.GetImage))]
  public String? GetImage
  {
    get => GetStringProperty(ref _GetImage, GetBackstageElement()?.GetImage);
    set => UpdateStringField(ref _GetImage, value);
  }
  private String? _GetImage;

  /// <summary>
  /// Specifies the short screen tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Menu.Screentip))]
  public String? Screentip
  {
    get => GetStringProperty(ref _Screentip, GetBackstageElement()?.Screentip);
    set => UpdateStringField(ref _Screentip, value);
  }
  private String? _Screentip;

  /// <summary>
  /// Specifies the callback that returns screentip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Menu.GetScreentip))]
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
  [OpenXmlProperty(nameof(DXO10CUI.Menu.Supertip))]
  public String? Supertip
  {
    get => GetStringProperty(ref _Supertip, GetBackstageElement()?.Supertip);
    set => UpdateStringField(ref _Supertip, value);
  }
  private String? _Supertip;

  /// <summary>
  /// Specifies the callback that returns supertip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Menu.GetSupertip))]
  public String? GetSupertip
  {
    get => GetStringProperty(ref _GetSupertip, GetBackstageElement()?.GetSupertip);
    set => UpdateStringField(ref _GetSupertip, value);
  }
  private String? _GetSupertip;

  /// <summary>
  /// Specifies whether the control is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Menu.Enabled))]
  public Boolean? Enabled
  {
    get => GetValueProperty<bool>(ref _Enabled, GetBackstageElement()?.Enabled);
    set => UpdateField(ref _Enabled, value);
  }
  private Boolean? _Enabled;

  /// <summary>
  /// Specifies the callback that returns enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Menu.GetEnabled))]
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
  [OpenXmlProperty(nameof(DXO10CUI.Menu.Label))]
  public String? Label
  {
    get => GetStringProperty(ref _Label, GetBackstageElement()?.Label);
    set => UpdateStringField(ref _Label, value);
  }
  private String? _Label;

  /// <summary>
  /// Specifies the callback that returns label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Menu.GetLabel))]
  public String? GetLabel
  {
    get => GetStringProperty(ref _GetLabel, GetBackstageElement()?.GetLabel);
    set => UpdateStringField(ref _GetLabel, value);
  }
  private String? _GetLabel;

  /// <summary>
  /// Specifies a built-in control after which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Menu.InsertAfterMso))]
  public String? InsertAfterMso
  {
    get => GetStringProperty(ref _InsertAfterMso, GetBackstageElement()?.InsertAfterMso);
    set => UpdateStringField(ref _InsertAfterMso, value);
  }
  private String? _InsertAfterMso;

  /// <summary>
  /// Specifies a built-in control before which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Menu.InsertBeforeMso))]
  public String? InsertBeforeMso
  {
    get => GetStringProperty(ref _InsertBeforeMso, GetBackstageElement()?.InsertBeforeMso);
    set => UpdateStringField(ref _InsertBeforeMso, value);
  }
  private String? _InsertBeforeMso;

  /// <summary>
  /// Specifies a qualified control identifier after which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Menu.InsertAfterQulifiedId))]
  public String? InsertAfterQualifiedId
  {
    get => GetStringProperty(ref _InsertAfterQualifiedId, GetBackstageElement()?.InsertAfterQulifiedId);
    set => UpdateStringField(ref _InsertAfterQualifiedId, value);
  }
  private String? _InsertAfterQualifiedId;

  /// <summary>
  /// Specifies a qualified control identifier before which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Menu.InsertBeforeQulifiedId))]
  public String? InsertBeforeQualifiedId
  {
    get => GetStringProperty(ref _InsertBeforeQualifiedId, GetBackstageElement()?.InsertBeforeQulifiedId);
    set => UpdateStringField(ref _InsertBeforeQualifiedId, value);
  }
  private String? _InsertBeforeQualifiedId;

  /// <summary>
  /// Specifies whether the control is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Menu.Visible))]
  public Boolean? Visible
  {
    get => GetValueProperty<bool>(ref _Visible, GetBackstageElement()?.Visible);
    set => UpdateField(ref _Visible, value);
  }
  private Boolean? _Visible;

  /// <summary>
  /// Specifies the callback that returns visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Menu.GetVisible))]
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
  [OpenXmlProperty(nameof(DXO10CUI.Menu.Keytip))]
  public String? Keytip
  {
    get => GetStringProperty(ref _Keytip, GetBackstageElement()?.Keytip);
    set => UpdateStringField(ref _Keytip, value);
  }
  private String? _Keytip;

  /// <summary>
  /// Specifies the callback that returns keytip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Menu.GetKeytip))]
  public String? GetKeytip
  {
    get => GetStringProperty(ref _GetKeytip, GetBackstageElement()?.GetKeytip);
    set => UpdateStringField(ref _GetKeytip, value);
  }
  private String? _GetKeytip;

  /// <summary>
  /// Specifies whether the label is shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Menu.ShowLabel))]
  public Boolean? ShowLabel
  {
    get => GetValueProperty<bool>(ref _ShowLabel, GetBackstageElement()?.ShowLabel);
    set => UpdateField(ref _ShowLabel, value);
  }
  private Boolean? _ShowLabel;

  /// <summary>
  /// Specifies the callback that returns show label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Menu.GetShowLabel))]
  public String? GetShowLabel
  {
    get => GetStringProperty(ref _GetShowLabel, GetBackstageElement()?.GetShowLabel);
    set => UpdateStringField(ref _GetShowLabel, value);
  }
  private String? _GetShowLabel;

  /// <summary>
  /// Specifies whether the image is shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Menu.ShowImage))]
  public Boolean? ShowImage
  {
    get => GetValueProperty<bool>(ref _ShowImage, GetBackstageElement()?.ShowImage);
    set => UpdateField(ref _ShowImage, value);
  }
  private Boolean? _ShowImage;

  /// <summary>
  /// Specifies the callback that returns show image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Menu.GetShowImage))]
  public String? GetShowImage
  {
    get => GetStringProperty(ref _GetShowImage, GetBackstageElement()?.GetShowImage);
    set => UpdateStringField(ref _GetShowImage, value);
  }
  private String? _GetShowImage;
}