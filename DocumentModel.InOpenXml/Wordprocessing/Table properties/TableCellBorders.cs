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
  public Border? TopBorder
  {
    get => GetProperty<Border>(ref _TopBorder, GetBackstageObject()?.TopBorder);
    set => SetProperty(ref _TopBorder, value);
  }
  private Border? _TopBorder;

  /// <summary>
  /// Table cell left border, specifying the style and appearance of the left edge of the cell.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableCellBorders.LeftBorder))]
  public Border? LeftBorder
  {
    get => GetProperty<Border>(ref _LeftBorder, GetBackstageObject()?.LeftBorder);
    set => SetProperty(ref _LeftBorder, value);
  }
  private Border? _LeftBorder;

  /// <summary>
  /// Start border, specifying the style and appearance of the starting edge of the cell (contextual to document direction).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableCellBorders.StartBorder))]
  public Border? StartBorder
  {
    get => GetProperty<Border>(ref _StartBorder, GetBackstageObject()?.StartBorder);
    set => SetProperty(ref _StartBorder, value);
  }
  private Border? _StartBorder;

  /// <summary>
  /// Table cell bottom border, specifying the style and appearance of the bottom edge of the cell.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableCellBorders.BottomBorder))]
  public Border? BottomBorder
  {
    get => GetProperty<Border>(ref _BottomBorder, GetBackstageObject()?.BottomBorder);
    set => SetProperty(ref _BottomBorder, value);
  }
  private Border? _BottomBorder;

  /// <summary>
  /// Table cell right border, specifying the style and appearance of the right edge of the cell.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableCellBorders.RightBorder))]
  public Border? RightBorder
  {
    get => GetProperty<Border>(ref _RightBorder, GetBackstageObject()?.RightBorder);
    set => SetProperty(ref _RightBorder, value);
  }
  private Border? _RightBorder;

  /// <summary>
  /// End border, specifying the style and appearance of the ending edge of the cell (contextual to document direction).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableCellBorders.EndBorder))]
  public Border? EndBorder
  {
    get => GetProperty<Border>(ref _EndBorder, GetBackstageObject()?.EndBorder);
    set => SetProperty(ref _EndBorder, value);
  }
  private Border? _EndBorder;

  /// <summary>
  /// Table cell inside horizontal edges border, specifying the style and appearance of horizontal lines within the cell.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableCellBorders.InsideHorizontalBorder))]
  public Border? InsideHorizontalBorder
  {
    get => GetProperty<Border>(ref _InsideHorizontalBorder, GetBackstageObject()?.InsideHorizontalBorder);
    set => SetProperty(ref _InsideHorizontalBorder, value);
  }
  private Border? _InsideHorizontalBorder;

  /// <summary>
  /// Table cell inside vertical edges border, specifying the style and appearance of vertical lines within the cell.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableCellBorders.InsideVerticalBorder))]
  public Border? InsideVerticalBorder
  {
    get => GetProperty<Border>(ref _InsideVerticalBorder, GetBackstageObject()?.InsideVerticalBorder);
    set => SetProperty(ref _InsideVerticalBorder, value);
  }
  private Border? _InsideVerticalBorder;

  /// <summary>
  /// Table cell top left to bottom right diagonal border, specifying the style and appearance of the diagonal line from top left to bottom right.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableCellBorders.TopLeftToBottomRightCellBorder))]
  public Border? TopLeftToBottomRightCellBorder
  {
    get => GetProperty<Border>(ref _TopLeftToBottomRightCellBorder, GetBackstageObject()?.TopLeftToBottomRightCellBorder);
    set => SetProperty(ref _TopLeftToBottomRightCellBorder, value);
  }
  private Border? _TopLeftToBottomRightCellBorder;

  /// <summary>
  /// Table cell top right to bottom left diagonal border, specifying the style and appearance of the diagonal line from top right to bottom left.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableCellBorders.TopRightToBottomLeftCellBorder))]
  public Border? TopRightToBottomLeftCellBorder
  {
    get => GetProperty<Border>(ref _TopRightToBottomLeftCellBorder, GetBackstageObject()?.TopRightToBottomLeftCellBorder);
    set => SetProperty(ref _TopRightToBottomLeftCellBorder, value);
  }
  private Border? _TopRightToBottomLeftCellBorder;
}