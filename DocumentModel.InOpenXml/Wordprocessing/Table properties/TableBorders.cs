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
  public Border? TopBorder
  {
    get => GetProperty<Border>(ref _TopBorder, GetBackstageObject()?.TopBorder);
    set => SetProperty(ref _TopBorder, value);
  }
  private Border? _TopBorder;

  /// <summary>
  /// Table left border, specifying the style and appearance of the left edge of the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableBorders.LeftBorder))]
  public Border? LeftBorder
  {
    get => GetProperty<Border>(ref _LeftBorder, GetBackstageObject()?.LeftBorder);
    set => SetProperty(ref _LeftBorder, value);
  }
  private Border? _LeftBorder;

  /// <summary>
  /// Start border, specifying the style and appearance of the starting edge of the table (contextual to document direction).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableBorders.StartBorder))]
  public Border? StartBorder
  {
    get => GetProperty<Border>(ref _StartBorder, GetBackstageObject()?.StartBorder);
    set => SetProperty(ref _StartBorder, value);
  }
  private Border? _StartBorder;

  /// <summary>
  /// Table bottom border, specifying the style and appearance of the bottom edge of the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableBorders.BottomBorder))]
  public Border? BottomBorder
  {
    get => GetProperty<Border>(ref _BottomBorder, GetBackstageObject()?.BottomBorder);
    set => SetProperty(ref _BottomBorder, value);
  }
  private Border? _BottomBorder;

  /// <summary>
  /// Table right border, specifying the style and appearance of the right edge of the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableBorders.RightBorder))]
  public Border? RightBorder
  {
    get => GetProperty<Border>(ref _RightBorder, GetBackstageObject()?.RightBorder);
    set => SetProperty(ref _RightBorder, value);
  }
  private Border? _RightBorder;

  /// <summary>
  /// End border, specifying the style and appearance of the ending edge of the table (contextual to document direction).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableBorders.EndBorder))]
  public Border? EndBorder
  {
    get => GetProperty<Border>(ref _EndBorder, GetBackstageObject()?.EndBorder);
    set => SetProperty(ref _EndBorder, value);
  }
  private Border? _EndBorder;

  /// <summary>
  /// Table inside horizontal edges border, specifying the style and appearance of horizontal lines between rows.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableBorders.InsideHorizontalBorder))]
  public Border? InsideHorizontalBorder
  {
    get => GetProperty<Border>(ref _InsideHorizontalBorder, GetBackstageObject()?.InsideHorizontalBorder);
    set => SetProperty(ref _InsideHorizontalBorder, value);
  }
  private Border? _InsideHorizontalBorder;

  /// <summary>
  /// Table inside vertical edges border, specifying the style and appearance of vertical lines between columns.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableBorders.InsideVerticalBorder))]
  public Border? InsideVerticalBorder
  {
    get => GetProperty<Border>(ref _InsideVerticalBorder, GetBackstageObject()?.InsideVerticalBorder);
    set => SetProperty(ref _InsideVerticalBorder, value);
  }
  private Border? _InsideVerticalBorder;
}