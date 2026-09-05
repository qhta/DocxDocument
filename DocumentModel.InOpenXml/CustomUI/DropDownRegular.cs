namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the DropDownRegular Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:dropDown.</para>
/// </summary>
/// <remark>
/// <para>The following table lists the possible child types:</para>
/// <list type="bullet">
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.ButtonRegular"/> <c>&lt;mso14:button&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.Item"/> <c>&lt;mso14:item&gt;</c></description></item>
/// </list>
/// </remark>
[OpenXmlType(typeof(DXO10CUI.DropDownRegular))]
[DataContract]
[XmlRoot("DropDownRegular", Namespace = "DocumentModel.CustomUI")]
public partial class DropDownRegular: ModelElement<DXO10CUI.DropDownRegular>
{
  /// <summary>
  /// Specifies the callback invoked when the control action occurs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.OnAction))]
  public String? OnAction
  {
    get => _OnAction ??= GetStringProperty(GetBackstageElement()?.OnAction);
    set => UpdateStringField(ref _OnAction, value, nameof(OnAction));
  }

  private String? _OnAction;

  /// <summary>
  /// Specifies whether the control is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.Enabled))]
  public Boolean? Enabled
  {
    get => _Enabled ??= GetValueProperty<bool>(GetBackstageElement()?.Enabled);
    set => UpdateField(ref _Enabled, value, nameof(Enabled));
  }

  private Boolean? _Enabled;

  /// <summary>
  /// Specifies the callback that returns whether the control is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.GetEnabled))]
  public String? GetEnabled
  {
    get => _GetEnabled ??= GetStringProperty(GetBackstageElement()?.GetEnabled);
    set => UpdateStringField(ref _GetEnabled, value, nameof(GetEnabled));
  }

  private String? _GetEnabled;

  /// <summary>
  /// Specifies a custom image resource identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.Image))]
  public String? Image
  {
    get => _Image ??= GetStringProperty(GetBackstageElement()?.Image);
    set => UpdateStringField(ref _Image, value, nameof(Image));
  }

  private String? _Image;

  /// <summary>
  /// Specifies the built-in Office image identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.ImageMso))]
  public String? ImageMso
  {
    get => _ImageMso ??= GetStringProperty(GetBackstageElement()?.ImageMso);
    set => UpdateStringField(ref _ImageMso, value, nameof(ImageMso));
  }

  private String? _ImageMso;

  /// <summary>
  /// Specifies the callback that returns the control image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.GetImage))]
  public String? GetImage
  {
    get => _GetImage ??= GetStringProperty(GetBackstageElement()?.GetImage);
    set => UpdateStringField(ref _GetImage, value, nameof(GetImage));
  }

  private String? _GetImage;

  /// <summary>
  /// Specifies whether item images are shown in the dropdown list.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.ShowItemImage))]
  public Boolean? ShowItemImage
  {
    get => _ShowItemImage ??= GetValueProperty<bool>(GetBackstageElement()?.ShowItemImage);
    set => UpdateField(ref _ShowItemImage, value, nameof(ShowItemImage));
  }

  private Boolean? _ShowItemImage;

  /// <summary>
  /// Specifies the callback that returns the number of items.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.GetItemCount))]
  public String? GetItemCount
  {
    get => _GetItemCount ??= GetStringProperty(GetBackstageElement()?.GetItemCount);
    set => UpdateStringField(ref _GetItemCount, value, nameof(GetItemCount));
  }

  private String? _GetItemCount;

  /// <summary>
  /// Specifies the callback that returns an item label by index.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.GetItemLabel))]
  public String? GetItemLabel
  {
    get => _GetItemLabel ??= GetStringProperty(GetBackstageElement()?.GetItemLabel);
    set => UpdateStringField(ref _GetItemLabel, value, nameof(GetItemLabel));
  }

  private String? _GetItemLabel;

  /// <summary>
  /// Specifies the callback that returns an item screen tip by index.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.GetItemScreentip))]
  public String? GetItemScreentip
  {
    get => _GetItemScreentip ??= GetStringProperty(GetBackstageElement()?.GetItemScreentip);
    set => UpdateStringField(ref _GetItemScreentip, value, nameof(GetItemScreentip));
  }

  private String? _GetItemScreentip;

  /// <summary>
  /// Specifies the callback that returns an item super tip by index.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.GetItemSupertip))]
  public String? GetItemSupertip
  {
    get => _GetItemSupertip ??= GetStringProperty(GetBackstageElement()?.GetItemSupertip);
    set => UpdateStringField(ref _GetItemSupertip, value, nameof(GetItemSupertip));
  }

  private String? _GetItemSupertip;

  /// <summary>
  /// Specifies the callback that returns an item image by index.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.GetItemImage))]
  public String? GetItemImage
  {
    get => _GetItemImage ??= GetStringProperty(GetBackstageElement()?.GetItemImage);
    set => UpdateStringField(ref _GetItemImage, value, nameof(GetItemImage));
  }

  private String? _GetItemImage;

  /// <summary>
  /// Specifies the callback that returns an item identifier by index.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.GetItemID))]
  public String? GetItemID
  {
    get => _GetItemID ??= GetStringProperty(GetBackstageElement()?.GetItemID);
    set => UpdateStringField(ref _GetItemID, value, nameof(GetItemID));
  }

  private String? _GetItemID;

  /// <summary>
  /// Specifies sample text used to size the dropdown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.SizeString))]
  public String? SizeString
  {
    get => _SizeString ??= GetStringProperty(GetBackstageElement()?.SizeString);
    set => UpdateStringField(ref _SizeString, value, nameof(SizeString));
  }

  private String? _SizeString;

  /// <summary>
  /// Specifies the callback that returns the selected item identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.GetSelectedItemID))]
  public String? GetSelectedItemID
  {
    get => _GetSelectedItemID ??= GetStringProperty(GetBackstageElement()?.GetSelectedItemID);
    set => UpdateStringField(ref _GetSelectedItemID, value, nameof(GetSelectedItemID));
  }

  private String? _GetSelectedItemID;

  /// <summary>
  /// Specifies the callback that returns the selected item index.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.GetSelectedItemIndex))]
  public String? GetSelectedItemIndex
  {
    get => _GetSelectedItemIndex ??= GetStringProperty(GetBackstageElement()?.GetSelectedItemIndex);
    set => UpdateStringField(ref _GetSelectedItemIndex, value, nameof(GetSelectedItemIndex));
  }

  private String? _GetSelectedItemIndex;

  /// <summary>
  /// Specifies whether item labels are shown in the dropdown list.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.ShowItemLabel))]
  public Boolean? ShowItemLabel
  {
    get => _ShowItemLabel ??= GetValueProperty<bool>(GetBackstageElement()?.ShowItemLabel);
    set => UpdateField(ref _ShowItemLabel, value, nameof(ShowItemLabel));
  }

  private Boolean? _ShowItemLabel;

  /// <summary>
  /// Specifies the unique identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.Id))]
  public String? Id
  {
    get => _Id ??= GetStringProperty(GetBackstageElement()?.Id);
    set => UpdateStringField(ref _Id, value, nameof(Id));
  }

  private String? _Id;

  /// <summary>
  /// Specifies the qualified identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.QualifiedId))]
  public String? QualifiedId
  {
    get => _QualifiedId ??= GetStringProperty(GetBackstageElement()?.QualifiedId);
    set => UpdateStringField(ref _QualifiedId, value, nameof(QualifiedId));
  }

  private String? _QualifiedId;

  /// <summary>
  /// Specifies an application-defined tag for the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.Tag))]
  public String? Tag
  {
    get => _Tag ??= GetStringProperty(GetBackstageElement()?.Tag);
    set => UpdateStringField(ref _Tag, value, nameof(Tag));
  }

  private String? _Tag;

  /// <summary>
  /// Specifies the identifier of a built-in Office control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.IdMso))]
  public String? IdMso
  {
    get => _IdMso ??= GetStringProperty(GetBackstageElement()?.IdMso);
    set => UpdateStringField(ref _IdMso, value, nameof(IdMso));
  }

  private String? _IdMso;

  /// <summary>
  /// Specifies the short screen tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.Screentip))]
  public String? Screentip
  {
    get => _Screentip ??= GetStringProperty(GetBackstageElement()?.Screentip);
    set => UpdateStringField(ref _Screentip, value, nameof(Screentip));
  }

  private String? _Screentip;

  /// <summary>
  /// Specifies the callback that returns screen tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.GetScreentip))]
  public String? GetScreentip
  {
    get => _GetScreentip ??= GetStringProperty(GetBackstageElement()?.GetScreentip);
    set => UpdateStringField(ref _GetScreentip, value, nameof(GetScreentip));
  }

  private String? _GetScreentip;

  /// <summary>
  /// Specifies the extended super tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.Supertip))]
  public String? Supertip
  {
    get => _Supertip ??= GetStringProperty(GetBackstageElement()?.Supertip);
    set => UpdateStringField(ref _Supertip, value, nameof(Supertip));
  }

  private String? _Supertip;

  /// <summary>
  /// Specifies the callback that returns super tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.GetSupertip))]
  public String? GetSupertip
  {
    get => _GetSupertip ??= GetStringProperty(GetBackstageElement()?.GetSupertip);
    set => UpdateStringField(ref _GetSupertip, value, nameof(GetSupertip));
  }

  private String? _GetSupertip;

  /// <summary>
  /// Specifies the display label of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.Label))]
  public String? Label
  {
    get => _Label ??= GetStringProperty(GetBackstageElement()?.Label);
    set => UpdateStringField(ref _Label, value, nameof(Label));
  }

  private String? _Label;

  /// <summary>
  /// Specifies the callback that returns the control label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.GetLabel))]
  public String? GetLabel
  {
    get => _GetLabel ??= GetStringProperty(GetBackstageElement()?.GetLabel);
    set => UpdateStringField(ref _GetLabel, value, nameof(GetLabel));
  }

  private String? _GetLabel;

  /// <summary>
  /// Specifies a built-in control after which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.InsertAfterMso))]
  public String? InsertAfterMso
  {
    get => _InsertAfterMso ??= GetStringProperty(GetBackstageElement()?.InsertAfterMso);
    set => UpdateStringField(ref _InsertAfterMso, value, nameof(InsertAfterMso));
  }

  private String? _InsertAfterMso;

  /// <summary>
  /// Specifies a built-in control before which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.InsertBeforeMso))]
  public String? InsertBeforeMso
  {
    get => _InsertBeforeMso ??= GetStringProperty(GetBackstageElement()?.InsertBeforeMso);
    set => UpdateStringField(ref _InsertBeforeMso, value, nameof(InsertBeforeMso));
  }

  private String? _InsertBeforeMso;

  /// <summary>
  /// Specifies a qualified control identifier after which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.InsertAfterQulifiedId))]
  public String? InsertAfterQualifiedId
  {
    get => _InsertAfterQualifiedId ??= GetStringProperty(GetBackstageElement()?.InsertAfterQulifiedId);
    set => UpdateStringField(ref _InsertAfterQualifiedId, value, nameof(InsertAfterQualifiedId));
  }

  private String? _InsertAfterQualifiedId;

  /// <summary>
  /// Specifies a qualified control identifier before which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.InsertBeforeQulifiedId))]
  public String? InsertBeforeQualifiedId
  {
    get => _InsertBeforeQualifiedId ??= GetStringProperty(GetBackstageElement()?.InsertBeforeQulifiedId);
    set => UpdateStringField(ref _InsertBeforeQualifiedId, value, nameof(InsertBeforeQualifiedId));
  }

  private String? _InsertBeforeQualifiedId;

  /// <summary>
  /// Specifies whether the control is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.Visible))]
  public Boolean? Visible
  {
    get => _Visible ??= GetValueProperty<bool>(GetBackstageElement()?.Visible);
    set => UpdateField(ref _Visible, value, nameof(Visible));
  }

  private Boolean? _Visible;

  /// <summary>
  /// Specifies the callback that returns whether the control is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.GetVisible))]
  public String? GetVisible
  {
    get => _GetVisible ??= GetStringProperty(GetBackstageElement()?.GetVisible);
    set => UpdateStringField(ref _GetVisible, value, nameof(GetVisible));
  }

  private String? _GetVisible;

  /// <summary>
  /// Specifies the keyboard tip shown for quick access.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.Keytip))]
  public String? Keytip
  {
    get => _Keytip ??= GetStringProperty(GetBackstageElement()?.Keytip);
    set => UpdateStringField(ref _Keytip, value, nameof(Keytip));
  }

  private String? _Keytip;

  /// <summary>
  /// Specifies the callback that returns the keyboard tip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.GetKeytip))]
  public String? GetKeytip
  {
    get => _GetKeytip ??= GetStringProperty(GetBackstageElement()?.GetKeytip);
    set => UpdateStringField(ref _GetKeytip, value, nameof(GetKeytip));
  }

  private String? _GetKeytip;

  /// <summary>
  /// Specifies whether the label is shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.ShowLabel))]
  public Boolean? ShowLabel
  {
    get => _ShowLabel ??= GetValueProperty<bool>(GetBackstageElement()?.ShowLabel);
    set => UpdateField(ref _ShowLabel, value, nameof(ShowLabel));
  }

  private Boolean? _ShowLabel;

  /// <summary>
  /// Specifies the callback that returns whether the label is shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.GetShowLabel))]
  public String? GetShowLabel
  {
    get => _GetShowLabel ??= GetStringProperty(GetBackstageElement()?.GetShowLabel);
    set => UpdateStringField(ref _GetShowLabel, value, nameof(GetShowLabel));
  }

  private String? _GetShowLabel;

  /// <summary>
  /// Specifies whether the image is shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.ShowImage))]
  public Boolean? ShowImage
  {
    get => _ShowImage ??= GetValueProperty<bool>(GetBackstageElement()?.ShowImage);
    set => UpdateField(ref _ShowImage, value, nameof(ShowImage));
  }

  private Boolean? _ShowImage;

  /// <summary>
  /// Specifies the callback that returns whether the image is shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.GetShowImage))]
  public String? GetShowImage
  {
    get => _GetShowImage ??= GetStringProperty(GetBackstageElement()?.GetShowImage);
    set => UpdateStringField(ref _GetShowImage, value, nameof(GetShowImage));
  }

  private String? _GetShowImage;
}