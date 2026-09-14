namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the Gallery Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:gallery.</para>
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.CustomUI.ButtonRegular</description></item>
/// <item><description>DocumentModel.CustomUI.Item</description></item>
/// </list>
/// </remarks>
/// <remark>
/// <para>The following table lists the possible child types:</para>
/// <list type="bullet">
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.ButtonRegular"/> <c>&lt;mso14:button&gt;</c></description></item>
///   <item><description><see cref="T:DocumentFormat.OpenXml.Office2010.CustomUI.Item"/> <c>&lt;mso14:item&gt;</c></description></item>
/// </list>
/// </remark>
[OpenXmlType(typeof(DXO10CUI.Gallery))]
[DataContract]
[XmlRoot("Gallery", Namespace = "DocumentModel.CustomUI")]
[ChildOf(typeof(Box))]
[ChildOf(typeof(Group))]
public partial class Gallery: ModelElement<DXO10CUI.Gallery>
{
  /// <summary>
  /// Specifies the size mode of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.Size))]
  public Size? Size
  {
    get => GetProperty<Size>(ref _Size, GetBackstageObject()?.Size);
    set => SetProperty(ref _Size, value);
  }
  private Size? _Size;

  /// <summary>
  /// Specifies the callback that returns size.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetSize))]
  public String? GetSize
  {
    get => GetProperty(ref _GetSize, GetBackstageObject()?.GetSize);
    set => SetProperty(ref _GetSize, value);
  }
  private String? _GetSize;

  /// <summary>
  /// Specifies descriptive text associated with the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.Description))]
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
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetDescription))]
  public String? GetDescription
  {
    get => GetProperty(ref _GetDescription, GetBackstageObject()?.GetDescription);
    set => SetProperty(ref _GetDescription, value);
  }
  private String? _GetDescription;

  /// <summary>
  /// Specifies whether content is refreshed when the list is opened.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.InvalidateContentOnDrop))]
  public Boolean? InvalidateContentOnDrop
  {
    get => GetProperty<bool>(ref _InvalidateContentOnDrop, GetBackstageObject()?.InvalidateContentOnDrop);
    set => SetProperty(ref _InvalidateContentOnDrop, value);
  }
  private Boolean? _InvalidateContentOnDrop;

  /// <summary>
  /// Specifies the number of columns.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.Columns))]
  public int? Columns
  {
    get => GetProperty<int>(ref _Columns, GetBackstageObject()?.Columns);
    set => SetProperty(ref _Columns, value);
  }
  private int? _Columns;

  /// <summary>
  /// Specifies the number of rows.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.Rows))]
  public int? Rows
  {
    get => GetProperty<int>(ref _Rows, GetBackstageObject()?.Rows);
    set => SetProperty(ref _Rows, value);
  }
  private int? _Rows;

  /// <summary>
  /// Specifies the width of each item.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.ItemWidth))]
  public int? ItemWidth
  {
    get => GetProperty<int>(ref _ItemWidth, GetBackstageObject()?.ItemWidth);
    set => SetProperty(ref _ItemWidth, value);
  }
  private int? _ItemWidth;

  /// <summary>
  /// Specifies the height of each item.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.ItemHeight))]
  public int? ItemHeight
  {
    get => GetProperty<int>(ref _ItemHeight, GetBackstageObject()?.ItemHeight);
    set => SetProperty(ref _ItemHeight, value);
  }
  private int? _ItemHeight;

  /// <summary>
  /// Specifies the callback that returns item width.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetItemWidth))]
  public String? GetItemWidth
  {
    get => GetProperty(ref _GetItemWidth, GetBackstageObject()?.GetItemWidth);
    set => SetProperty(ref _GetItemWidth, value);
  }
  private String? _GetItemWidth;

  /// <summary>
  /// Specifies the callback that returns item height.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetItemHeight))]
  public String? GetItemHeight
  {
    get => GetProperty(ref _GetItemHeight, GetBackstageObject()?.GetItemHeight);
    set => SetProperty(ref _GetItemHeight, value);
  }
  private String? _GetItemHeight;

  /// <summary>
  /// Specifies whether item labels are shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.ShowItemLabel))]
  public Boolean? ShowItemLabel
  {
    get => GetProperty<bool>(ref _ShowItemLabel, GetBackstageObject()?.ShowItemLabel);
    set => SetProperty(ref _ShowItemLabel, value);
  }
  private Boolean? _ShowItemLabel;

  /// <summary>
  /// Specifies whether the control is shown in the ribbon.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.ShowInRibbon))]
  public GalleryShowInRibbon? ShowInRibbon
  {
    get => GetProperty<GalleryShowInRibbon>(ref _ShowInRibbon, GetBackstageObject()?.ShowInRibbon);
    set => SetProperty(ref _ShowInRibbon, value);
  }
  private GalleryShowInRibbon? _ShowInRibbon;

  /// <summary>
  /// Specifies the callback invoked when action occurs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.OnAction))]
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
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.Enabled))]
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
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetEnabled))]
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
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.Image))]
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
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.ImageMso))]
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
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetImage))]
  public String? GetImage
  {
    get => GetProperty(ref _GetImage, GetBackstageObject()?.GetImage);
    set => SetProperty(ref _GetImage, value);
  }
  private String? _GetImage;

  /// <summary>
  /// Specifies whether item images are shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.ShowItemImage))]
  public Boolean? ShowItemImage
  {
    get => GetProperty<bool>(ref _ShowItemImage, GetBackstageObject()?.ShowItemImage);
    set => SetProperty(ref _ShowItemImage, value);
  }
  private Boolean? _ShowItemImage;

  /// <summary>
  /// Specifies the callback that returns item count.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetItemCount))]
  public String? GetItemCount
  {
    get => GetProperty(ref _GetItemCount, GetBackstageObject()?.GetItemCount);
    set => SetProperty(ref _GetItemCount, value);
  }
  private String? _GetItemCount;

  /// <summary>
  /// Specifies the callback that returns item label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetItemLabel))]
  public String? GetItemLabel
  {
    get => GetProperty(ref _GetItemLabel, GetBackstageObject()?.GetItemLabel);
    set => SetProperty(ref _GetItemLabel, value);
  }
  private String? _GetItemLabel;

  /// <summary>
  /// Specifies the callback that returns item screentip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetItemScreentip))]
  public String? GetItemScreentip
  {
    get => GetProperty(ref _GetItemScreentip, GetBackstageObject()?.GetItemScreentip);
    set => SetProperty(ref _GetItemScreentip, value);
  }
  private String? _GetItemScreentip;

  /// <summary>
  /// Specifies the callback that returns item supertip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetItemSupertip))]
  public String? GetItemSupertip
  {
    get => GetProperty(ref _GetItemSupertip, GetBackstageObject()?.GetItemSupertip);
    set => SetProperty(ref _GetItemSupertip, value);
  }
  private String? _GetItemSupertip;

  /// <summary>
  /// Specifies the callback that returns item image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetItemImage))]
  public String? GetItemImage
  {
    get => GetProperty(ref _GetItemImage, GetBackstageObject()?.GetItemImage);
    set => SetProperty(ref _GetItemImage, value);
  }
  private String? _GetItemImage;

  /// <summary>
  /// Specifies the callback that returns item id.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetItemID))]
  public String? GetItemID
  {
    get => GetProperty(ref _GetItemID, GetBackstageObject()?.GetItemID);
    set => SetProperty(ref _GetItemID, value);
  }
  private String? _GetItemID;

  /// <summary>
  /// Specifies sample text used to size the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.SizeString))]
  public String? SizeString
  {
    get => GetProperty(ref _SizeString, GetBackstageObject()?.SizeString);
    set => SetProperty(ref _SizeString, value);
  }
  private String? _SizeString;

  /// <summary>
  /// Specifies the callback that returns selected item id.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetSelectedItemID))]
  public String? GetSelectedItemID
  {
    get => GetProperty(ref _GetSelectedItemID, GetBackstageObject()?.GetSelectedItemID);
    set => SetProperty(ref _GetSelectedItemID, value);
  }
  private String? _GetSelectedItemID;

  /// <summary>
  /// Specifies the callback that returns selected item index.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetSelectedItemIndex))]
  public String? GetSelectedItemIndex
  {
    get => GetProperty(ref _GetSelectedItemIndex, GetBackstageObject()?.GetSelectedItemIndex);
    set => SetProperty(ref _GetSelectedItemIndex, value);
  }
  private String? _GetSelectedItemIndex;

  /// <summary>
  /// Specifies the unique identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.Id))]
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
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.QualifiedId))]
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
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.Tag))]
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
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.IdMso))]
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
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.Screentip))]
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
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetScreentip))]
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
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.Supertip))]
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
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetSupertip))]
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
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.Label))]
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
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetLabel))]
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
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.InsertAfterMso))]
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
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.InsertBeforeMso))]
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
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.InsertAfterQulifiedId))]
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
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.InsertBeforeQulifiedId))]
  public String? InsertBeforeQualifiedId
  {
    get => GetProperty(ref _InsertBeforeQualifiedId, GetBackstageObject()?.InsertBeforeQulifiedId);
    set => SetProperty(ref _InsertBeforeQualifiedId, value);
  }
  private String? _InsertBeforeQualifiedId;

  /// <summary>
  /// Specifies whether the control is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.Visible))]
  public Boolean? Visible
  {
    get => GetProperty<bool>(ref _Visible, GetBackstageObject()?.Visible);
    set => SetProperty(ref _Visible, value);
  }
  private Boolean? _Visible;

  /// <summary>
  /// Specifies the callback that returns visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetVisible))]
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
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.Keytip))]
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
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetKeytip))]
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
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.ShowLabel))]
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
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetShowLabel))]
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
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.ShowImage))]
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
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetShowImage))]
  public String? GetShowImage
  {
    get => GetProperty(ref _GetShowImage, GetBackstageObject()?.GetShowImage);
    set => SetProperty(ref _GetShowImage, value);
  }
  private String? _GetShowImage;
}
