namespace DocumentModel.Wordprocessing;
/// <summary>
/// Base interface for current table cell properties.
/// Contains properties for conditional formatting, preferred width, grid span, merge states, borders, text direction, fit text, cell mark visibility, and revision tracking for table cells.
/// </summary>
[OpenXmlType(typeof(DXW.TableCellProperties))]
public partial class CurrentTableCellProperties<T> : BaseTableCellProperties<T> where T : DX.OpenXmlCompositeElement
{
  static CurrentTableCellProperties()
  {
    TableMeasureOpenXmlConverter.RegisterOpenXmlConversion();
  }

  /// <summary>
  /// Set of conditional table style formatting properties applied to this table cell, used for style hierarchy and optimization.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableCellProperties.ConditionalFormatStyle))]
  public ConditionalFormatFlags? ConditionalFormatStyle
  {
    get => GetProperty(ref _ConditionalFormatStyle, GetBackstageElement(),"ConditionalFormatStyle");
    set => UpdateField(ref _ConditionalFormatStyle, value);
  }
  private ConditionalFormatFlags? _ConditionalFormatStyle;

  /// <summary>
  /// Preferred width for this table cell, used in table layout algorithms.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableCellProperties.TableCellWidth))]
  public TableMeasure? TableCellWidth
  {
    get => GetProperty(ref _TableCellWidth, GetBackstageElement(),"TableCellWidth");
    set => UpdateField(ref _TableCellWidth, value);
  }
  private TableMeasure? _TableCellWidth;

  /// <summary>
  /// Number of grid columns in the parent table's grid spanned by the current cell, allowing merged cell appearance.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableCellProperties.GridSpan))]
  public Int32? GridSpan
  {
    get => GetProperty(ref _GridSpan, GetBackstageElement(),"GridSpan");
    set => UpdateField(ref _GridSpan, value);
  }
  private Int32? _GridSpan;

  /// <summary>
  /// Indicates that this cell is part of a horizontally merged set of cells in a table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableCellProperties.HorizontalMerge))]
  public MergedCell? HorizontalMerge
  {
    get => GetProperty(ref _HorizontalMerge, GetBackstageElement(),"HorizontalMerge");
    set => UpdateField(ref _HorizontalMerge, value);
  }
  private MergedCell? _HorizontalMerge;

  /// <summary>
  /// Indicates that this cell is part of a vertically merged set of cells in a table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableCellProperties.VerticalMerge))]
  public MergedCell? VerticalMerge
  {
    get => GetProperty(ref _VerticalMerge, GetBackstageElement(),"VerticalMerge");
    set => UpdateField(ref _VerticalMerge, value);
  }
  private MergedCell? _VerticalMerge;

  /// <summary>
  /// Set of borders for the edges of the current table cell, using the eight border types defined by its child elements.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableCellProperties.TableCellBorders))]
  public TableCellBorders? TableCellBorders
  {
    get => GetProperty(ref _TableCellBorders, GetBackstageElement(),"TableCellBorders");
    set => UpdateField(ref _TableCellBorders, value);
  }
  private TableCellBorders? _TableCellBorders;

  /// <summary>
  /// Direction of the text flow for this table cell.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableCellProperties.TextDirection))]
  public TextDirection? TextDirection
  {
    get => GetProperty(ref _TextDirection, GetBackstageElement(),"TextDirection");
    set => UpdateField(ref _TextDirection, value);
  }
  private TextDirection? _TextDirection;

  /// <summary>
  /// Indicates that the contents of the current cell have their inter-character spacing adjusted to fit the cell width.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableCellProperties.TableCellFitText))]
  public bool? TableCellFitText
  {
    get => GetProperty(ref _TableCellFitText, GetBackstageElement(),"TableCellFitText");
    set => UpdateField(ref _TableCellFitText, value);
  }
  private bool? _TableCellFitText;

  /// <summary>
  /// Indicates whether the end of cell glyph influences the height of the table row.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableCellProperties.HideMark))]
  public bool? HideMark
  {
    get => GetProperty(ref _HideMark, GetBackstageElement(),"HideMark");
    set => UpdateField(ref _HideMark, value);
  }
  private bool? _HideMark;

  /// <summary>
  /// Indicates that the parent table cell was inserted while revisions were being recorded.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.TableCellProperties))]
  public CellInsertion? CellInsertion
  {
    get => GetElement<CellInsertion?, DXW.TableCellProperties>(ref _CellInsertion, GetBackstageElement());
    set => UpdateField(ref _CellInsertion, value);
  }
  private CellInsertion? _CellInsertion;

  /// <summary>
  /// Indicates that the parent table cell was deleted while revisions were being recorded.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.TableCellProperties))]
  public CellDeletion? CellDeletion
  {
    get => GetElement<CellDeletion?, DXW.TableCellProperties>(ref _CellDeletion, GetBackstageElement());
    set => UpdateField(ref _CellDeletion, value);
  }
  private CellDeletion? _CellDeletion;

  /// <summary>
  /// Indicates that the vertical merge state of the parent table cell was modified while revisions were being tracked.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.TableCellProperties))]
  public CellMerge? CellMerge
  {
    get => GetElement<CellMerge?, DXW.TableCellProperties>(ref _CellMerge, GetBackstageElement());
    set => UpdateField(ref _CellMerge, value);
  }
  private CellMerge? _CellMerge;
}