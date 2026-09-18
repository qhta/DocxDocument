namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents the set of borders for a table cell in a Wordprocessing document.
/// This class provides properties for configuring the top, left, start, bottom, right, end, inside horizontal, inside vertical, and diagonal borders, enabling advanced formatting and appearance control for cell edges and internal lines.
/// </summary>
[OpenXmlType(typeof(DXW.TableCellBorders))]
[DataContract]
[XmlRoot("TableCellBorders", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(BaseTableCellProperties<>))]
[ChildOf(typeof(CurrentTableCellProperties<>))]
[ChildOf(typeof(PreviousTableCellProperties))]
[ChildOf(typeof(TableCellProperties))]
public partial class TableCellBorders: ModelElement<DXW.TableCellBorders>
{
  /// <summary>
  /// Table cell top border, specifying the style and appearance of the top edge of the cell.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableCellBorders.TopBorder))]
  public Border<DXW.TopBorder>? TopBorder
  {
    get => GetProperty(ref _TopBorder, GetBackstageObject()?.TopBorder);
    set => SetProperty(ref _TopBorder, value);
  }
  private Border<DXW.TopBorder>? _TopBorder;

  /// <summary>
  /// Table cell left border, specifying the style and appearance of the left edge of the cell.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableCellBorders.LeftBorder))]
  public Border<DXW.LeftBorder>? LeftBorder
  {
    get => GetProperty(ref _LeftBorder, GetBackstageObject()?.LeftBorder);
    set => SetProperty(ref _LeftBorder, value);
  }
  private Border<DXW.LeftBorder>? _LeftBorder;

  /// <summary>
  /// Start border, specifying the style and appearance of the starting edge of the cell (contextual to document direction).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableCellBorders.StartBorder))]
  public Border<DXW.StartBorder>? StartBorder
  {
    get => GetProperty(ref _StartBorder, GetBackstageObject()?.StartBorder);
    set => SetProperty(ref _StartBorder, value);
  }
  private Border<DXW.StartBorder>? _StartBorder;

  /// <summary>
  /// Table cell bottom border, specifying the style and appearance of the bottom edge of the cell.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableCellBorders.BottomBorder))]
  public Border<DXW.BottomBorder>? BottomBorder
  {
    get => GetProperty(ref _BottomBorder, GetBackstageObject()?.BottomBorder);
    set => SetProperty(ref _BottomBorder, value);
  }
  private Border<DXW.BottomBorder>? _BottomBorder;

  /// <summary>
  /// Table cell right border, specifying the style and appearance of the right edge of the cell.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableCellBorders.RightBorder))]
  public Border<DXW.RightBorder>? RightBorder
  {
    get => GetProperty(ref _RightBorder, GetBackstageObject()?.RightBorder);
    set => SetProperty(ref _RightBorder, value);
  }
  private Border<DXW.RightBorder>? _RightBorder;

  /// <summary>
  /// End border, specifying the style and appearance of the ending edge of the cell (contextual to document direction).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableCellBorders.EndBorder))]
  public Border<DXW.EndBorder>? EndBorder
  {
    get => GetProperty(ref _EndBorder, GetBackstageObject()?.EndBorder);
    set => SetProperty(ref _EndBorder, value);
  }
  private Border<DXW.EndBorder>? _EndBorder;

  /// <summary>
  /// Table cell inside horizontal edges border, specifying the style and appearance of horizontal lines within the cell.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableCellBorders.InsideHorizontalBorder))]
  public Border<DXW.InsideHorizontalBorder>? InsideHorizontalBorder
  {
    get => GetProperty(ref _InsideHorizontalBorder, GetBackstageObject()?.InsideHorizontalBorder);
    set => SetProperty(ref _InsideHorizontalBorder, value);
  }
  private Border<DXW.InsideHorizontalBorder>? _InsideHorizontalBorder;

  /// <summary>
  /// Table cell inside vertical edges border, specifying the style and appearance of vertical lines within the cell.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableCellBorders.InsideVerticalBorder))]
  public Border<DXW.InsideVerticalBorder>? InsideVerticalBorder
  {
    get => GetProperty(ref _InsideVerticalBorder, GetBackstageObject()?.InsideVerticalBorder);
    set => SetProperty(ref _InsideVerticalBorder, value);
  }
  private Border<DXW.InsideVerticalBorder>? _InsideVerticalBorder;

  /// <summary>
  /// Table cell top left to bottom right diagonal border, specifying the style and appearance of the diagonal line from top left to bottom right.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableCellBorders.TopLeftToBottomRightCellBorder))]
  public Border<DXW.TopLeftToBottomRightCellBorder>? TopLeftToBottomRightCellBorder
  {
    get => GetProperty(ref _TopLeftToBottomRightCellBorder, GetBackstageObject()?.TopLeftToBottomRightCellBorder);
    set => SetProperty(ref _TopLeftToBottomRightCellBorder, value);
  }
  private Border<DXW.TopLeftToBottomRightCellBorder>? _TopLeftToBottomRightCellBorder;

  /// <summary>
  /// Table cell top right to bottom left diagonal border, specifying the style and appearance of the diagonal line from top right to bottom left.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableCellBorders.TopRightToBottomLeftCellBorder))]
  public Border<DXW.TopRightToBottomLeftCellBorder>? TopRightToBottomLeftCellBorder
  {
    get => GetProperty(ref _TopRightToBottomLeftCellBorder, GetBackstageObject()?.TopRightToBottomLeftCellBorder);
    set => SetProperty(ref _TopRightToBottomLeftCellBorder, value);
  }
  private Border<DXW.TopRightToBottomLeftCellBorder>? _TopRightToBottomLeftCellBorder;
}
