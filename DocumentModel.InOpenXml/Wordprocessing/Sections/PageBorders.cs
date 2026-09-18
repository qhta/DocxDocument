namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents the page borders settings for a section in a Wordprocessing document.
/// This class provides properties for z-ordering, display options, border positioning, and individual borders for each page edge, enabling advanced configuration of page border appearance and behavior.
/// </summary>
[OpenXmlType(typeof(DXW.PageBorders))]
[DataContract]
[XmlRoot("PageBorders", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(BaseSectionProperties<>))]
[ChildOf(typeof(PreviousSectionProperties))]
[ChildOf(typeof(SectionProperties))]
public partial class PageBorders: ModelElement<DXW.PageBorders>, ISectionPropertiesContent
{
  /// <summary>
  /// Z-ordering of the page border, specifying the stacking order relative to other elements.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.PageBorders.ZOrder))]
  public PageBorderZOrder? ZOrder
  {
    get => GetProperty(ref _ZOrder, GetBackstageObject()?.ZOrder);
    set => SetProperty(ref _ZOrder, value);
  }
  private PageBorderZOrder? _ZOrder;

  /// <summary>
  /// Pages to display page borders, specifying which pages the borders are shown on.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.PageBorders.Display))]
  public PageBorderDisplay? Display
  {
    get => GetProperty(ref _Display, GetBackstageObject()?.Display);
    set => SetProperty(ref _Display, value);
  }
  private PageBorderDisplay? _Display;

  /// <summary>
  /// Page border positioning, specifying the offset from the page edge.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.PageBorders.OffsetFrom))]
  public PageBorderOffset? OffsetFrom
  {
    get => GetProperty(ref _OffsetFrom, GetBackstageObject()?.OffsetFrom);
    set => SetProperty(ref _OffsetFrom, value);
  }
  private PageBorderOffset? _OffsetFrom;

  /// <summary>
  /// Top border of the page, specifying the style and appearance of the top edge.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.PageBorders.TopBorder))]
  public Border<DXW.TopBorder>? TopBorder
  {
    get => GetProperty(ref _TopBorder, GetBackstageObject()?.TopBorder);
    set => SetProperty(ref _TopBorder, value);
  }
  private Border<DXW.TopBorder>? _TopBorder;

  /// <summary>
  /// Left border of the page, specifying the style and appearance of the left edge.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.PageBorders.LeftBorder))]
  public Border<DXW.LeftBorder>? LeftBorder
  {
    get => GetProperty(ref _LeftBorder, GetBackstageObject()?.LeftBorder);
    set => SetProperty(ref _LeftBorder, value);
  }
  private Border<DXW.LeftBorder>? _LeftBorder;

  /// <summary>
  /// Bottom border of the page, specifying the style and appearance of the bottom edge.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.PageBorders.BottomBorder))]
  public Border<DXW.BottomBorder>? BottomBorder
  {
    get => GetProperty(ref _BottomBorder, GetBackstageObject()?.BottomBorder);
    set => SetProperty(ref _BottomBorder, value);
  }
  private Border<DXW.BottomBorder>? _BottomBorder;

  /// <summary>
  /// Right border of the page, specifying the style and appearance of the right edge.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.PageBorders.RightBorder))]
  public Border<DXW.RightBorder>? RightBorder
  {
    get => GetProperty(ref _RightBorder, GetBackstageObject()?.RightBorder);
    set => SetProperty(ref _RightBorder, value);
  }
  private Border<DXW.RightBorder>? _RightBorder;
}
