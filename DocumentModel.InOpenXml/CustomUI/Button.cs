namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the Button Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:button.</para>
/// </summary>
[OpenXmlType(typeof(DXO10CUI.Button))]
[DataContract]
[XmlRoot("Button", Namespace = "DocumentModel.CustomUI")]
public partial class Button: ModelElement<DXO10CUI.Button>
{
  /// <summary>
  /// Specifies the size mode of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Button.Size))]
  public Size? Size
  {
    get => GetProperty<Size>(ref _Size, GetBackstageElement()?.Size);
    set => SetProperty(ref _Size, value);
  }
  private Size? _Size;

  /// <summary>
  /// Specifies the callback that returns the control size.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Button.GetSize))]
  public String? GetSize
  {
    get => GetProperty(ref _GetSize, GetBackstageElement()?.GetSize);
    set => SetProperty(ref _GetSize, value);
  }
  private String? _GetSize;

  /// <summary>
  /// Specifies the callback invoked when the control action occurs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Button.OnAction))]
  public String? OnAction
  {
    get => GetProperty(ref _OnAction, GetBackstageElement()?.OnAction);
    set => SetProperty(ref _OnAction, value);
  }
  private String? _OnAction;

  /// <summary>
  /// Specifies whether the control is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Button.Enabled))]
  public Boolean? Enabled
  {
    get => GetProperty<bool>(ref _Enabled, GetBackstageElement()?.Enabled);
    set => SetProperty(ref _Enabled, value);
  }
  private Boolean? _Enabled;

  /// <summary>
  /// Specifies the callback that returns whether the control is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Button.GetEnabled))]
  public String? GetEnabled
  {
    get => GetProperty(ref _GetEnabled, GetBackstageElement()?.GetEnabled);
    set => SetProperty(ref _GetEnabled, value);
  }
  private String? _GetEnabled;

  /// <summary>
  /// Specifies descriptive text associated with the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Button.Description))]
  public String? Description
  {
    get => GetProperty(ref _Description, GetBackstageElement()?.Description);
    set => SetProperty(ref _Description, value);
  }
  private String? _Description;

  /// <summary>
  /// Specifies the callback that returns the description text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Button.GetDescription))]
  public String? GetDescription
  {
    get => GetProperty(ref _GetDescription, GetBackstageElement()?.GetDescription);
    set => SetProperty(ref _GetDescription, value);
  }
  private String? _GetDescription;

  /// <summary>
  /// Specifies a custom image resource identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Button.Image))]
  public String? Image
  {
    get => GetProperty(ref _Image, GetBackstageElement()?.Image);
    set => SetProperty(ref _Image, value);
  }
  private String? _Image;

  /// <summary>
  /// Specifies the built-in Office image identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Button.ImageMso))]
  public String? ImageMso
  {
    get => GetProperty(ref _ImageMso, GetBackstageElement()?.ImageMso);
    set => SetProperty(ref _ImageMso, value);
  }
  private String? _ImageMso;

  /// <summary>
  /// Specifies the callback that returns the control image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Button.GetImage))]
  public String? GetImage
  {
    get => GetProperty(ref _GetImage, GetBackstageElement()?.GetImage);
    set => SetProperty(ref _GetImage, value);
  }
  private String? _GetImage;

  /// <summary>
  /// Specifies the unique identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Button.Id))]
  public String? Id
  {
    get => GetProperty(ref _Id, GetBackstageElement()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private String? _Id;

  /// <summary>
  /// Specifies the qualified identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Button.QualifiedId))]
  public String? QualifiedId
  {
    get => GetProperty(ref _QualifiedId, GetBackstageElement()?.QualifiedId);
    set => SetProperty(ref _QualifiedId, value);
  }
  private String? _QualifiedId;

  /// <summary>
  /// Specifies an application-defined tag for the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Button.Tag))]
  public String? Tag
  {
    get => GetProperty(ref _Tag, GetBackstageElement()?.Tag);
    set => SetProperty(ref _Tag, value);
  }
  private String? _Tag;

  /// <summary>
  /// Specifies the identifier of a built-in Office control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Button.IdMso))]
  public String? IdMso
  {
    get => GetProperty(ref _IdMso, GetBackstageElement()?.IdMso);
    set => SetProperty(ref _IdMso, value);
  }
  private String? _IdMso;

  /// <summary>
  /// Specifies the short screen tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Button.Screentip))]
  public String? Screentip
  {
    get => GetProperty(ref _Screentip, GetBackstageElement()?.Screentip);
    set => SetProperty(ref _Screentip, value);
  }
  private String? _Screentip;

  /// <summary>
  /// Specifies the callback that returns screen tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Button.GetScreentip))]
  public String? GetScreentip
  {
    get => GetProperty(ref _GetScreentip, GetBackstageElement()?.GetScreentip);
    set => SetProperty(ref _GetScreentip, value);
  }
  private String? _GetScreentip;

  /// <summary>
  /// Specifies the extended super tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Button.Supertip))]
  public String? Supertip
  {
    get => GetProperty(ref _Supertip, GetBackstageElement()?.Supertip);
    set => SetProperty(ref _Supertip, value);
  }
  private String? _Supertip;

  /// <summary>
  /// Specifies the callback that returns super tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Button.GetSupertip))]
  public String? GetSupertip
  {
    get => GetProperty(ref _GetSupertip, GetBackstageElement()?.GetSupertip);
    set => SetProperty(ref _GetSupertip, value);
  }
  private String? _GetSupertip;

  /// <summary>
  /// Specifies the display label of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Button.Label))]
  public String? Label
  {
    get => GetProperty(ref _Label, GetBackstageElement()?.Label);
    set => SetProperty(ref _Label, value);
  }
  private String? _Label;

  /// <summary>
  /// Specifies the callback that returns the control label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Button.GetLabel))]
  public String? GetLabel
  {
    get => GetProperty(ref _GetLabel, GetBackstageElement()?.GetLabel);
    set => SetProperty(ref _GetLabel, value);
  }
  private String? _GetLabel;

  /// <summary>
  /// Specifies a built-in control after which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Button.InsertAfterMso))]
  public String? InsertAfterMso
  {
    get => GetProperty(ref _InsertAfterMso, GetBackstageElement()?.InsertAfterMso);
    set => SetProperty(ref _InsertAfterMso, value);
  }
  private String? _InsertAfterMso;

  /// <summary>
  /// Specifies a built-in control before which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Button.InsertBeforeMso))]
  public String? InsertBeforeMso
  {
    get => GetProperty(ref _InsertBeforeMso, GetBackstageElement()?.InsertBeforeMso);
    set => SetProperty(ref _InsertBeforeMso, value);
  }
  private String? _InsertBeforeMso;

  /// <summary>
  /// Specifies a qualified control identifier after which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Button.InsertAfterQulifiedId))]
  public String? InsertAfterQualifiedId
  {
    get => GetProperty(ref _InsertAfterQualifiedId, GetBackstageElement()?.InsertAfterQulifiedId);
    set => SetProperty(ref _InsertAfterQualifiedId, value);
  }
  private String? _InsertAfterQualifiedId;

  /// <summary>
  /// Specifies a qualified control identifier before which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Button.InsertBeforeQulifiedId))]
  public String? InsertBeforeQualifiedId
  {
    get => GetProperty(ref _InsertBeforeQualifiedId, GetBackstageElement()?.InsertBeforeQulifiedId);
    set => SetProperty(ref _InsertBeforeQualifiedId, value);
  }
  private String? _InsertBeforeQualifiedId;

  /// <summary>
  /// Specifies whether the control is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Button.Visible))]
  public Boolean? Visible
  {
    get => GetProperty<bool>(ref _Visible, GetBackstageElement()?.Visible);
    set => SetProperty(ref _Visible, value);
  }
  private Boolean? _Visible;

  /// <summary>
  /// Specifies the callback that returns whether the control is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Button.GetVisible))]
  public String? GetVisible
  {
    get => GetProperty(ref _GetVisible, GetBackstageElement()?.GetVisible);
    set => SetProperty(ref _GetVisible, value);
  }
  private String? _GetVisible;

  /// <summary>
  /// Specifies the keyboard tip shown for quick access.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Button.Keytip))]
  public String? Keytip
  {
    get => GetProperty(ref _Keytip, GetBackstageElement()?.Keytip);
    set => SetProperty(ref _Keytip, value);
  }
  private String? _Keytip;

  /// <summary>
  /// Specifies the callback that returns the keyboard tip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Button.GetKeytip))]
  public String? GetKeytip
  {
    get => GetProperty(ref _GetKeytip, GetBackstageElement()?.GetKeytip);
    set => SetProperty(ref _GetKeytip, value);
  }
  private String? _GetKeytip;

  /// <summary>
  /// Specifies whether the label is shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Button.ShowLabel))]
  public Boolean? ShowLabel
  {
    get => GetProperty<bool>(ref _ShowLabel, GetBackstageElement()?.ShowLabel);
    set => SetProperty(ref _ShowLabel, value);
  }
  private Boolean? _ShowLabel;

  /// <summary>
  /// Specifies the callback that returns whether the label is shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Button.GetShowLabel))]
  public String? GetShowLabel
  {
    get => GetProperty(ref _GetShowLabel, GetBackstageElement()?.GetShowLabel);
    set => SetProperty(ref _GetShowLabel, value);
  }
  private String? _GetShowLabel;

  /// <summary>
  /// Specifies whether the image is shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Button.ShowImage))]
  public Boolean? ShowImage
  {
    get => GetProperty<bool>(ref _ShowImage, GetBackstageElement()?.ShowImage);
    set => SetProperty(ref _ShowImage, value);
  }
  private Boolean? _ShowImage;

  /// <summary>
  /// Specifies the callback that returns whether the image is shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Button.GetShowImage))]
  public String? GetShowImage
  {
    get => GetProperty(ref _GetShowImage, GetBackstageElement()?.GetShowImage);
    set => SetProperty(ref _GetShowImage, value);
  }
  private String? _GetShowImage;
}