namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the ToggleButton Class.</para>
/// <para>This class is available in Office 2007and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso:toggleButton.</para>
/// </summary>
[OpenXmlType(typeof(DXOCUI.UnsizedToggleButton))]
[DataContract]
[XmlRoot("UnsignedToggleButton", Namespace = "DocumentModel.CustomUI")]
public partial class UnsignedToggleButton: ModelElement<DXOCUI.UnsizedToggleButton>
{

  /// <summary>
  /// Specifies the callback that returns pressed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedToggleButton.GetPressed))]
  public string? GetPressed
  {
    get => GetProperty(ref _GetPressed, GetBackstageObject()?.GetPressed);
    set => SetProperty(ref _GetPressed, value);
  }
  private string? _GetPressed;

  /// <summary>
  /// Specifies the callback invoked when action occurs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedToggleButton.OnAction))]
  public string? OnAction
  {
    get => GetProperty(ref _OnAction, GetBackstageObject()?.OnAction);
    set => SetProperty(ref _OnAction, value);
  }
  private string? _OnAction;

  /// <summary>
  /// Specifies whether the control is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedToggleButton.Enabled))]
  public bool? Enabled
  {
    get => GetProperty<bool>(ref _Enabled, GetBackstageObject()?.Enabled);
    set => SetProperty(ref _Enabled, value);
  }
  private bool? _Enabled;

  /// <summary>
  /// Specifies the callback that returns enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedToggleButton.GetEnabled))]
  public string? GetEnabled
  {
    get => GetProperty(ref _GetEnabled, GetBackstageObject()?.GetEnabled);
    set => SetProperty(ref _GetEnabled, value);
  }
  private string? _GetEnabled;

  /// <summary>
  /// Specifies descriptive text associated with the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedToggleButton.Description))]
  public string? Description
  {
    get => GetProperty(ref _Description, GetBackstageObject()?.Description);
    set => SetProperty(ref _Description, value);
  }
  private string? _Description;

  /// <summary>
  /// Specifies the callback that returns description.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedToggleButton.GetDescription))]
  public string? GetDescription
  {
    get => GetProperty(ref _GetDescription, GetBackstageObject()?.GetDescription);
    set => SetProperty(ref _GetDescription, value);
  }
  private string? _GetDescription;

  /// <summary>
  /// Specifies a custom image resource identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedToggleButton.Image))]
  public string? Image
  {
    get => GetProperty(ref _Image, GetBackstageObject()?.Image);
    set => SetProperty(ref _Image, value);
  }
  private string? _Image;

  /// <summary>
  /// Specifies the built-in Office image identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedToggleButton.ImageMso))]
  public string? ImageMso
  {
    get => GetProperty(ref _ImageMso, GetBackstageObject()?.ImageMso);
    set => SetProperty(ref _ImageMso, value);
  }
  private string? _ImageMso;

  /// <summary>
  /// Specifies the callback that returns image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedToggleButton.GetImage))]
  public string? GetImage
  {
    get => GetProperty(ref _GetImage, GetBackstageObject()?.GetImage);
    set => SetProperty(ref _GetImage, value);
  }
  private string? _GetImage;

  /// <summary>
  /// Specifies the unique identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedToggleButton.Id))]
  public string? Id
  {
    get => GetProperty(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private string? _Id;

  /// <summary>
  /// Specifies an application-defined tag for the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedToggleButton.Tag))]
  public string? Tag
  {
    get => GetProperty(ref _Tag, GetBackstageObject()?.Tag);
    set => SetProperty(ref _Tag, value);
  }
  private string? _Tag;

  /// <summary>
  /// Specifies the identifier of a built-in Office control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedToggleButton.IdMso))]
  public string? IdMso
  {
    get => GetProperty(ref _IdMso, GetBackstageObject()?.IdMso);
    set => SetProperty(ref _IdMso, value);
  }
  private string? _IdMso;

  /// <summary>
  /// Specifies the short screen tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedToggleButton.Screentip))]
  public string? Screentip
  {
    get => GetProperty(ref _Screentip, GetBackstageObject()?.Screentip);
    set => SetProperty(ref _Screentip, value);
  }
  private string? _Screentip;

  /// <summary>
  /// Specifies the callback that returns screentip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedToggleButton.GetScreentip))]
  public string? GetScreentip
  {
    get => GetProperty(ref _GetScreentip, GetBackstageObject()?.GetScreentip);
    set => SetProperty(ref _GetScreentip, value);
  }
  private string? _GetScreentip;

  /// <summary>
  /// Specifies the extended super tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedToggleButton.Supertip))]
  public string? Supertip
  {
    get => GetProperty(ref _Supertip, GetBackstageObject()?.Supertip);
    set => SetProperty(ref _Supertip, value);
  }
  private string? _Supertip;

  /// <summary>
  /// Specifies the callback that returns supertip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedToggleButton.GetSupertip))]
  public string? GetSupertip
  {
    get => GetProperty(ref _GetSupertip, GetBackstageObject()?.GetSupertip);
    set => SetProperty(ref _GetSupertip, value);
  }
  private string? _GetSupertip;

  /// <summary>
  /// Specifies the display label of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedToggleButton.Label))]
  public string? Label
  {
    get => GetProperty(ref _Label, GetBackstageObject()?.Label);
    set => SetProperty(ref _Label, value);
  }
  private string? _Label;

  /// <summary>
  /// Specifies the callback that returns label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedToggleButton.GetLabel))]
  public string? GetLabel
  {
    get => GetProperty(ref _GetLabel, GetBackstageObject()?.GetLabel);
    set => SetProperty(ref _GetLabel, value);
  }
  private string? _GetLabel;

  /// <summary>
  /// Specifies a built-in control after which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedToggleButton.InsertAfterMso))]
  public string? InsertAfterMso
  {
    get => GetProperty(ref _InsertAfterMso, GetBackstageObject()?.InsertAfterMso);
    set => SetProperty(ref _InsertAfterMso, value);
  }
  private string? _InsertAfterMso;

  /// <summary>
  /// Specifies a built-in control before which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedToggleButton.InsertBeforeMso))]
  public string? InsertBeforeMso
  {
    get => GetProperty(ref _InsertBeforeMso, GetBackstageObject()?.InsertBeforeMso);
    set => SetProperty(ref _InsertBeforeMso, value);
  }
  private string? _InsertBeforeMso;

  /// <summary>
  /// Specifies whether the control is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedToggleButton.Visible))]
  public bool? Visible
  {
    get => GetProperty<bool>(ref _Visible, GetBackstageObject()?.Visible);
    set => SetProperty(ref _Visible, value);
  }
  private bool? _Visible;

  /// <summary>
  /// Specifies the callback that returns visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedToggleButton.GetVisible))]
  public string? GetVisible
  {
    get => GetProperty(ref _GetVisible, GetBackstageObject()?.GetVisible);
    set => SetProperty(ref _GetVisible, value);
  }
  private string? _GetVisible;

  /// <summary>
  /// Specifies the keyboard tip shown for quick access.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedToggleButton.Keytip))]
  public string? Keytip
  {
    get => GetProperty(ref _Keytip, GetBackstageObject()?.Keytip);
    set => SetProperty(ref _Keytip, value);
  }
  private string? _Keytip;

  /// <summary>
  /// Specifies the callback that returns keytip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedToggleButton.GetKeytip))]
  public string? GetKeytip
  {
    get => GetProperty(ref _GetKeytip, GetBackstageObject()?.GetKeytip);
    set => SetProperty(ref _GetKeytip, value);
  }
  private string? _GetKeytip;

  /// <summary>
  /// Specifies whether the label is shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedToggleButton.ShowLabel))]
  public bool? ShowLabel
  {
    get => GetProperty<bool>(ref _ShowLabel, GetBackstageObject()?.ShowLabel);
    set => SetProperty(ref _ShowLabel, value);
  }
  private bool? _ShowLabel;

  /// <summary>
  /// Specifies the callback that returns show label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedToggleButton.GetShowLabel))]
  public string? GetShowLabel
  {
    get => GetProperty(ref _GetShowLabel, GetBackstageObject()?.GetShowLabel);
    set => SetProperty(ref _GetShowLabel, value);
  }
  private string? _GetShowLabel;

  /// <summary>
  /// Specifies whether the image is shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedToggleButton.ShowImage))]
  public bool? ShowImage
  {
    get => GetProperty<bool>(ref _ShowImage, GetBackstageObject()?.ShowImage);
    set => SetProperty(ref _ShowImage, value);
  }
  private bool? _ShowImage;

  /// <summary>
  /// Specifies the callback that returns show image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedToggleButton.GetShowImage))]
  public string? GetShowImage
  {
    get => GetProperty(ref _GetShowImage, GetBackstageObject()?.GetShowImage);
    set => SetProperty(ref _GetShowImage, value);
  }
  private string? _GetShowImage;
}