namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the DropDown Class.</para>
/// <para>This class is available in Office 2007 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso:dropDown.</para>
/// </summary>
/// <remarks>
/// <para>The following table lists the possible child types:</para>
/// <list type="bullet">
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office.CustomUI.UnsizedButton" /> <c>&lt;mso:button&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office.CustomUI.Item" /> <c>&lt;mso:item&gt;</c></description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXOCUI.DropDown))]
[DataContract]
[XmlRoot("DropDown", Namespace = "DocumentModel.CustomUI")]
public partial class DropDown: ModelElement<DXOCUI.DropDown>
{
  /// <summary>
  /// Specifies the callback invoked when the control action occurs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.DropDown.OnAction))]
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
  [OpenXmlProperty(nameof(DXOCUI.DropDown.Enabled))]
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
  [OpenXmlProperty(nameof(DXOCUI.DropDown.GetEnabled))]
  public String? GetEnabled
  {
    get => GetProperty(ref _GetEnabled, GetBackstageObject()?.GetEnabled);
    set => SetProperty(ref _GetEnabled, value);
  }
  private String? _GetEnabled;

  /// <summary>
  /// Specifies a custom image resource identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.DropDown.Image))]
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
  [OpenXmlProperty(nameof(DXOCUI.DropDown.ImageMso))]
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
  [OpenXmlProperty(nameof(DXOCUI.DropDown.GetImage))]
  public String? GetImage
  {
    get => GetProperty(ref _GetImage, GetBackstageObject()?.GetImage);
    set => SetProperty(ref _GetImage, value);
  }
  private String? _GetImage;

  /// <summary>
  /// Specifies whether item images are shown in the dropdown list.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.DropDown.ShowItemImage))]
  public Boolean? ShowItemImage
  {
    get => GetProperty<bool>(ref _ShowItemImage, GetBackstageObject()?.ShowItemImage);
    set => SetProperty(ref _ShowItemImage, value);
  }
  private Boolean? _ShowItemImage;

  /// <summary>
  /// Specifies the callback that returns the number of items.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.DropDown.GetItemCount))]
  public String? GetItemCount
  {
    get => GetProperty(ref _GetItemCount, GetBackstageObject()?.GetItemCount);
    set => SetProperty(ref _GetItemCount, value);
  }
  private String? _GetItemCount;

  /// <summary>
  /// Specifies the callback that returns an item label by index.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.DropDown.GetItemLabel))]
  public String? GetItemLabel
  {
    get => GetProperty(ref _GetItemLabel, GetBackstageObject()?.GetItemLabel);
    set => SetProperty(ref _GetItemLabel, value);
  }
  private String? _GetItemLabel;

  /// <summary>
  /// Specifies the callback that returns an item screen tip by index.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.DropDown.GetItemScreentip))]
  public String? GetItemScreentip
  {
    get => GetProperty(ref _GetItemScreentip, GetBackstageObject()?.GetItemScreentip);
    set => SetProperty(ref _GetItemScreentip, value);
  }
  private String? _GetItemScreentip;

  /// <summary>
  /// Specifies the callback that returns an item super tip by index.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.DropDown.GetItemSupertip))]
  public String? GetItemSupertip
  {
    get => GetProperty(ref _GetItemSupertip, GetBackstageObject()?.GetItemSupertip);
    set => SetProperty(ref _GetItemSupertip, value);
  }
  private String? _GetItemSupertip;

  /// <summary>
  /// Specifies the callback that returns an item image by index.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.DropDown.GetItemImage))]
  public String? GetItemImage
  {
    get => GetProperty(ref _GetItemImage, GetBackstageObject()?.GetItemImage);
    set => SetProperty(ref _GetItemImage, value);
  }
  private String? _GetItemImage;

  /// <summary>
  /// Specifies the callback that returns an item identifier by index.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.DropDown.GetItemID))]
  public String? GetItemID
  {
    get => GetProperty(ref _GetItemID, GetBackstageObject()?.GetItemID);
    set => SetProperty(ref _GetItemID, value);
  }
  private String? _GetItemID;

  /// <summary>
  /// Specifies sample text used to size the dropdown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.DropDown.SizeString))]
  public String? SizeString
  {
    get => GetProperty(ref _SizeString, GetBackstageObject()?.SizeString);
    set => SetProperty(ref _SizeString, value);
  }
  private String? _SizeString;

  /// <summary>
  /// Specifies the callback that returns the selected item identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.DropDown.GetSelectedItemID))]
  public String? GetSelectedItemID
  {
    get => GetProperty(ref _GetSelectedItemID, GetBackstageObject()?.GetSelectedItemID);
    set => SetProperty(ref _GetSelectedItemID, value);
  }
  private String? _GetSelectedItemID;

  /// <summary>
  /// Specifies the callback that returns the selected item index.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.DropDown.GetSelectedItemIndex))]
  public String? GetSelectedItemIndex
  {
    get => GetProperty(ref _GetSelectedItemIndex, GetBackstageObject()?.GetSelectedItemIndex);
    set => SetProperty(ref _GetSelectedItemIndex, value);
  }
  private String? _GetSelectedItemIndex;

  /// <summary>
  /// Specifies whether item labels are shown in the dropdown list.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.DropDown.ShowItemLabel))]
  public Boolean? ShowItemLabel
  {
    get => GetProperty<bool>(ref _ShowItemLabel, GetBackstageObject()?.ShowItemLabel);
    set => SetProperty(ref _ShowItemLabel, value);
  }
  private Boolean? _ShowItemLabel;

  /// <summary>
  /// Specifies the unique identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.DropDown.Id))]
  public String? Id
  {
    get => GetProperty(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private String? _Id;


  /// <summary>
  /// Specifies an application-defined tag for the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.DropDown.Tag))]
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
  [OpenXmlProperty(nameof(DXOCUI.DropDown.IdMso))]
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
  [OpenXmlProperty(nameof(DXOCUI.DropDown.Screentip))]
  public String? Screentip
  {
    get => GetProperty(ref _Screentip, GetBackstageObject()?.Screentip);
    set => SetProperty(ref _Screentip, value);
  }
  private String? _Screentip;

  /// <summary>
  /// Specifies the callback that returns screen tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.DropDown.GetScreentip))]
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
  [OpenXmlProperty(nameof(DXOCUI.DropDown.Supertip))]
  public String? Supertip
  {
    get => GetProperty(ref _Supertip, GetBackstageObject()?.Supertip);
    set => SetProperty(ref _Supertip, value);
  }
  private String? _Supertip;

  /// <summary>
  /// Specifies the callback that returns super tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.DropDown.GetSupertip))]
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
  [OpenXmlProperty(nameof(DXOCUI.DropDown.Label))]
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
  [OpenXmlProperty(nameof(DXOCUI.DropDown.GetLabel))]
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
  [OpenXmlProperty(nameof(DXOCUI.DropDown.InsertAfterMso))]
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
  [OpenXmlProperty(nameof(DXOCUI.DropDown.InsertBeforeMso))]
  public String? InsertBeforeMso
  {
    get => GetProperty(ref _InsertBeforeMso, GetBackstageObject()?.InsertBeforeMso);
    set => SetProperty(ref _InsertBeforeMso, value);
  }
  private String? _InsertBeforeMso;

  /// <summary>
  /// Specifies whether the control is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.DropDown.Visible))]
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
  [OpenXmlProperty(nameof(DXOCUI.DropDown.GetVisible))]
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
  [OpenXmlProperty(nameof(DXOCUI.DropDown.Keytip))]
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
  [OpenXmlProperty(nameof(DXOCUI.DropDown.GetKeytip))]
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
  [OpenXmlProperty(nameof(DXOCUI.DropDown.ShowLabel))]
  public Boolean? ShowLabel
  {
    get => GetProperty<bool>(ref _ShowLabel, GetBackstageObject()?.ShowLabel);
    set => SetProperty(ref _ShowLabel, value);
  }
  private Boolean? _ShowLabel;

  /// <summary>
  /// Specifies the callback that returns whether the label is shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.DropDown.GetShowLabel))]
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
  [OpenXmlProperty(nameof(DXOCUI.DropDown.ShowImage))]
  public Boolean? ShowImage
  {
    get => GetProperty<bool>(ref _ShowImage, GetBackstageObject()?.ShowImage);
    set => SetProperty(ref _ShowImage, value);
  }
  private Boolean? _ShowImage;

  /// <summary>
  /// Specifies the callback that returns whether the image is shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOCUI.DropDown.GetShowImage))]
  public String? GetShowImage
  {
    get => GetProperty(ref _GetShowImage, GetBackstageObject()?.GetShowImage);
    set => SetProperty(ref _GetShowImage, value);
  }
  private String? _GetShowImage;
}