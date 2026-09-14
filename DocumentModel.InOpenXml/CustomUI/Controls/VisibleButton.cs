namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the VisibleButton Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:button.</para>
/// </summary>
[OpenXmlType(typeof(DXO10CUI.VisibleButton))]
[DataContract]
[XmlRoot("VisibleButton", Namespace = "DocumentModel.CustomUI")]
[ChildOf(typeof(SplitButton))]
[ChildOf(typeof(SplitButtonRegular))]
[ChildOf(typeof(SplitButtonWithTitle))]
public partial class VisibleButton : ModelElement<DXO10CUI.VisibleButton>
{
  /// <summary>
  /// Specifies the callback invoked when action occurs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleButton.OnAction))]
  public String? OnAction
  {
    get => GetProperty(ref _OnAction, GetBackstageObject()?.OnAction);
    set => SetProperty(ref _OnAction, value);
  }
  private String? _OnAction;

  /// <summary>
  /// Specifies whether the control is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleButton.Enabled))]
  public Boolean? Enabled
  {
    get => GetProperty<bool>(ref _Enabled, GetBackstageObject()?.Enabled);
    set => SetProperty(ref _Enabled, value);
  }
  private Boolean? _Enabled;

  /// <summary>
  /// Specifies the callback that returns enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleButton.GetEnabled))]
  public String? GetEnabled
  {
    get => GetProperty(ref _GetEnabled, GetBackstageObject()?.GetEnabled);
    set => SetProperty(ref _GetEnabled, value);
  }
  private String? _GetEnabled;

  /// <summary>
  /// Specifies descriptive text associated with the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleButton.Description))]
  public String? Description
  {
    get => GetProperty(ref _Description, GetBackstageObject()?.Description);
    set => SetProperty(ref _Description, value);
  }
  private String? _Description;

  /// <summary>
  /// Specifies the callback that returns description.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleButton.GetDescription))]
  public String? GetDescription
  {
    get => GetProperty(ref _GetDescription, GetBackstageObject()?.GetDescription);
    set => SetProperty(ref _GetDescription, value);
  }
  private String? _GetDescription;

  /// <summary>
  /// Specifies a custom image resource identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleButton.Image))]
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
  [OpenXmlProperty(nameof(DXO10CUI.VisibleButton.ImageMso))]
  public String? ImageMso
  {
    get => GetProperty(ref _ImageMso, GetBackstageObject()?.ImageMso);
    set => SetProperty(ref _ImageMso, value);
  }
  private String? _ImageMso;

  /// <summary>
  /// Specifies the callback that returns image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleButton.GetImage))]
  public String? GetImage
  {
    get => GetProperty(ref _GetImage, GetBackstageObject()?.GetImage);
    set => SetProperty(ref _GetImage, value);
  }
  private String? _GetImage;

  /// <summary>
  /// Specifies the unique identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleButton.Id))]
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
  [OpenXmlProperty(nameof(DXO10CUI.VisibleButton.QualifiedId))]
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
  [OpenXmlProperty(nameof(DXO10CUI.VisibleButton.Tag))]
  public String? Tag
  {
    get => GetProperty(ref _Tag, GetBackstageObject()?.Tag);
    set => SetProperty(ref _Tag, value);
  }
  private String? _Tag;

  /// <summary>
  /// Specifies the identifier of a built-in Office control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleButton.IdMso))]
  public String? IdMso
  {
    get => GetProperty(ref _IdMso, GetBackstageObject()?.IdMso);
    set => SetProperty(ref _IdMso, value);
  }
  private String? _IdMso;

  /// <summary>
  /// Specifies the short screen tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleButton.Screentip))]
  public String? Screentip
  {
    get => GetProperty(ref _Screentip, GetBackstageObject()?.Screentip);
    set => SetProperty(ref _Screentip, value);
  }
  private String? _Screentip;

  /// <summary>
  /// Specifies the callback that returns screentip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleButton.GetScreentip))]
  public String? GetScreentip
  {
    get => GetProperty(ref _GetScreentip, GetBackstageObject()?.GetScreentip);
    set => SetProperty(ref _GetScreentip, value);
  }
  private String? _GetScreentip;

  /// <summary>
  /// Specifies the extended super tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleButton.Supertip))]
  public String? Supertip
  {
    get => GetProperty(ref _Supertip, GetBackstageObject()?.Supertip);
    set => SetProperty(ref _Supertip, value);
  }
  private String? _Supertip;

  /// <summary>
  /// Specifies the callback that returns supertip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleButton.GetSupertip))]
  public String? GetSupertip
  {
    get => GetProperty(ref _GetSupertip, GetBackstageObject()?.GetSupertip);
    set => SetProperty(ref _GetSupertip, value);
  }
  private String? _GetSupertip;

  /// <summary>
  /// Specifies the display label of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleButton.Label))]
  public String? Label
  {
    get => GetProperty(ref _Label, GetBackstageObject()?.Label);
    set => SetProperty(ref _Label, value);
  }
  private String? _Label;

  /// <summary>
  /// Specifies the callback that returns label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleButton.GetLabel))]
  public String? GetLabel
  {
    get => GetProperty(ref _GetLabel, GetBackstageObject()?.GetLabel);
    set => SetProperty(ref _GetLabel, value);
  }
  private String? _GetLabel;

  /// <summary>
  /// Specifies a built-in control after which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleButton.InsertAfterMso))]
  public String? InsertAfterMso
  {
    get => GetProperty(ref _InsertAfterMso, GetBackstageObject()?.InsertAfterMso);
    set => SetProperty(ref _InsertAfterMso, value);
  }
  private String? _InsertAfterMso;

  /// <summary>
  /// Specifies a built-in control before which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleButton.InsertBeforeMso))]
  public String? InsertBeforeMso
  {
    get => GetProperty(ref _InsertBeforeMso, GetBackstageObject()?.InsertBeforeMso);
    set => SetProperty(ref _InsertBeforeMso, value);
  }
  private String? _InsertBeforeMso;

  /// <summary>
  /// Specifies a qualified control identifier after which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleButton.InsertAfterQulifiedId))]
  public String? InsertAfterQualifiedId
  {
    get => GetProperty(ref _InsertAfterQualifiedId, GetBackstageObject()?.InsertAfterQulifiedId);
    set => SetProperty(ref _InsertAfterQualifiedId, value);
  }
  private String? _InsertAfterQualifiedId;

  /// <summary>
  /// Specifies a qualified control identifier before which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleButton.InsertBeforeQulifiedId))]
  public String? InsertBeforeQualifiedId
  {
    get => GetProperty(ref _InsertBeforeQualifiedId, GetBackstageObject()?.InsertBeforeQulifiedId);
    set => SetProperty(ref _InsertBeforeQualifiedId, value);
  }
  private String? _InsertBeforeQualifiedId;

  /// <summary>
  /// Specifies the keyboard tip shown for quick access.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleButton.Keytip))]
  public String? Keytip
  {
    get => GetProperty(ref _Keytip, GetBackstageObject()?.Keytip);
    set => SetProperty(ref _Keytip, value);
  }
  private String? _Keytip;

  /// <summary>
  /// Specifies the callback that returns keytip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleButton.GetKeytip))]
  public String? GetKeytip
  {
    get => GetProperty(ref _GetKeytip, GetBackstageObject()?.GetKeytip);
    set => SetProperty(ref _GetKeytip, value);
  }
  private String? _GetKeytip;

  /// <summary>
  /// Specifies whether the label is shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleButton.ShowLabel))]
  public Boolean? ShowLabel
  {
    get => GetProperty<bool>(ref _ShowLabel, GetBackstageObject()?.ShowLabel);
    set => SetProperty(ref _ShowLabel, value);
  }
  private Boolean? _ShowLabel;

  /// <summary>
  /// Specifies the callback that returns show label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleButton.GetShowLabel))]
  public String? GetShowLabel
  {
    get => GetProperty(ref _GetShowLabel, GetBackstageObject()?.GetShowLabel);
    set => SetProperty(ref _GetShowLabel, value);
  }
  private String? _GetShowLabel;

  /// <summary>
  /// Specifies whether the image is shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleButton.ShowImage))]
  public Boolean? ShowImage
  {
    get => GetProperty<bool>(ref _ShowImage, GetBackstageObject()?.ShowImage);
    set => SetProperty(ref _ShowImage, value);
  }
  private Boolean? _ShowImage;

  /// <summary>
  /// Specifies the callback that returns show image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleButton.GetShowImage))]
  public String? GetShowImage
  {
    get => GetProperty(ref _GetShowImage, GetBackstageObject()?.GetShowImage);
    set => SetProperty(ref _GetShowImage, value);
  }
  private String? _GetShowImage;
}