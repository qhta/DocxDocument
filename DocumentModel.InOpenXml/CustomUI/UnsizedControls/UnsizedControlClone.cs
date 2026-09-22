namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the ControlClone Class.</para>
/// <para>This class is available in Office 2007 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso:control.</para>
/// </summary>
[OpenXmlType(typeof(DXOCUI.UnsizedControlClone))]
[DataContract]
[XmlRoot("UnsizedControlClone", Namespace = "DocumentModel.CustomUI")]
[ChildOf(typeof(UnsizedMenu))]
public partial class UnsizedControlClone: ModelElement<DXOCUI.UnsizedControlClone>
{

  /// <summary>
  /// Specifies whether the control is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedControlClone.Enabled))]
  public Boolean? Enabled
  {
    get => GetProperty(ref _Enabled);
    set => SetProperty(ref _Enabled, value);
  }
  private Boolean? _Enabled;

  /// <summary>
  /// Specifies the callback that returns whether the control is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedControlClone.GetEnabled))]
  public String? GetEnabled
  {
    get => GetProperty(ref _GetEnabled);
    set => SetProperty(ref _GetEnabled, value);
  }
  private String? _GetEnabled;

  /// <summary>
  /// Specifies a custom image resource identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedControlClone.Image))]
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
  [OpenXmlProperty(nameof(DXOCUI.UnsizedControlClone.ImageMso))]
  public String? ImageMso
  {
    get => GetProperty(ref _ImageMso);
    set => SetProperty(ref _ImageMso, value);
  }
  private String? _ImageMso;

  /// <summary>
  /// Specifies the callback that returns the control image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedControlClone.GetImage))]
  public String? GetImage
  {
    get => GetProperty(ref _GetImage);
    set => SetProperty(ref _GetImage, value);
  }
  private String? _GetImage;

  /// <summary>
  /// Specifies an application-defined tag for the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedControlClone.Tag))]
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
  [OpenXmlProperty(nameof(DXOCUI.UnsizedControlClone.IdMso))]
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
  [OpenXmlProperty(nameof(DXOCUI.UnsizedControlClone.Screentip))]
  public String? Screentip
  {
    get => GetProperty(ref _Screentip);
    set => SetProperty(ref _Screentip, value);
  }
  private String? _Screentip;

  /// <summary>
  /// Specifies the callback that returns screen tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedControlClone.GetScreentip))]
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
  [OpenXmlProperty(nameof(DXOCUI.UnsizedControlClone.Supertip))]
  public String? Supertip
  {
    get => GetProperty(ref _Supertip);
    set => SetProperty(ref _Supertip, value);
  }
  private String? _Supertip;

  /// <summary>
  /// Specifies the callback that returns super tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedControlClone.GetSupertip))]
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
  [OpenXmlProperty(nameof(DXOCUI.UnsizedControlClone.Label))]
  public String? Label
  {
    get => GetProperty(ref _Label);
    set => SetProperty(ref _Label, value);
  }
  private String? _Label;

  /// <summary>
  /// Specifies the callback that returns the control label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedControlClone.GetLabel))]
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
  [OpenXmlProperty(nameof(DXOCUI.UnsizedControlClone.InsertAfterMso))]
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
  [OpenXmlProperty(nameof(DXOCUI.UnsizedControlClone.InsertBeforeMso))]
  public String? InsertBeforeMso
  {
    get => GetProperty(ref _InsertBeforeMso);
    set => SetProperty(ref _InsertBeforeMso, value);
  }
  private String? _InsertBeforeMso;

  /// <summary>
  /// Specifies whether the control is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedControlClone.Visible))]
  public Boolean? Visible
  {
    get => GetProperty(ref _Visible);
    set => SetProperty(ref _Visible, value);
  }
  private Boolean? _Visible;

  /// <summary>
  /// Specifies the callback that returns whether the control is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedControlClone.GetVisible))]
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
  [OpenXmlProperty(nameof(DXOCUI.UnsizedControlClone.Keytip))]
  public String? Keytip
  {
    get => GetProperty(ref _Keytip);
    set => SetProperty(ref _Keytip, value);
  }
  private String? _Keytip;

  /// <summary>
  /// Specifies the callback that returns the keyboard tip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedControlClone.GetKeytip))]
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
  [OpenXmlProperty(nameof(DXOCUI.UnsizedControlClone.ShowLabel))]
  public Boolean? ShowLabel
  {
    get => GetProperty(ref _ShowLabel);
    set => SetProperty(ref _ShowLabel, value);
  }
  private Boolean? _ShowLabel;

  /// <summary>
  /// Specifies the callback that returns whether the label is shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedControlClone.GetShowLabel))]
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
  [OpenXmlProperty(nameof(DXOCUI.UnsizedControlClone.ShowImage))]
  public Boolean? ShowImage
  {
    get => GetProperty(ref _ShowImage);
    set => SetProperty(ref _ShowImage, value);
  }
  private Boolean? _ShowImage;

  /// <summary>
  /// Specifies the callback that returns whether the image is shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.UnsizedControlClone.GetShowImage))]
  public String? GetShowImage
  {
    get => GetProperty(ref _GetShowImage);
    set => SetProperty(ref _GetShowImage, value);
  }
  private String? _GetShowImage;
}
