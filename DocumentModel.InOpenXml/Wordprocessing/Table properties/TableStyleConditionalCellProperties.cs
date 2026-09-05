namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents table style conditional formatting properties for a table cell in a Wordprocessing document.
/// This class provides properties for borders, shading, text wrapping, margins, and vertical alignment, enabling advanced styling and formatting options for table cells based on conditional formatting rules.
/// </summary>
[DataContract]
[XmlRoot("TableStyleConditionalCellProperties", Namespace = "DocumentModel.Wordprocessing")]
public partial class TableStyleConditionalCellProperties : ModelElement //<DXO10W.TableStyleConditionalCellProperties>
{
  /// <summary>
  /// Table cell borders, specifying the style and appearance of cell edges.
  /// </summary>
  public TableCellBorders? TableCellBorders { get => _TableCellBorders; set => UpdateField(ref _TableCellBorders, value); }
  private TableCellBorders? _TableCellBorders;

  /// <summary>
  /// Shading applied to the table cell, specifying background and pattern formatting.
  /// </summary>
  public Shading? Shading { get => _Shading; set => UpdateField(ref _Shading, value); }
  private Shading? _Shading;

  /// <summary>
  /// Indicates whether text wrapping is disabled for the cell.
  /// </summary>
  public bool? NoWrap { get => _NoWrap; set => UpdateField(ref _NoWrap, value); }
  private bool? _NoWrap;

  /// <summary>
  /// Margins for the table cell, specifying padding on each side.
  /// </summary>
  public TableCellMargin? TableCellMargin { get => _TableCellMargin; set => UpdateField(ref _TableCellMargin, value); }
  private TableCellMargin? _TableCellMargin;

  /// <summary>
  /// Vertical alignment of content within the table cell.
  /// </summary>
  public TableVerticalAlignment? TableCellVerticalAlignment { get => _TableCellVerticalAlignment; set => UpdateField(ref _TableCellVerticalAlignment, value); }
  private TableVerticalAlignment? _TableCellVerticalAlignment;
}