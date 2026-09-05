namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the VisibleToggleButton Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:toggleButton.</para>
/// </summary>
[OpenXmlType(typeof(DXO10CUI.VisibleToggleButton))]
[DataContract]
[XmlRoot("VisibleToggleButton", Namespace = "DocumentModel.CustomUI")]
public partial class VisibleToggleButton: ModelElement<DXO10CUI.VisibleToggleButton>
{
  /// <summary>
  /// Specifies the callback that returns pressed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleToggleButton.GetPressed))]
  public String? GetPressed
  {
    get => _GetPressed ??= GetStringProperty(GetBackstageElement()?.GetPressed);
    set => UpdateStringField(ref _GetPressed, value);
  }
  private String? _GetPressed;

  /// <summary>
  /// Specifies the callback invoked when action occurs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleToggleButton.OnAction))]
  public String? OnAction
  {
    get => _OnAction ??= GetStringProperty(GetBackstageElement()?.OnAction);
    set => UpdateStringField(ref _OnAction, value);
  }
  private String? _OnAction;

  /// <summary>
  /// Specifies whether the control is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleToggleButton.Enabled))]
  public Boolean? Enabled
  {
    get => _Enabled ??= GetValueProperty<bool>(GetBackstageElement()?.Enabled);
    set => UpdateField(ref _Enabled, value);
  }
  private Boolean? _Enabled;

  /// <summary>
  /// Specifies the callback that returns enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleToggleButton.GetEnabled))]
  public String? GetEnabled
  {
    get => _GetEnabled ??= GetStringProperty(GetBackstageElement()?.GetEnabled);
    set => UpdateStringField(ref _GetEnabled, value);
  }
  private String? _GetEnabled;

  /// <summary>
  /// Specifies descriptive text associated with the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleToggleButton.Description))]
  public String? Description
  {
    get => _Description ??= GetStringProperty(GetBackstageElement()?.Description);
    set => UpdateStringField(ref _Description, value);
  }
  private String? _Description;

  /// <summary>
  /// Specifies the callback that returns description.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleToggleButton.GetDescription))]
  public String? GetDescription
  {
    get => _GetDescription ??= GetStringProperty(GetBackstageElement()?.GetDescription);
    set => UpdateStringField(ref _GetDescription, value);
  }
  private String? _GetDescription;

  /// <summary>
  /// Specifies a custom image resource identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleToggleButton.Image))]
  public String? Image
  {
    get => _Image ??= GetStringProperty(GetBackstageElement()?.Image);
    set => UpdateStringField(ref _Image, value);
  }
  private String? _Image;

  /// <summary>
  /// Specifies the built-in Office image identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleToggleButton.ImageMso))]
  public String? ImageMso
  {
    get => _ImageMso ??= GetStringProperty(GetBackstageElement()?.ImageMso);
    set => UpdateStringField(ref _ImageMso, value);
  }
  private String? _ImageMso;

  /// <summary>
  /// Specifies the callback that returns image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleToggleButton.GetImage))]
  public String? GetImage
  {
    get => _GetImage ??= GetStringProperty(GetBackstageElement()?.GetImage);
    set => UpdateStringField(ref _GetImage, value);
  }
  private String? _GetImage;

  /// <summary>
  /// Specifies the unique identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleToggleButton.Id))]
  public String? Id
  {
    get => _Id ??= GetStringProperty(GetBackstageElement()?.Id);
    set => UpdateStringField(ref _Id, value);
  }
  private String? _Id;

  /// <summary>
  /// Specifies the qualified identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleToggleButton.QualifiedId))]
  public String? QualifiedId
  {
    get => _QualifiedId ??= GetStringProperty(GetBackstageElement()?.QualifiedId);
    set => UpdateStringField(ref _QualifiedId, value);
  }
  private String? _QualifiedId;

  /// <summary>
  /// Specifies an application-defined tag for the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleToggleButton.Tag))]
  public String? Tag
  {
    get => _Tag ??= GetStringProperty(GetBackstageElement()?.Tag);
    set => UpdateStringField(ref _Tag, value);
  }
  private String? _Tag;

  /// <summary>
  /// Specifies the identifier of a built-in Office control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleToggleButton.IdMso))]
  public String? IdMso
  {
    get => _IdMso ??= GetStringProperty(GetBackstageElement()?.IdMso);
    set => UpdateStringField(ref _IdMso, value);
  }
  private String? _IdMso;

  /// <summary>
  /// Specifies the short screen tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleToggleButton.Screentip))]
  public String? Screentip
  {
    get => _Screentip ??= GetStringProperty(GetBackstageElement()?.Screentip);
    set => UpdateStringField(ref _Screentip, value);
  }
  private String? _Screentip;

  /// <summary>
  /// Specifies the callback that returns screentip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleToggleButton.GetScreentip))]
  public String? GetScreentip
  {
    get => _GetScreentip ??= GetStringProperty(GetBackstageElement()?.GetScreentip);
    set => UpdateStringField(ref _GetScreentip, value);
  }
  private String? _GetScreentip;

  /// <summary>
  /// Specifies the extended super tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleToggleButton.Supertip))]
  public String? Supertip
  {
    get => _Supertip ??= GetStringProperty(GetBackstageElement()?.Supertip);
    set => UpdateStringField(ref _Supertip, value);
  }
  private String? _Supertip;

  /// <summary>
  /// Specifies the callback that returns supertip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleToggleButton.GetSupertip))]
  public String? GetSupertip
  {
    get => _GetSupertip ??= GetStringProperty(GetBackstageElement()?.GetSupertip);
    set => UpdateStringField(ref _GetSupertip, value);
  }
  private String? _GetSupertip;

  /// <summary>
  /// Specifies the display label of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleToggleButton.Label))]
  public String? Label
  {
    get => _Label ??= GetStringProperty(GetBackstageElement()?.Label);
    set => UpdateStringField(ref _Label, value);
  }
  private String? _Label;

  /// <summary>
  /// Specifies the callback that returns label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleToggleButton.GetLabel))]
  public String? GetLabel
  {
    get => _GetLabel ??= GetStringProperty(GetBackstageElement()?.GetLabel);
    set => UpdateStringField(ref _GetLabel, value);
  }
  private String? _GetLabel;

  /// <summary>
  /// Specifies a built-in control after which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleToggleButton.InsertAfterMso))]
  public String? InsertAfterMso
  {
    get => _InsertAfterMso ??= GetStringProperty(GetBackstageElement()?.InsertAfterMso);
    set => UpdateStringField(ref _InsertAfterMso, value);
  }
  private String? _InsertAfterMso;

  /// <summary>
  /// Specifies a built-in control before which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleToggleButton.InsertBeforeMso))]
  public String? InsertBeforeMso
  {
    get => _InsertBeforeMso ??= GetStringProperty(GetBackstageElement()?.InsertBeforeMso);
    set => UpdateStringField(ref _InsertBeforeMso, value);
  }
  private String? _InsertBeforeMso;

  /// <summary>
  /// Specifies a qualified control identifier after which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleToggleButton.InsertAfterQulifiedId))]
  public String? InsertAfterQualifiedId
  {
    get => _InsertAfterQualifiedId ??= GetStringProperty(GetBackstageElement()?.InsertAfterQulifiedId);
    set => UpdateStringField(ref _InsertAfterQualifiedId, value);
  }
  private String? _InsertAfterQualifiedId;

  /// <summary>
  /// Specifies a qualified control identifier before which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleToggleButton.InsertBeforeQulifiedId))]
  public String? InsertBeforeQualifiedId
  {
    get => _InsertBeforeQualifiedId ??= GetStringProperty(GetBackstageElement()?.InsertBeforeQulifiedId);
    set => UpdateStringField(ref _InsertBeforeQualifiedId, value);
  }
  private String? _InsertBeforeQualifiedId;

  /// <summary>
  /// Specifies the keyboard tip shown for quick access.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleToggleButton.Keytip))]
  public String? Keytip
  {
    get => _Keytip ??= GetStringProperty(GetBackstageElement()?.Keytip);
    set => UpdateStringField(ref _Keytip, value);
  }
  private String? _Keytip;

  /// <summary>
  /// Specifies the callback that returns keytip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleToggleButton.GetKeytip))]
  public String? GetKeytip
  {
    get => _GetKeytip ??= GetStringProperty(GetBackstageElement()?.GetKeytip);
    set => UpdateStringField(ref _GetKeytip, value);
  }
  private String? _GetKeytip;

  /// <summary>
  /// Specifies whether the label is shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleToggleButton.ShowLabel))]
  public Boolean? ShowLabel
  {
    get => _ShowLabel ??= GetValueProperty<bool>(GetBackstageElement()?.ShowLabel);
    set => UpdateField(ref _ShowLabel, value);
  }
  private Boolean? _ShowLabel;

  /// <summary>
  /// Specifies the callback that returns show label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleToggleButton.GetShowLabel))]
  public String? GetShowLabel
  {
    get => _GetShowLabel ??= GetStringProperty(GetBackstageElement()?.GetShowLabel);
    set => UpdateStringField(ref _GetShowLabel, value);
  }
  private String? _GetShowLabel;

  /// <summary>
  /// Specifies whether the image is shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleToggleButton.ShowImage))]
  public Boolean? ShowImage
  {
    get => _ShowImage ??= GetValueProperty<bool>(GetBackstageElement()?.ShowImage);
    set => UpdateField(ref _ShowImage, value);
  }
  private Boolean? _ShowImage;

  /// <summary>
  /// Specifies the callback that returns show image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.VisibleToggleButton.GetShowImage))]
  public String? GetShowImage
  {
    get => _GetShowImage ??= GetStringProperty(GetBackstageElement()?.GetShowImage);
    set => UpdateStringField(ref _GetShowImage, value);
  }
  private String? _GetShowImage;
}