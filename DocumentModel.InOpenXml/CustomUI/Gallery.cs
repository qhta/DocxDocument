namespace DocumentModel.CustomUI;

/// <summary>
/// <para>Defines the Gallery Class.</para>
/// <para>This class is available in Office 2010 and above.</para>
/// <para>When the object is serialized out as xml, it's qualified name is mso14:gallery.</para>
/// </summary>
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
public partial class Gallery: ModelElement<DXO10CUI.Gallery>
{
  /// <summary>
  /// Specifies the size mode of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.Size))]
  public Size? Size
  {
    get => _Size ??= (Size?)GetProperty<Size?>(GetBackstageElement()?.Size);
    set => UpdateField(ref _Size, value, nameof(Size));
  }
  private Size? _Size;

  /// <summary>
  /// Specifies the callback that returns size.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetSize))]
  public String? GetSize
  {
    get => _GetSize ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetSize);
    set => UpdateField(ref _GetSize, value, nameof(GetSize));
  }
  private String? _GetSize;

  /// <summary>
  /// Specifies descriptive text associated with the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.Description))]
  public String? Description
  {
    get => _Description ??= (String?)GetProperty<String?>(GetBackstageElement()?.Description);
    set => UpdateField(ref _Description, value, nameof(Description));
  }
  private String? _Description;

  /// <summary>
  /// Specifies the callback that returns description.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetDescription))]
  public String? GetDescription
  {
    get => _GetDescription ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetDescription);
    set => UpdateField(ref _GetDescription, value, nameof(GetDescription));
  }
  private String? _GetDescription;

  /// <summary>
  /// Specifies whether content is refreshed when the list is opened.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.InvalidateContentOnDrop))]
  public Boolean? InvalidateContentOnDrop
  {
    get => _InvalidateContentOnDrop ??= (Boolean?)GetProperty<Boolean?>(GetBackstageElement()?.InvalidateContentOnDrop);
    set => UpdateField(ref _InvalidateContentOnDrop, value, nameof(InvalidateContentOnDrop));
  }
  private Boolean? _InvalidateContentOnDrop;

  /// <summary>
  /// Specifies the number of columns.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.Columns))]
  public int? Columns
  {
    get => _Columns ??= (int?)GetProperty<int?>(GetBackstageElement()?.Columns);
    set => UpdateField(ref _Columns, value, nameof(Columns));
  }
  private int? _Columns;

  /// <summary>
  /// Specifies the number of rows.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.Rows))]
  public int? Rows
  {
    get => _Rows ??= (int?)GetProperty<int?>(GetBackstageElement()?.Rows);
    set => UpdateField(ref _Rows, value, nameof(Rows));
  }
  private int? _Rows;

  /// <summary>
  /// Specifies the width of each item.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.ItemWidth))]
  public int? ItemWidth
  {
    get => _ItemWidth ??= (int?)GetProperty<int?>(GetBackstageElement()?.ItemWidth);
    set => UpdateField(ref _ItemWidth, value, nameof(ItemWidth));
  }
  private int? _ItemWidth;

  /// <summary>
  /// Specifies the height of each item.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.ItemHeight))]
  public int? ItemHeight
  {
    get => _ItemHeight ??= (int?)GetProperty<int?>(GetBackstageElement()?.ItemHeight);
    set => UpdateField(ref _ItemHeight, value, nameof(ItemHeight));
  }
  private int? _ItemHeight;

  /// <summary>
  /// Specifies the callback that returns item width.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetItemWidth))]
  public String? GetItemWidth
  {
    get => _GetItemWidth ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetItemWidth);
    set => UpdateField(ref _GetItemWidth, value, nameof(GetItemWidth));
  }
  private String? _GetItemWidth;

  /// <summary>
  /// Specifies the callback that returns item height.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetItemHeight))]
  public String? GetItemHeight
  {
    get => _GetItemHeight ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetItemHeight);
    set => UpdateField(ref _GetItemHeight, value, nameof(GetItemHeight));
  }
  private String? _GetItemHeight;

  /// <summary>
  /// Specifies whether item labels are shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.ShowItemLabel))]
  public Boolean? ShowItemLabel
  {
    get => _ShowItemLabel ??= (Boolean?)GetProperty<Boolean?>(GetBackstageElement()?.ShowItemLabel);
    set => UpdateField(ref _ShowItemLabel, value, nameof(ShowItemLabel));
  }
  private Boolean? _ShowItemLabel;

  /// <summary>
  /// Specifies whether the control is shown in the ribbon.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.ShowInRibbon))]
  public GalleryShowInRibbon? ShowInRibbon
  {
    get => _ShowInRibbon ??= (GalleryShowInRibbon?)GetProperty<GalleryShowInRibbon?>(GetBackstageElement()?.ShowInRibbon);
    set => UpdateField(ref _ShowInRibbon, value, nameof(ShowInRibbon));
  }
  private GalleryShowInRibbon? _ShowInRibbon;

  /// <summary>
  /// Specifies the callback invoked when action occurs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.OnAction))]
  public String? OnAction
  {
    get => _OnAction ??= (String?)GetProperty<String?>(GetBackstageElement()?.OnAction);
    set => UpdateField(ref _OnAction, value, nameof(OnAction));
  }
  private String? _OnAction;

  /// <summary>
  /// Specifies whether the control is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.Enabled))]
  public Boolean? Enabled
  {
    get => _Enabled ??= (Boolean?)GetProperty<Boolean?>(GetBackstageElement()?.Enabled);
    set => UpdateField(ref _Enabled, value, nameof(Enabled));
  }
  private Boolean? _Enabled;

  /// <summary>
  /// Specifies the callback that returns enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetEnabled))]
  public String? GetEnabled
  {
    get => _GetEnabled ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetEnabled);
    set => UpdateField(ref _GetEnabled, value, nameof(GetEnabled));
  }
  private String? _GetEnabled;

  /// <summary>
  /// Specifies a custom image resource identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.Image))]
  public String? Image
  {
    get => _Image ??= (String?)GetProperty<String?>(GetBackstageElement()?.Image);
    set => UpdateField(ref _Image, value, nameof(Image));
  }
  private String? _Image;

  /// <summary>
  /// Specifies the built-in Office image identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.ImageMso))]
  public String? ImageMso
  {
    get => _ImageMso ??= (String?)GetProperty<String?>(GetBackstageElement()?.ImageMso);
    set => UpdateField(ref _ImageMso, value, nameof(ImageMso));
  }
  private String? _ImageMso;

  /// <summary>
  /// Specifies the callback that returns image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetImage))]
  public String? GetImage
  {
    get => _GetImage ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetImage);
    set => UpdateField(ref _GetImage, value, nameof(GetImage));
  }
  private String? _GetImage;

  /// <summary>
  /// Specifies whether item images are shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.ShowItemImage))]
  public Boolean? ShowItemImage
  {
    get => _ShowItemImage ??= (Boolean?)GetProperty<Boolean?>(GetBackstageElement()?.ShowItemImage);
    set => UpdateField(ref _ShowItemImage, value, nameof(ShowItemImage));
  }
  private Boolean? _ShowItemImage;

  /// <summary>
  /// Specifies the callback that returns item count.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetItemCount))]
  public String? GetItemCount
  {
    get => _GetItemCount ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetItemCount);
    set => UpdateField(ref _GetItemCount, value, nameof(GetItemCount));
  }
  private String? _GetItemCount;

  /// <summary>
  /// Specifies the callback that returns item label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetItemLabel))]
  public String? GetItemLabel
  {
    get => _GetItemLabel ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetItemLabel);
    set => UpdateField(ref _GetItemLabel, value, nameof(GetItemLabel));
  }
  private String? _GetItemLabel;

  /// <summary>
  /// Specifies the callback that returns item screentip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetItemScreentip))]
  public String? GetItemScreentip
  {
    get => _GetItemScreentip ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetItemScreentip);
    set => UpdateField(ref _GetItemScreentip, value, nameof(GetItemScreentip));
  }
  private String? _GetItemScreentip;

  /// <summary>
  /// Specifies the callback that returns item supertip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetItemSupertip))]
  public String? GetItemSupertip
  {
    get => _GetItemSupertip ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetItemSupertip);
    set => UpdateField(ref _GetItemSupertip, value, nameof(GetItemSupertip));
  }
  private String? _GetItemSupertip;

  /// <summary>
  /// Specifies the callback that returns item image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetItemImage))]
  public String? GetItemImage
  {
    get => _GetItemImage ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetItemImage);
    set => UpdateField(ref _GetItemImage, value, nameof(GetItemImage));
  }
  private String? _GetItemImage;

  /// <summary>
  /// Specifies the callback that returns item id.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetItemID))]
  public String? GetItemID
  {
    get => _GetItemID ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetItemID);
    set => UpdateField(ref _GetItemID, value, nameof(GetItemID));
  }
  private String? _GetItemID;

  /// <summary>
  /// Specifies sample text used to size the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.SizeString))]
  public String? SizeString
  {
    get => _SizeString ??= (String?)GetProperty<String?>(GetBackstageElement()?.SizeString);
    set => UpdateField(ref _SizeString, value, nameof(SizeString));
  }
  private String? _SizeString;

  /// <summary>
  /// Specifies the callback that returns selected item id.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetSelectedItemID))]
  public String? GetSelectedItemID
  {
    get => _GetSelectedItemID ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetSelectedItemID);
    set => UpdateField(ref _GetSelectedItemID, value, nameof(GetSelectedItemID));
  }
  private String? _GetSelectedItemID;

  /// <summary>
  /// Specifies the callback that returns selected item index.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetSelectedItemIndex))]
  public String? GetSelectedItemIndex
  {
    get => _GetSelectedItemIndex ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetSelectedItemIndex);
    set => UpdateField(ref _GetSelectedItemIndex, value, nameof(GetSelectedItemIndex));
  }
  private String? _GetSelectedItemIndex;

  /// <summary>
  /// Specifies the unique identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.Id))]
  public String? Id
  {
    get => _Id ??= (String?)GetProperty<String?>(GetBackstageElement()?.Id);
    set => UpdateField(ref _Id, value, nameof(Id));
  }
  private String? _Id;

  /// <summary>
  /// Specifies the qualified identifier of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.QualifiedId))]
  public String? QualifiedId
  {
    get => _QualifiedId ??= (String?)GetProperty<String?>(GetBackstageElement()?.QualifiedId);
    set => UpdateField(ref _QualifiedId, value, nameof(QualifiedId));
  }
  private String? _QualifiedId;

  /// <summary>
  /// Specifies an application-defined tag for the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.Tag))]
  public String? Tag
  {
    get => _Tag ??= (String?)GetProperty<String?>(GetBackstageElement()?.Tag);
    set => UpdateField(ref _Tag, value, nameof(Tag));
  }
  private String? _Tag;

  /// <summary>
  /// Specifies the identifier of a built-in Office control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.IdMso))]
  public String? IdMso
  {
    get => _IdMso ??= (String?)GetProperty<String?>(GetBackstageElement()?.IdMso);
    set => UpdateField(ref _IdMso, value, nameof(IdMso));
  }
  private String? _IdMso;

  /// <summary>
  /// Specifies the short screen tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.Screentip))]
  public String? Screentip
  {
    get => _Screentip ??= (String?)GetProperty<String?>(GetBackstageElement()?.Screentip);
    set => UpdateField(ref _Screentip, value, nameof(Screentip));
  }
  private String? _Screentip;

  /// <summary>
  /// Specifies the callback that returns screentip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetScreentip))]
  public String? GetScreentip
  {
    get => _GetScreentip ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetScreentip);
    set => UpdateField(ref _GetScreentip, value, nameof(GetScreentip));
  }
  private String? _GetScreentip;

  /// <summary>
  /// Specifies the extended super tip text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.Supertip))]
  public String? Supertip
  {
    get => _Supertip ??= (String?)GetProperty<String?>(GetBackstageElement()?.Supertip);
    set => UpdateField(ref _Supertip, value, nameof(Supertip));
  }
  private String? _Supertip;

  /// <summary>
  /// Specifies the callback that returns supertip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetSupertip))]
  public String? GetSupertip
  {
    get => _GetSupertip ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetSupertip);
    set => UpdateField(ref _GetSupertip, value, nameof(GetSupertip));
  }
  private String? _GetSupertip;

  /// <summary>
  /// Specifies the display label of the control.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.Label))]
  public String? Label
  {
    get => _Label ??= (String?)GetProperty<String?>(GetBackstageElement()?.Label);
    set => UpdateField(ref _Label, value, nameof(Label));
  }
  private String? _Label;

  /// <summary>
  /// Specifies the callback that returns label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetLabel))]
  public String? GetLabel
  {
    get => _GetLabel ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetLabel);
    set => UpdateField(ref _GetLabel, value, nameof(GetLabel));
  }
  private String? _GetLabel;

  /// <summary>
  /// Specifies a built-in control after which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.InsertAfterMso))]
  public String? InsertAfterMso
  {
    get => _InsertAfterMso ??= (String?)GetProperty<String?>(GetBackstageElement()?.InsertAfterMso);
    set => UpdateField(ref _InsertAfterMso, value, nameof(InsertAfterMso));
  }
  private String? _InsertAfterMso;

  /// <summary>
  /// Specifies a built-in control before which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.InsertBeforeMso))]
  public String? InsertBeforeMso
  {
    get => _InsertBeforeMso ??= (String?)GetProperty<String?>(GetBackstageElement()?.InsertBeforeMso);
    set => UpdateField(ref _InsertBeforeMso, value, nameof(InsertBeforeMso));
  }
  private String? _InsertBeforeMso;

  /// <summary>
  /// Specifies a qualified control identifier after which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.InsertAfterQulifiedId))]
  public String? InsertAfterQualifiedId
  {
    get => _InsertAfterQualifiedId ??= (String?)GetProperty<String?>(GetBackstageElement()?.InsertAfterQulifiedId);
    set => UpdateField(ref _InsertAfterQualifiedId, value, nameof(InsertAfterQualifiedId));
  }
  private String? _InsertAfterQualifiedId;

  /// <summary>
  /// Specifies a qualified control identifier before which this control is inserted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.InsertBeforeQulifiedId))]
  public String? InsertBeforeQualifiedId
  {
    get => _InsertBeforeQualifiedId ??= (String?)GetProperty<String?>(GetBackstageElement()?.InsertBeforeQulifiedId);
    set => UpdateField(ref _InsertBeforeQualifiedId, value, nameof(InsertBeforeQualifiedId));
  }
  private String? _InsertBeforeQualifiedId;

  /// <summary>
  /// Specifies whether the control is visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.Visible))]
  public Boolean? Visible
  {
    get => _Visible ??= (Boolean?)GetProperty<Boolean?>(GetBackstageElement()?.Visible);
    set => UpdateField(ref _Visible, value, nameof(Visible));
  }
  private Boolean? _Visible;

  /// <summary>
  /// Specifies the callback that returns visible.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetVisible))]
  public String? GetVisible
  {
    get => _GetVisible ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetVisible);
    set => UpdateField(ref _GetVisible, value, nameof(GetVisible));
  }
  private String? _GetVisible;

  /// <summary>
  /// Specifies the keyboard tip shown for quick access.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.Keytip))]
  public String? Keytip
  {
    get => _Keytip ??= (String?)GetProperty<String?>(GetBackstageElement()?.Keytip);
    set => UpdateField(ref _Keytip, value, nameof(Keytip));
  }
  private String? _Keytip;

  /// <summary>
  /// Specifies the callback that returns keytip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetKeytip))]
  public String? GetKeytip
  {
    get => _GetKeytip ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetKeytip);
    set => UpdateField(ref _GetKeytip, value, nameof(GetKeytip));
  }
  private String? _GetKeytip;

  /// <summary>
  /// Specifies whether the label is shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.ShowLabel))]
  public Boolean? ShowLabel
  {
    get => _ShowLabel ??= (Boolean?)GetProperty<Boolean?>(GetBackstageElement()?.ShowLabel);
    set => UpdateField(ref _ShowLabel, value, nameof(ShowLabel));
  }
  private Boolean? _ShowLabel;

  /// <summary>
  /// Specifies the callback that returns show label.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetShowLabel))]
  public String? GetShowLabel
  {
    get => _GetShowLabel ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetShowLabel);
    set => UpdateField(ref _GetShowLabel, value, nameof(GetShowLabel));
  }
  private String? _GetShowLabel;

  /// <summary>
  /// Specifies whether the image is shown.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.ShowImage))]
  public Boolean? ShowImage
  {
    get => _ShowImage ??= (Boolean?)GetProperty<Boolean?>(GetBackstageElement()?.ShowImage);
    set => UpdateField(ref _ShowImage, value, nameof(ShowImage));
  }
  private Boolean? _ShowImage;

  /// <summary>
  /// Specifies the callback that returns show image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10CUI.Gallery.GetShowImage))]
  public String? GetShowImage
  {
    get => _GetShowImage ??= (String?)GetProperty<String?>(GetBackstageElement()?.GetShowImage);
    set => UpdateField(ref _GetShowImage, value, nameof(GetShowImage));
  }
  private String? _GetShowImage;
}