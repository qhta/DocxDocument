namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the BackstageMenuButton Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:button.</para>
/// </summary>
[OpenXmlType(typeof(DXO10CUI.BackstageMenuButton))]
[DataContract]
[XmlRoot("BackstageMenuButton", Namespace = "DocumentModel.CustomUI")]
[ChildOf(typeof(BackstageMenuGroup))]
public partial class BackstageMenuButton: ModelElement<DXO10CUI.BackstageMenuButton>
{
  /// <summary>
  /// Specifies descriptive text associated with the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuButton.Description))]
  public String? Description
  {
    get => GetProperty(ref _Description, GetBackstageObject()?.Description);
    set => SetProperty(ref _Description, value);
  }
  private String? _Description;

  /// <summary>
  /// Specifies the callback that returns the description text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuButton.GetDescription))]
  public String? GetDescription
  {
    get => GetProperty(ref _GetDescription, GetBackstageObject()?.GetDescription);
    set => SetProperty(ref _GetDescription, value);
  }
  private String? _GetDescription;

  /// <summary>
  /// Specifies the unique identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuButton.Id))]
  public String? Id
  {
    get => GetProperty(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private String? _Id;

  /// <summary>
  /// Specifies the qualified identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuButton.QualifiedId))]
  public String? QualifiedId
  {
    get => GetProperty(ref _QualifiedId, GetBackstageObject()?.QualifiedId);
    set => SetProperty(ref _QualifiedId, value);
  }
  private String? _QualifiedId;

  /// <summary>
  /// Specifies an application-defined tag for the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuButton.Tag))]
  public String? Tag
  {
    get => GetProperty(ref _Tag, GetBackstageObject()?.Tag);
    set => SetProperty(ref _Tag, value);
  }
  private String? _Tag;

  /// <summary>
  /// Specifies the callback invoked when the control action occurs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuButton.OnAction))]
  public String? OnAction
  {
    get => GetProperty(ref _OnAction, GetBackstageObject()?.OnAction);
    set => SetProperty(ref _OnAction, value);
  }
  private String? _OnAction;

  /// <summary>
  /// Specifies whether the action is marked as definitive.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuButton.IsDefinitive))]
  public Boolean? IsDefinitive
  {
    get => GetProperty<bool>(ref _IsDefinitive, GetBackstageObject()?.IsDefinitive);
    set => SetProperty(ref _IsDefinitive, value);
  }
  private Boolean? _IsDefinitive;

  /// <summary>
  /// Specifies whether the control is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuButton.Enabled))]
  public Boolean? Enabled
  {
    get => GetProperty<bool>(ref _Enabled, GetBackstageObject()?.Enabled);
    set => SetProperty(ref _Enabled, value);
  }
  private Boolean? _Enabled;

  /// <summary>
  /// Specifies the callback that returns whether the control is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuButton.GetEnabled))]
  public String? GetEnabled
  {
    get => GetProperty(ref _GetEnabled, GetBackstageObject()?.GetEnabled);
    set => SetProperty(ref _GetEnabled, value);
  }
  private String? _GetEnabled;

  /// <summary>
  /// Specifies the display label of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuButton.Label))]
  public String? Label
  {
    get => GetProperty(ref _Label, GetBackstageObject()?.Label);
    set => SetProperty(ref _Label, value);
  }
  private String? _Label;

  /// <summary>
  /// Specifies the callback that returns the control label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuButton.GetLabel))]
  public String? GetLabel
  {
    get => GetProperty(ref _GetLabel, GetBackstageObject()?.GetLabel);
    set => SetProperty(ref _GetLabel, value);
  }
  private String? _GetLabel;

  /// <summary>
  /// Specifies whether the control is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuButton.Visible))]
  public Boolean? Visible
  {
    get => GetProperty<bool>(ref _Visible, GetBackstageObject()?.Visible);
    set => SetProperty(ref _Visible, value);
  }
  private Boolean? _Visible;

  /// <summary>
  /// Specifies the callback that returns whether the control is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuButton.GetVisible))]
  public String? GetVisible
  {
    get => GetProperty(ref _GetVisible, GetBackstageObject()?.GetVisible);
    set => SetProperty(ref _GetVisible, value);
  }
  private String? _GetVisible;

  /// <summary>
  /// Specifies the keyboard tip shown for quick access.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuButton.Keytip))]
  public String? Keytip
  {
    get => GetProperty(ref _Keytip, GetBackstageObject()?.Keytip);
    set => SetProperty(ref _Keytip, value);
  }
  private String? _Keytip;

  /// <summary>
  /// Specifies the callback that returns the keyboard tip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuButton.GetKeytip))]
  public String? GetKeytip
  {
    get => GetProperty(ref _GetKeytip, GetBackstageObject()?.GetKeytip);
    set => SetProperty(ref _GetKeytip, value);
  }
  private String? _GetKeytip;

  /// <summary>
  /// Specifies a custom image resource identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuButton.Image))]
  public String? Image
  {
    get => GetProperty(ref _Image, GetBackstageObject()?.Image);
    set => SetProperty(ref _Image, value);
  }
  private String? _Image;

  /// <summary>
  /// Specifies the built-in Office image identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuButton.ImageMso))]
  public String? ImageMso
  {
    get => GetProperty(ref _ImageMso, GetBackstageObject()?.ImageMso);
    set => SetProperty(ref _ImageMso, value);
  }
  private String? _ImageMso;

  /// <summary>
  /// Specifies the callback that returns the control image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.BackstageMenuButton.GetImage))]
  public String? GetImage
  {
    get => GetProperty(ref _GetImage, GetBackstageObject()?.GetImage);
    set => SetProperty(ref _GetImage, value);
  }
  private String? _GetImage;
}