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
    get => GetStringProperty(ref _OnAction, GetBackstageElement()?.OnAction);
    set => UpdateStringField(ref _OnAction, value);
  }

  private String? _OnAction;

  /// <summary>
  /// Specifies whether the control is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.Enabled))]
  public Boolean? Enabled
  {
    get => GetValueProperty<bool>(ref _Enabled, GetBackstageElement()?.Enabled);
    set => UpdateField(ref _Enabled, value);
  }

  private Boolean? _Enabled;

  /// <summary>
  /// Specifies the callback that returns whether the control is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.GetEnabled))]
  public String? GetEnabled
  {
    get => GetStringProperty(ref _GetEnabled, GetBackstageElement()?.GetEnabled);
    set => UpdateStringField(ref _GetEnabled, value);
  }

  private String? _GetEnabled;

  /// <summary>
  /// Specifies a custom image resource identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.Image))]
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
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.ImageMso))]
  public String? ImageMso
  {
    get => GetStringProperty(ref _ImageMso, GetBackstageElement()?.ImageMso);
    set => UpdateStringField(ref _ImageMso, value);
  }

  private String? _ImageMso;

  /// <summary>
  /// Specifies the callback that returns the control image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.GetImage))]
  public String? GetImage
  {
    get => GetStringProperty(ref _GetImage, GetBackstageElement()?.GetImage);
    set => UpdateStringField(ref _GetImage, value);
  }

  private String? _GetImage;

  /// <summary>
  /// Specifies whether item images are shown in the dropdown list.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.ShowItemImage))]
  public Boolean? ShowItemImage
  {
    get => GetValueProperty<bool>(ref _ShowItemImage, GetBackstageElement()?.ShowItemImage);
    set => UpdateField(ref _ShowItemImage, value);
  }

  private Boolean? _ShowItemImage;

  /// <summary>
  /// Specifies the callback that returns the number of items.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.GetItemCount))]
  public String? GetItemCount
  {
    get => GetStringProperty(ref _GetItemCount, GetBackstageElement()?.GetItemCount);
    set => UpdateStringField(ref _GetItemCount, value);
  }

  private String? _GetItemCount;

  /// <summary>
  /// Specifies the callback that returns an item label by index.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.GetItemLabel))]
  public String? GetItemLabel
  {
    get => GetStringProperty(ref _GetItemLabel, GetBackstageElement()?.GetItemLabel);
    set => UpdateStringField(ref _GetItemLabel, value);
  }

  private String? _GetItemLabel;

  /// <summary>
  /// Specifies the callback that returns an item screen tip by index.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.GetItemScreentip))]
  public String? GetItemScreentip
  {
    get => GetStringProperty(ref _GetItemScreentip, GetBackstageElement()?.GetItemScreentip);
    set => UpdateStringField(ref _GetItemScreentip, value);
  }

  private String? _GetItemScreentip;

  /// <summary>
  /// Specifies the callback that returns an item super tip by index.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.GetItemSupertip))]
  public String? GetItemSupertip
  {
    get => GetStringProperty(ref _GetItemSupertip, GetBackstageElement()?.GetItemSupertip);
    set => UpdateStringField(ref _GetItemSupertip, value);
  }

  private String? _GetItemSupertip;

  /// <summary>
  /// Specifies the callback that returns an item image by index.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.GetItemImage))]
  public String? GetItemImage
  {
    get => GetStringProperty(ref _GetItemImage, GetBackstageElement()?.GetItemImage);
    set => UpdateStringField(ref _GetItemImage, value);
  }

  private String? _GetItemImage;

  /// <summary>
  /// Specifies the callback that returns an item identifier by index.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.GetItemID))]
  public String? GetItemID
  {
    get => GetStringProperty(ref _GetItemID, GetBackstageElement()?.GetItemID);
    set => UpdateStringField(ref _GetItemID, value);
  }

  private String? _GetItemID;

  /// <summary>
  /// Specifies sample text used to size the dropdown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.SizeString))]
  public String? SizeString
  {
    get => GetStringProperty(ref _SizeString, GetBackstageElement()?.SizeString);
    set => UpdateStringField(ref _SizeString, value);
  }

  private String? _SizeString;

  /// <summary>
  /// Specifies the callback that returns the selected item identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.GetSelectedItemID))]
  public String? GetSelectedItemID
  {
    get => GetStringProperty(ref _GetSelectedItemID, GetBackstageElement()?.GetSelectedItemID);
    set => UpdateStringField(ref _GetSelectedItemID, value);
  }

  private String? _GetSelectedItemID;

  /// <summary>
  /// Specifies the callback that returns the selected item index.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.GetSelectedItemIndex))]
  public String? GetSelectedItemIndex
  {
    get => GetStringProperty(ref _GetSelectedItemIndex, GetBackstageElement()?.GetSelectedItemIndex);
    set => UpdateStringField(ref _GetSelectedItemIndex, value);
  }

  private String? _GetSelectedItemIndex;

  /// <summary>
  /// Specifies whether item labels are shown in the dropdown list.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.ShowItemLabel))]
  public Boolean? ShowItemLabel
  {
    get => GetValueProperty<bool>(ref _ShowItemLabel, GetBackstageElement()?.ShowItemLabel);
    set => UpdateField(ref _ShowItemLabel, value);
  }

  private Boolean? _ShowItemLabel;

  /// <summary>
  /// Specifies the unique identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.Id))]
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
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.QualifiedId))]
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
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.Tag))]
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
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.IdMso))]
  public String? IdMso
  {
    get => GetStringProperty(ref _IdMso, GetBackstageElement()?.IdMso);
    set => UpdateStringField(ref _IdMso, value);
  }

  private String? _IdMso;

  /// <summary>
  /// Specifies the short screen tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.Screentip))]
  public String? Screentip
  {
    get => GetStringProperty(ref _Screentip, GetBackstageElement()?.Screentip);
    set => UpdateStringField(ref _Screentip, value);
  }

  private String? _Screentip;

  /// <summary>
  /// Specifies the callback that returns screen tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.GetScreentip))]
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
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.Supertip))]
  public String? Supertip
  {
    get => GetStringProperty(ref _Supertip, GetBackstageElement()?.Supertip);
    set => UpdateStringField(ref _Supertip, value);
  }

  private String? _Supertip;

  /// <summary>
  /// Specifies the callback that returns super tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.GetSupertip))]
  public String? GetSupertip
  {
    get => GetStringProperty(ref _GetSupertip, GetBackstageElement()?.GetSupertip);
    set => UpdateStringField(ref _GetSupertip, value);
  }

  private String? _GetSupertip;

  /// <summary>
  /// Specifies the display label of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.Label))]
  public String? Label
  {
    get => GetStringProperty(ref _Label, GetBackstageElement()?.Label);
    set => UpdateStringField(ref _Label, value);
  }

  private String? _Label;

  /// <summary>
  /// Specifies the callback that returns the control label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.GetLabel))]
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
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.InsertAfterMso))]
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
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.InsertBeforeMso))]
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
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.InsertAfterQulifiedId))]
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
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.InsertBeforeQulifiedId))]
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
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.Visible))]
  public Boolean? Visible
  {
    get => GetValueProperty<bool>(ref _Visible, GetBackstageElement()?.Visible);
    set => UpdateField(ref _Visible, value);
  }

  private Boolean? _Visible;

  /// <summary>
  /// Specifies the callback that returns whether the control is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.GetVisible))]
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
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.Keytip))]
  public String? Keytip
  {
    get => GetStringProperty(ref _Keytip, GetBackstageElement()?.Keytip);
    set => UpdateStringField(ref _Keytip, value);
  }

  private String? _Keytip;

  /// <summary>
  /// Specifies the callback that returns the keyboard tip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.GetKeytip))]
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
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.ShowLabel))]
  public Boolean? ShowLabel
  {
    get => GetValueProperty<bool>(ref _ShowLabel, GetBackstageElement()?.ShowLabel);
    set => UpdateField(ref _ShowLabel, value);
  }

  private Boolean? _ShowLabel;

  /// <summary>
  /// Specifies the callback that returns whether the label is shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.GetShowLabel))]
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
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.ShowImage))]
  public Boolean? ShowImage
  {
    get => GetValueProperty<bool>(ref _ShowImage, GetBackstageElement()?.ShowImage);
    set => UpdateField(ref _ShowImage, value);
  }

  private Boolean? _ShowImage;

  /// <summary>
  /// Specifies the callback that returns whether the image is shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.DropDownRegular.GetShowImage))]
  public String? GetShowImage
  {
    get => GetStringProperty(ref _GetShowImage, GetBackstageElement()?.GetShowImage);
    set => UpdateStringField(ref _GetShowImage, value);
  }

  private String? _GetShowImage;
}