namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the ToggleButton Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:toggleButton.</para>
/// </summary>
[OpenXmlType(typeof(DXO10CUI.ToggleButton))]
[DataContract]
[XmlRoot("ToggleButton", Namespace = "DocumentModel.CustomUI")]
public partial class ToggleButton: ModelElement<DXO10CUI.ToggleButton>
{
  /// <summary>
  /// Specifies the size mode of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButton.Size))]
  public Size? Size
  {
    get => _Size ??= GetValueProperty<Size>(GetBackstageElement()?.Size);
    set => UpdateField(ref _Size, value);
  }
  private Size? _Size;

  /// <summary>
  /// Specifies the callback that returns size.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButton.GetSize))]
  public string? GetSize
  {
    get => _GetSize ??= GetStringProperty(GetBackstageElement()?.GetSize);
    set => UpdateStringField(ref _GetSize, value);
  }
  private string? _GetSize;

  /// <summary>
  /// Specifies the callback that returns pressed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButton.GetPressed))]
  public string? GetPressed
  {
    get => _GetPressed ??= GetStringProperty(GetBackstageElement()?.GetPressed);
    set => UpdateStringField(ref _GetPressed, value);
  }
  private string? _GetPressed;

  /// <summary>
  /// Specifies the callback invoked when action occurs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButton.OnAction))]
  public string? OnAction
  {
    get => _OnAction ??= GetStringProperty(GetBackstageElement()?.OnAction);
    set => UpdateStringField(ref _OnAction, value);
  }
  private string? _OnAction;

  /// <summary>
  /// Specifies whether the control is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButton.Enabled))]
  public bool? Enabled
  {
    get => _Enabled ??= GetValueProperty<bool>(GetBackstageElement()?.Enabled);
    set => UpdateField(ref _Enabled, value);
  }
  private bool? _Enabled;

  /// <summary>
  /// Specifies the callback that returns enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButton.GetEnabled))]
  public string? GetEnabled
  {
    get => _GetEnabled ??= GetStringProperty(GetBackstageElement()?.GetEnabled);
    set => UpdateStringField(ref _GetEnabled, value);
  }
  private string? _GetEnabled;

  /// <summary>
  /// Specifies descriptive text associated with the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButton.Description))]
  public string? Description
  {
    get => _Description ??= GetStringProperty(GetBackstageElement()?.Description);
    set => UpdateStringField(ref _Description, value);
  }
  private string? _Description;

  /// <summary>
  /// Specifies the callback that returns description.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButton.GetDescription))]
  public string? GetDescription
  {
    get => _GetDescription ??= GetStringProperty(GetBackstageElement()?.GetDescription);
    set => UpdateStringField(ref _GetDescription, value);
  }
  private string? _GetDescription;

  /// <summary>
  /// Specifies a custom image resource identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButton.Image))]
  public string? Image
  {
    get => _Image ??= GetStringProperty(GetBackstageElement()?.Image);
    set => UpdateStringField(ref _Image, value);
  }
  private string? _Image;

  /// <summary>
  /// Specifies the built-in Office image identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButton.ImageMso))]
  public string? ImageMso
  {
    get => _ImageMso ??= GetStringProperty(GetBackstageElement()?.ImageMso);
    set => UpdateStringField(ref _ImageMso, value);
  }
  private string? _ImageMso;

  /// <summary>
  /// Specifies the callback that returns image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButton.GetImage))]
  public string? GetImage
  {
    get => _GetImage ??= GetStringProperty(GetBackstageElement()?.GetImage);
    set => UpdateStringField(ref _GetImage, value);
  }
  private string? _GetImage;

  /// <summary>
  /// Specifies the unique identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButton.Id))]
  public string? Id
  {
    get => _Id ??= GetStringProperty(GetBackstageElement()?.Id);
    set => UpdateStringField(ref _Id, value);
  }
  private string? _Id;

  /// <summary>
  /// Specifies the qualified identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButton.QualifiedId))]
  public string? QualifiedId
  {
    get => _QualifiedId ??= GetStringProperty(GetBackstageElement()?.QualifiedId);
    set => UpdateStringField(ref _QualifiedId, value);
  }
  private string? _QualifiedId;

  /// <summary>
  /// Specifies an application-defined tag for the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButton.Tag))]
  public string? Tag
  {
    get => _Tag ??= GetStringProperty(GetBackstageElement()?.Tag);
    set => UpdateStringField(ref _Tag, value);
  }
  private string? _Tag;

  /// <summary>
  /// Specifies the identifier of a built-in Office control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButton.IdMso))]
  public string? IdMso
  {
    get => _IdMso ??= GetStringProperty(GetBackstageElement()?.IdMso);
    set => UpdateStringField(ref _IdMso, value);
  }
  private string? _IdMso;

  /// <summary>
  /// Specifies the short screen tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButton.Screentip))]
  public string? Screentip
  {
    get => _Screentip ??= GetStringProperty(GetBackstageElement()?.Screentip);
    set => UpdateStringField(ref _Screentip, value);
  }
  private string? _Screentip;

  /// <summary>
  /// Specifies the callback that returns screentip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButton.GetScreentip))]
  public string? GetScreentip
  {
    get => _GetScreentip ??= GetStringProperty(GetBackstageElement()?.GetScreentip);
    set => UpdateStringField(ref _GetScreentip, value);
  }
  private string? _GetScreentip;

  /// <summary>
  /// Specifies the extended super tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButton.Supertip))]
  public string? Supertip
  {
    get => _Supertip ??= GetStringProperty(GetBackstageElement()?.Supertip);
    set => UpdateStringField(ref _Supertip, value);
  }
  private string? _Supertip;

  /// <summary>
  /// Specifies the callback that returns supertip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButton.GetSupertip))]
  public string? GetSupertip
  {
    get => _GetSupertip ??= GetStringProperty(GetBackstageElement()?.GetSupertip);
    set => UpdateStringField(ref _GetSupertip, value);
  }
  private string? _GetSupertip;

  /// <summary>
  /// Specifies the display label of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButton.Label))]
  public string? Label
  {
    get => _Label ??= GetStringProperty(GetBackstageElement()?.Label);
    set => UpdateStringField(ref _Label, value);
  }
  private string? _Label;

  /// <summary>
  /// Specifies the callback that returns label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButton.GetLabel))]
  public string? GetLabel
  {
    get => _GetLabel ??= GetStringProperty(GetBackstageElement()?.GetLabel);
    set => UpdateStringField(ref _GetLabel, value);
  }
  private string? _GetLabel;

  /// <summary>
  /// Specifies a built-in control after which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButton.InsertAfterMso))]
  public string? InsertAfterMso
  {
    get => _InsertAfterMso ??= GetStringProperty(GetBackstageElement()?.InsertAfterMso);
    set => UpdateStringField(ref _InsertAfterMso, value);
  }
  private string? _InsertAfterMso;

  /// <summary>
  /// Specifies a built-in control before which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButton.InsertBeforeMso))]
  public string? InsertBeforeMso
  {
    get => _InsertBeforeMso ??= GetStringProperty(GetBackstageElement()?.InsertBeforeMso);
    set => UpdateStringField(ref _InsertBeforeMso, value);
  }
  private string? _InsertBeforeMso;

  /// <summary>
  /// Specifies a qualified control identifier after which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButton.InsertAfterQulifiedId))]
  public string? InsertAfterQualifiedId
  {
    get => _InsertAfterQualifiedId ??= GetStringProperty(GetBackstageElement()?.InsertAfterQulifiedId);
    set => UpdateStringField(ref _InsertAfterQualifiedId, value);
  }
  private string? _InsertAfterQualifiedId;

  /// <summary>
  /// Specifies a qualified control identifier before which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButton.InsertBeforeQulifiedId))]
  public string? InsertBeforeQualifiedId
  {
    get => _InsertBeforeQualifiedId ??= GetStringProperty(GetBackstageElement()?.InsertBeforeQulifiedId);
    set => UpdateStringField(ref _InsertBeforeQualifiedId, value);
  }
  private string? _InsertBeforeQualifiedId;

  /// <summary>
  /// Specifies whether the control is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButton.Visible))]
  public bool? Visible
  {
    get => _Visible ??= GetValueProperty<bool>(GetBackstageElement()?.Visible);
    set => UpdateField(ref _Visible, value);
  }
  private bool? _Visible;

  /// <summary>
  /// Specifies the callback that returns visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButton.GetVisible))]
  public string? GetVisible
  {
    get => _GetVisible ??= GetStringProperty(GetBackstageElement()?.GetVisible);
    set => UpdateStringField(ref _GetVisible, value);
  }
  private string? _GetVisible;

  /// <summary>
  /// Specifies the keyboard tip shown for quick access.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButton.Keytip))]
  public string? Keytip
  {
    get => _Keytip ??= GetStringProperty(GetBackstageElement()?.Keytip);
    set => UpdateStringField(ref _Keytip, value);
  }
  private string? _Keytip;

  /// <summary>
  /// Specifies the callback that returns keytip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButton.GetKeytip))]
  public string? GetKeytip
  {
    get => _GetKeytip ??= GetStringProperty(GetBackstageElement()?.GetKeytip);
    set => UpdateStringField(ref _GetKeytip, value);
  }
  private string? _GetKeytip;

  /// <summary>
  /// Specifies whether the label is shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButton.ShowLabel))]
  public bool? ShowLabel
  {
    get => _ShowLabel ??= GetValueProperty<bool>(GetBackstageElement()?.ShowLabel);
    set => UpdateField(ref _ShowLabel, value);
  }
  private bool? _ShowLabel;

  /// <summary>
  /// Specifies the callback that returns show label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButton.GetShowLabel))]
  public string? GetShowLabel
  {
    get => _GetShowLabel ??= GetStringProperty(GetBackstageElement()?.GetShowLabel);
    set => UpdateStringField(ref _GetShowLabel, value);
  }
  private string? _GetShowLabel;

  /// <summary>
  /// Specifies whether the image is shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButton.ShowImage))]
  public bool? ShowImage
  {
    get => _ShowImage ??= GetValueProperty<bool>(GetBackstageElement()?.ShowImage);
    set => UpdateField(ref _ShowImage, value);
  }
  private bool? _ShowImage;

  /// <summary>
  /// Specifies the callback that returns show image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.ToggleButton.GetShowImage))]
  public string? GetShowImage
  {
    get => _GetShowImage ??= GetStringProperty(GetBackstageElement()?.GetShowImage);
    set => UpdateStringField(ref _GetShowImage, value);
  }
  private string? _GetShowImage;
}