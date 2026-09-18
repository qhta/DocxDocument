namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents the set of borders for a table in a Wordprocessing document.
/// This class provides properties for configuring the top, left, start, bottom, right, end, inside horizontal, and inside vertical borders, enabling advanced formatting and appearance control for table edges and internal lines.
/// </summary>
[OpenXmlType(typeof(DXW.TableBorders))]
[DataContract]
[XmlRoot("TableBorders", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(BaseTableProperties<>))]
[ChildOf(typeof(CurrentTableProperties<>))]
[ChildOf(typeof(PreviousTableProperties))]
[ChildOf(typeof(PreviousTablePropertyExceptions))]
[ChildOf(typeof(StyleTableProperties))]
[ChildOf(typeof(TableProperties))]
[ChildOf(typeof(TablePropertyExceptions))]
[ChildOf(typeof(TableStyleConditionalProperties))]
[ChildOf(typeof(TableStyleConditionalTableProperties))]
public partial class TableBorders: ModelElement<DXW.TableBorders>
{
  /// <summary>
  /// Table top border, specifying the style and appearance of the top edge of the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableBorders.TopBorder))]
  public Border<DXW.TopBorder>? TopBorder
  {
    get => GetProperty(ref _TopBorder, GetBackstageObject()?.TopBorder);
    set => SetProperty(ref _TopBorder, value);
  }
  private Border<DXW.TopBorder>? _TopBorder;

  /// <summary>
  /// Table left border, specifying the style and appearance of the left edge of the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableBorders.LeftBorder))]
  public Border<DXW.LeftBorder>? LeftBorder
  {
    get => GetProperty(ref _LeftBorder, GetBackstageObject()?.LeftBorder);
    set => SetProperty(ref _LeftBorder, value);
  }
  private Border<DXW.LeftBorder>? _LeftBorder;

  /// <summary>
  /// Start border, specifying the style and appearance of the starting edge of the table (contextual to document direction).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableBorders.StartBorder))]
  public Border<DXW.StartBorder>? StartBorder
  {
    get => GetProperty(ref _StartBorder, GetBackstageObject()?.StartBorder);
    set => SetProperty(ref _StartBorder, value);
  }
  private Border<DXW.StartBorder>? _StartBorder;

  /// <summary>
  /// Table bottom border, specifying the style and appearance of the bottom edge of the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableBorders.BottomBorder))]
  public Border<DXW.BottomBorder>? BottomBorder
  {
    get => GetProperty(ref _BottomBorder, GetBackstageObject()?.BottomBorder);
    set => SetProperty(ref _BottomBorder, value);
  }
  private Border<DXW.BottomBorder>? _BottomBorder;

  /// <summary>
  /// Table right border, specifying the style and appearance of the right edge of the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableBorders.RightBorder))]
  public Border<DXW.RightBorder>? RightBorder
  {
    get => GetProperty(ref _RightBorder, GetBackstageObject()?.RightBorder);
    set => SetProperty(ref _RightBorder, value);
  }
  private Border<DXW.RightBorder>? _RightBorder;

  /// <summary>
  /// End border, specifying the style and appearance of the ending edge of the table (contextual to document direction).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableBorders.EndBorder))]
  public Border<DXW.EndBorder>? EndBorder
  {
    get => GetProperty(ref _EndBorder, GetBackstageObject()?.EndBorder);
    set => SetProperty(ref _EndBorder, value);
  }
  private Border<DXW.EndBorder>? _EndBorder;

  /// <summary>
  /// Table inside horizontal edges border, specifying the style and appearance of horizontal lines between rows.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableBorders.InsideHorizontalBorder))]
  public Border<DXW.InsideHorizontalBorder>? InsideHorizontalBorder
  {
    get => GetProperty(ref _InsideHorizontalBorder, GetBackstageObject()?.InsideHorizontalBorder);
    set => SetProperty(ref _InsideHorizontalBorder, value);
  }
  private Border<DXW.InsideHorizontalBorder>? _InsideHorizontalBorder;

  /// <summary>
  /// Table inside vertical edges border, specifying the style and appearance of vertical lines between columns.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableBorders.InsideVerticalBorder))]
  public Border<DXW.InsideVerticalBorder>? InsideVerticalBorder
  {
    get => GetProperty(ref _InsideVerticalBorder, GetBackstageObject()?.InsideVerticalBorder);
    set => SetProperty(ref _InsideVerticalBorder, value);
  }
  private Border<DXW.InsideVerticalBorder>? _InsideVerticalBorder;
}
