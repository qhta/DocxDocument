using BooleanConverter = DocumentModel.OpenXml.BooleanConverter;

namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents a style definition in a Wordprocessing document.
/// This class provides properties for style type, identifiers, inheritance, UI settings, revision tracking, and formatting options, enabling advanced style management and customization for document content.
/// </summary>
[OpenXmlType(typeof(DXW.Style))]
[DataContract]
[XmlRoot("GroupStyle", Namespace = "DocumentModel.Wordprocessing")]
public partial class Style : ModelElement<DXW.Style>
{

  /// <summary>
  /// GroupStyle type, such as paragraph, character, table, or numbering.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Style.Type))]
  public StyleType? Type
  {
    get => GetProperty(ref _Type, GetBackstageElement()?.Type);
    set => UpdateField(ref _Type, value);
  }
  private StyleType? _Type;

  /// <summary>
  /// GroupStyle identifier, used to uniquely identify the style in the document.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Style.StyleId))]
  public string? StyleId
  {
    get => GetProperty(ref _StyleId, GetBackstageElement()?.StyleId);
    set => UpdateField(ref _StyleId, value);
  }
  private string? _StyleId;

  /// <summary>
  /// GroupStyle name as displayed in the UI.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Style.StyleName))]
  public string? StyleName
  {
    get => GetProperty(ref _StyleName, GetBackstageElement()?.StyleName);
    set => UpdateField(ref _StyleName, value);
  }
  private string? _StyleName;

  /// <summary>
  /// Indicates whether the style is the default for its type.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Style.Default))]
  public bool? IsDefault
  {
    get => GetProperty(ref _IsDefault, GetBackstageElement()?.Default);
    set => UpdateField(ref _IsDefault, value);
  }
  private bool? _IsDefault;

  /// <summary>
  /// Indicates whether the style is user-defined.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Style.CustomStyle))]
  public bool? IsCustom
  {
    get => GetProperty(ref _IsCustom, GetBackstageElement()?.CustomStyle);
    set => UpdateField(ref _IsCustom, value);
  }
  private bool? _IsCustom;

  /// <summary>
  /// Parent style identifier, specifying the style on which this style is based.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Style.BasedOn))]
  public string? BasedOn
  {
    get => GetProperty(ref _BasedOn, GetBackstageElement()?.BasedOn);
    set => UpdateField(ref _BasedOn, value);
  }
  private string? _BasedOn;

  /// <summary>
  /// GroupStyle for the next paragraph, used for automatic style transitions.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Style.NextParagraphStyle))]
  public string? NextParagraphStyle
  {
    get => GetProperty(ref _NextParagraphStyle, GetBackstageElement()?.NextParagraphStyle);
    set => UpdateField(ref _NextParagraphStyle, value);
  }
  private string? _NextParagraphStyle;

  /// <summary>
  /// Linked style reference, specifying a related style for linking purposes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Style.LinkedStyle))]
  public string? LinkedStyle
  {
    get => GetProperty(ref _LinkedStyle, GetBackstageElement()?.LinkedStyle);
    set => UpdateField(ref _LinkedStyle, value);
  }
  private string? _LinkedStyle;

  /// <summary>
  /// Indicates whether user formatting is automatically merged into the style definition.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Style.AutoRedefine))]
  [DefaultValue(false)]
  public Boolean? IsAutoRedefined
  {
    get => GetProperty(ref _IsAutoRedefined, GetBackstageElement()?.AutoRedefine);
    set => UpdateField(ref _IsAutoRedefined, value);
  }
  private Boolean? _IsAutoRedefined;

  /// <summary>
  /// Indicates whether the style is hidden in the user interface, preventing it from being displayed in style galleries or lists.
  /// </summary>
  [DataMember]
  [OpenXmlLoadData(nameof(LoadStyleHide))]
  [OpenXmlUpdateData(nameof(UpdateStyleHide))]
  public StyleHide? IsHidden
  {
    get => _IsHidden;
    set => UpdateField(ref _IsHidden, value);
  }
  private StyleHide? _IsHidden;

  /// <summary>
  /// Loads the style visibility flags from the specified OpenXmlElement and updates the hidden state accordingly.
  /// </summary>
  /// <remarks>If the provided element is not a DXW.GroupStyle, this method does not modify the hidden state. The
  /// method interprets the StyleHidden, SemiHidden, and UnhideWhenUsed properties to determine the style's visibility
  /// flags.</remarks>
  /// <param name = "element">The OpenXmlElement representing a style from which to read visibility properties. Must be a DXW.GroupStyle element to
  /// have an effect.</param>
  public void LoadStyleHide(DX.OpenXmlElement element)
  {
    if (element is DXW.Style styleElement)
    {
      if (styleElement.StyleHidden == null)
      {
        IsHidden = null;
        return;
      }
      StyleHide isHidden = 0;
      if (styleElement.StyleHidden?.Val?.Value == DXW.OnOffOnlyValues.On)
        isHidden |= StyleHide.Hidden;
      else
        isHidden |= StyleHide.Hidden;
      if (styleElement.SemiHidden?.Val?.Value == DXW.OnOffOnlyValues.On)
        isHidden |= StyleHide.SemiHidden;
      if (styleElement.UnhideWhenUsed?.Val?.Value == DXW.OnOffOnlyValues.On)
        isHidden |= StyleHide.UnhiddenWhenUsed;
      IsHidden = isHidden;
    }
  }

  /// <summary>
  /// Updates the visibility-related style properties of the specified OpenXml style element based on the current style
  /// hide settings.  
  /// </summary>
  /// <remarks>This method modifies the StyleHidden, SemiHidden, and UnhideWhenUsed properties of the style
  /// element to reflect the current hide settings. No changes are made if the provided element is not a style
  /// element.</remarks>
  /// <param name = "element">The OpenXmlElement to update. Must be a style element to apply visibility changes; otherwise, no action is taken.</param>
  public void UpdateStyleHide(DX.OpenXmlElement element)
  {
    if (element is DXW.Style styleElement)
    {
      if (IsHidden == null)
      {
        styleElement.StyleHidden = null;
        styleElement.SemiHidden = null;
        styleElement.UnhideWhenUsed = null;
        return;
      }
      styleElement.StyleHidden = BooleanConverter.ConvertTo<DXW.StyleHidden>((IsHidden & StyleHide.Hidden) != 0);
      styleElement.SemiHidden = BooleanConverter.ConvertTo<DXW.SemiHidden>((IsHidden & StyleHide.SemiHidden) != 0);
      styleElement.UnhideWhenUsed = BooleanConverter.ConvertTo<DXW.UnhideWhenUsed>((IsHidden & StyleHide.UnhiddenWhenUsed) != 0);
    }
  }

  /// <summary>
  /// Optional user interface sorting order, specifying the priority of the style in the UI.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Style.UIPriority))]
  public Int32? UIPriority
  {
    get => GetProperty(ref _UIPriority, GetBackstageElement()?.UIPriority);
    set => UpdateField(ref _UIPriority, value);
  }
  private Int32? _UIPriority;

  /// <summary>
  /// Indicates whether the style is a primary style.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Style.PrimaryStyle))]
  [DefaultValue(false)]
  public Boolean? IsPrimary
  {
    get => GetProperty(ref _IsPrimary, GetBackstageElement()?.PrimaryStyle);
    set => UpdateField(ref _IsPrimary, value);
  }
  private Boolean? _IsPrimary;

  /// <summary>
  /// Indicates whether the style cannot be applied.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Style.Locked))]
  [DefaultValue(false)]
  public Boolean? IsLocked
  {
    get => GetProperty(ref _IsLocked, GetBackstageElement()?.Locked);
    set => UpdateField(ref _IsLocked, value);
  }
  private Boolean? _IsLocked;

  /// <summary>
  /// Indicates whether the style is used for e-mail message text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Style.Personal))]
  public Boolean? IsPersonal
  {
    get => GetProperty(ref _IsPersonal, GetBackstageElement()?.Personal);
    set => UpdateField(ref _IsPersonal, value);
  }
  private Boolean? _IsPersonal;

  /// <summary>
  /// Indicates whether the style is used for e-mail message composition.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Style.PersonalCompose))]
  public Boolean? IsPersonalCompose
  {
    get => GetProperty(ref _IsPersonalCompose, GetBackstageElement()?.PersonalCompose);
    set => UpdateField(ref _IsPersonalCompose, value);
  }
  private Boolean? _IsPersonalCompose;

  /// <summary>
  /// Indicates whether the style is used for e-mail message replies.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Style.PersonalReply))]
  public Boolean? IsPersonalReply
  {
    get => GetProperty(ref _IsPersonalReply, GetBackstageElement()?.PersonalReply);
    set => UpdateField(ref _IsPersonalReply, value);
  }
  private Boolean? _IsPersonalReply;

  /// <summary>
  /// Revision identifier for the style definition, used for change tracking.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Style.Rsid))]
  public HexInt? Rsid
  {
    get => GetProperty(ref _Rsid, GetBackstageElement()?.Rsid);
    set => UpdateField(ref _Rsid, value);
  }
  private HexInt? _Rsid;

  ///// <summary>
  ///// GroupStyle paragraph properties, specifying formatting for paragraphs in the style.
  ///// </summary>
  //public StyleParagraphProperties? StyleParagraphProperties
  //{
  //  get => _StyleParagraphProperties;
  //  set => UpdateField(ref _StyleParagraphProperties, value);
  //}
  //private StyleParagraphProperties? _StyleParagraphProperties;
  ///// <summary>
  ///// Run properties, specifying formatting for text runs in the style.
  ///// </summary>
  //public StyleRunProperties? StyleRunProperties
  //{
  //  get => _StyleRunProperties;
  //  set => UpdateField(ref _StyleRunProperties, value);
  //}
  //private StyleRunProperties? _StyleRunProperties;
  ///// <summary>
  ///// GroupStyle table properties, specifying formatting for tables in the style.
  ///// </summary>
  //public StyleTableProperties? StyleTableProperties
  //{
  //  get => _StyleTableProperties;
  //  set => UpdateField(ref _StyleTableProperties, value);
  //}
  //private StyleTableProperties? _StyleTableProperties;
  ///// <summary>
  ///// GroupStyle table row properties, specifying formatting for table rows in the style.
  ///// </summary>
  //public TableStyleConditionalRowProperties? TableStyleConditionalFormattingTableRowProperties
  //{
  //  get => _TableStyleConditionalFormattingTableRowProperties;
  //  set => UpdateField(ref _TableStyleConditionalFormattingTableRowProperties, value,
  //    nameof(TableStyleConditionalFormattingTableRowProperties));
  //}
  //private TableStyleConditionalRowProperties? _TableStyleConditionalFormattingTableRowProperties;
  ///// <summary>
  ///// GroupStyle table cell properties, specifying formatting for table cells in the style.
  ///// </summary>
  //public StyleTableCellProperties? StyleTableCellProperties
  //{
  //  get => _StyleTableCellProperties;
  //  set => UpdateField(ref _StyleTableCellProperties, value);
  //}
  //private StyleTableCellProperties? _StyleTableCellProperties;
  ///// <summary>
  ///// Table style properties, specifying conditional formatting for tables in the style.
  ///// </summary>
  //public TableStyleConditionalProperties? TableStyleConditionalProperties
  //{
  //  get => _TableStyleConditionalProperties;
  //  set => UpdateField(ref _TableStyleConditionalProperties, value);
  //}
  //private TableStyleConditionalProperties? _TableStyleConditionalProperties;
}