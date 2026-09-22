namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the ToggleButtonRegular Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:toggleButton.</para>
/// </summary>
[OpenXmlType(typeof(DXO10CUI.ToggleButtonRegular))]
[DataContract]
[XmlRoot("ToggleButtonRegular", Namespace = "DocumentModel.CustomUI")]
[ChildOf(typeof(ButtonGroup))]
[ChildOf(typeof(ContextMenu))]
[ChildOf(typeof(Menu))]
[ChildOf(typeof(MenuRegular))]
[ChildOf(typeof(MenuRoot))]
[ChildOf(typeof(MenuWithTitle))]
public partial class ToggleButtonRegular : ModelElement<DXO10CUI.ToggleButtonRegular>
{
  /// <summary>
  /// Specifies the callback that returns pressed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButtonRegular.GetPressed))]
  public String? GetPressed
  {
    get => GetProperty(ref _GetPressed);
    set => SetProperty(ref _GetPressed, value);
  }
  private String? _GetPressed;

  /// <summary>
  /// Specifies the callback invoked when action occurs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButtonRegular.OnAction))]
  public String? OnAction
  {
    get => GetProperty(ref _OnAction);
    set => SetProperty(ref _OnAction, value);
  }
  private String? _OnAction;

  /// <summary>
  /// Specifies whether the control is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButtonRegular.Enabled))]
  public Boolean? Enabled
  {
    get => GetProperty(ref _Enabled);
    set => SetProperty(ref _Enabled, value);
  }
  private Boolean? _Enabled;

  /// <summary>
  /// Specifies the callback that returns enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButtonRegular.GetEnabled))]
  public String? GetEnabled
  {
    get => GetProperty(ref _GetEnabled);
    set => SetProperty(ref _GetEnabled, value);
  }
  private String? _GetEnabled;

  /// <summary>
  /// Specifies descriptive text associated with the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButtonRegular.Description))]
  public String? Description
  {
    get => GetProperty(ref _Description);
    set => SetProperty(ref _Description, value);
  }
  private String? _Description;

  /// <summary>
  /// Specifies the callback that returns description.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButtonRegular.GetDescription))]
  public String? GetDescription
  {
    get => GetProperty(ref _GetDescription);
    set => SetProperty(ref _GetDescription, value);
  }
  private String? _GetDescription;

  /// <summary>
  /// Specifies a custom image resource identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButtonRegular.Image))]
  public String? Image
  {
    get => GetProperty(ref _Image);
    set => SetProperty(ref _Image, value);
  }
  private String? _Image;

  /// <summary>
  /// Specifies the built-in Office image identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButtonRegular.ImageMso))]
  public String? ImageMso
  {
    get => GetProperty(ref _ImageMso);
    set => SetProperty(ref _ImageMso, value);
  }
  private String? _ImageMso;

  /// <summary>
  /// Specifies the callback that returns image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButtonRegular.GetImage))]
  public String? GetImage
  {
    get => GetProperty(ref _GetImage);
    set => SetProperty(ref _GetImage, value);
  }
  private String? _GetImage;

  /// <summary>
  /// Specifies the unique identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButtonRegular.Id))]
  public String? Id
  {
    get => GetProperty(ref _Id);
    set => SetProperty(ref _Id, value);
  }
  private String? _Id;

  /// <summary>
  /// Specifies the qualified identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButtonRegular.QualifiedId))]
  public String? QualifiedId
  {
    get => GetProperty(ref _QualifiedId);
    set => SetProperty(ref _QualifiedId, value);
  }
  private String? _QualifiedId;

  /// <summary>
  /// Specifies an application-defined tag for the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButtonRegular.Tag))]
  public String? Tag
  {
    get => GetProperty(ref _Tag);
    set => SetProperty(ref _Tag, value);
  }
  private String? _Tag;

  /// <summary>
  /// Specifies the identifier of a built-in Office control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButtonRegular.IdMso))]
  public String? IdMso
  {
    get => GetProperty(ref _IdMso);
    set => SetProperty(ref _IdMso, value);
  }
  private String? _IdMso;

  /// <summary>
  /// Specifies the short screen tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButtonRegular.Screentip))]
  public String? Screentip
  {
    get => GetProperty(ref _Screentip);
    set => SetProperty(ref _Screentip, value);
  }
  private String? _Screentip;

  /// <summary>
  /// Specifies the callback that returns screentip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButtonRegular.GetScreentip))]
  public String? GetScreentip
  {
    get => GetProperty(ref _GetScreentip);
    set => SetProperty(ref _GetScreentip, value);
  }
  private String? _GetScreentip;

  /// <summary>
  /// Specifies the extended super tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButtonRegular.Supertip))]
  public String? Supertip
  {
    get => GetProperty(ref _Supertip);
    set => SetProperty(ref _Supertip, value);
  }
  private String? _Supertip;

  /// <summary>
  /// Specifies the callback that returns supertip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButtonRegular.GetSupertip))]
  public String? GetSupertip
  {
    get => GetProperty(ref _GetSupertip);
    set => SetProperty(ref _GetSupertip, value);
  }
  private String? _GetSupertip;

  /// <summary>
  /// Specifies the display label of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButtonRegular.Label))]
  public String? Label
  {
    get => GetProperty(ref _Label);
    set => SetProperty(ref _Label, value);
  }
  private String? _Label;

  /// <summary>
  /// Specifies the callback that returns label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButtonRegular.GetLabel))]
  public String? GetLabel
  {
    get => GetProperty(ref _GetLabel);
    set => SetProperty(ref _GetLabel, value);
  }
  private String? _GetLabel;

  /// <summary>
  /// Specifies a built-in control after which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButtonRegular.InsertAfterMso))]
  public String? InsertAfterMso
  {
    get => GetProperty(ref _InsertAfterMso);
    set => SetProperty(ref _InsertAfterMso, value);
  }
  private String? _InsertAfterMso;

  /// <summary>
  /// Specifies a built-in control before which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButtonRegular.InsertBeforeMso))]
  public String? InsertBeforeMso
  {
    get => GetProperty(ref _InsertBeforeMso);
    set => SetProperty(ref _InsertBeforeMso, value);
  }
  private String? _InsertBeforeMso;

  /// <summary>
  /// Specifies a qualified control identifier after which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButtonRegular.InsertAfterQulifiedId))]
  public String? InsertAfterQualifiedId
  {
    get => GetProperty(ref _InsertAfterQualifiedId);
    set => SetProperty(ref _InsertAfterQualifiedId, value);
  }
  private String? _InsertAfterQualifiedId;

  /// <summary>
  /// Specifies a qualified control identifier before which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButtonRegular.InsertBeforeQulifiedId))]
  public String? InsertBeforeQualifiedId
  {
    get => GetProperty(ref _InsertBeforeQualifiedId);
    set => SetProperty(ref _InsertBeforeQualifiedId, value);
  }
  private String? _InsertBeforeQualifiedId;

  /// <summary>
  /// Specifies whether the control is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButtonRegular.Visible))]
  public Boolean? Visible
  {
    get => GetProperty(ref _Visible);
    set => SetProperty(ref _Visible, value);
  }
  private Boolean? _Visible;

  /// <summary>
  /// Specifies the callback that returns visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButtonRegular.GetVisible))]
  public String? GetVisible
  {
    get => GetProperty(ref _GetVisible);
    set => SetProperty(ref _GetVisible, value);
  }
  private String? _GetVisible;

  /// <summary>
  /// Specifies the keyboard tip shown for quick access.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButtonRegular.Keytip))]
  public String? Keytip
  {
    get => GetProperty(ref _Keytip);
    set => SetProperty(ref _Keytip, value);
  }
  private String? _Keytip;

  /// <summary>
  /// Specifies the callback that returns keytip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButtonRegular.GetKeytip))]
  public String? GetKeytip
  {
    get => GetProperty(ref _GetKeytip);
    set => SetProperty(ref _GetKeytip, value);
  }
  private String? _GetKeytip;

  /// <summary>
  /// Specifies whether the label is shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButtonRegular.ShowLabel))]
  public Boolean? ShowLabel
  {
    get => GetProperty(ref _ShowLabel);
    set => SetProperty(ref _ShowLabel, value);
  }
  private Boolean? _ShowLabel;

  /// <summary>
  /// Specifies the callback that returns show label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButtonRegular.GetShowLabel))]
  public String? GetShowLabel
  {
    get => GetProperty(ref _GetShowLabel);
    set => SetProperty(ref _GetShowLabel, value);
  }
  private String? _GetShowLabel;

  /// <summary>
  /// Specifies whether the image is shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButtonRegular.ShowImage))]
  public Boolean? ShowImage
  {
    get => GetProperty(ref _ShowImage);
    set => SetProperty(ref _ShowImage, value);
  }
  private Boolean? _ShowImage;

  /// <summary>
  /// Specifies the callback that returns show image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButtonRegular.GetShowImage))]
  public String? GetShowImage
  {
    get => GetProperty(ref _GetShowImage);
    set => SetProperty(ref _GetShowImage, value);
  }
  private String? _GetShowImage;
}
