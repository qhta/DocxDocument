namespace DocumentModel.Wordprocessing;
/// <summary>
/// Base interface for all TableRowProperties classes.
/// Contains common properties for table row formatting, layout, and behavior, including height, splitting, header status, alignment, cell spacing, grid columns, preferred widths, HTML div association, and conditional formatting.
/// </summary>
[OpenXmlType(typeof(DXW.TableRowProperties))]
public abstract partial class BaseTableRowProperties<T> : ModelElement<T> where T : DX.OpenXmlCompositeElement
{
  static BaseTableRowProperties()
  {
    TableMeasureOpenXmlConverter.RegisterOpenXmlConversion();
    HeightMeasureOpenXmlConverter.RegisterOpenXmlConversion();
  }

  /// <summary>
  /// Specifies the height of the current table row within the current table. This height is used to determine the resulting height of the table row, which can be absolute or relative.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.TableRowHeight))]
  public HeightMeasure? RowHeight
  {
    get => GetElement<HeightMeasure?, DXW.TableRowHeight>(ref _RowHeight, GetBackstageElement());
    set => UpdateField(ref _RowHeight, value);
  }
  private HeightMeasure? _RowHeight;

  /// <summary>
  /// Specifies whether the contents within the current cell shall be rendered on a single page. If set, all contents of a table row are rendered on the same page by moving the start of the row to a new page if necessary.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.CantSplit))]
  public bool? CantSplit
  {
    get => GetElement<bool?, DXW.CantSplit>(ref _CantSplit, GetBackstageElement());
    set => UpdateField(ref _CantSplit, value);
  }
  private bool? _CantSplit;

  /// <summary>
  /// Specifies that the current table row shall be repeated at the top of each new page on which part of this table is displayed, giving the row header behavior.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.TableHeader))]
  public bool? IsHeader
  {
    get => GetElement<bool?, DXW.TableHeader>(ref _IsHeader, GetBackstageElement());
    set => UpdateField(ref _IsHeader, value);
  }
  private bool? _IsHeader;

  /// <summary>
  /// Specifies the alignment of a single row in the parent table with respect to the text margins in the current section.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Hidden))]
  public TableRowAlignment? RowAlignment
  {
    get => GetElement<TableRowAlignment?, DXW.Hidden>(ref _RowAlignment, GetBackstageElement());
    set => UpdateField(ref _RowAlignment, value);
  }
  private TableRowAlignment? _RowAlignment;

  /// <summary>
  /// Specifies the default table cell spacing for all cells in the parent row, determining the minimum space between cells including borders.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.TableCellSpacing))]
  public TableMeasure? CellSpacing
  {
    get => GetElement<TableMeasure?, DXW.TableCellSpacing>(ref _CellSpacing, GetBackstageElement());
    set => UpdateField(ref _CellSpacing, value);
  }
  private TableMeasure? _CellSpacing;

  /// <summary>
  /// Specifies that the glyph representing the end character of the current table row shall not be displayed in the document.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Hidden))]
  public bool? GlyphHidden
  {
    get => GetElement<bool?, DXW.Hidden>(ref _GlyphHidden, GetBackstageElement());
    set => UpdateField(ref _GlyphHidden, value);
  }
  private bool? _GlyphHidden;

  /// <summary>
  /// Specifies the number of grid columns in the parent table's grid to skip before adding the row's cells, used for non-standard table layouts.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.GridBefore))]
  public Int32? GridBefore
  {
    get => GetElement<Int32?, DXW.GridBefore>(ref _GridBefore, GetBackstageElement());
    set => UpdateField(ref _GridBefore, value);
  }
  private Int32? _GridBefore;

  /// <summary>
  /// Specifies the number of grid columns in the parent table's grid to leave after the last cell in the row, used for non-standard table layouts.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.GridAfter))]
  public Int32? GridAfter
  {
    get => GetElement<Int32?, DXW.GridAfter>(ref _GridAfter, GetBackstageElement());
    set => UpdateField(ref _GridAfter, value);
  }
  private Int32? _GridAfter;

  /// <summary>
  /// Specifies the preferred width for the total number of grid columns before this table row, used in table layout algorithms.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.WidthBeforeTableRow))]
  public TableMeasure? WidthBefore
  {
    get => GetElement<TableMeasure?, DXW.WidthBeforeTableRow>(ref _WidthBefore, GetBackstageElement());
    set => UpdateField(ref _WidthBefore, value);
  }
  private TableMeasure? _WidthBefore;

  /// <summary>
  /// Specifies the preferred width for the total number of grid columns after this table row, used in table layout algorithms.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.WidthAfterTableRow))]
  public TableMeasure? WidthAfter
  {
    get => GetElement<TableMeasure?, DXW.WidthAfterTableRow>(ref _WidthAfter, GetBackstageElement());
    set => UpdateField(ref _WidthAfter, value);
  }
  private TableMeasure? _WidthAfter;

  /// <summary>
  /// Specifies the HTML div information associated with the current table row, used for round-tripping HTML div formatting.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DivId))]
  public string? DivId
  {
    get => GetElement<string?, DXW.DivId>(ref _DivId, GetBackstageElement());
    set => UpdateField(ref _DivId, value);
  }
  private string? _DivId;

  /// <summary>
  /// Specifies the set of conditional table style formatting properties applied to this table row, used for style hierarchy and optimization.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.ConditionalFormatStyle))]
  public ConditionalFormatFlags? ConditionalFormatStyle
  {
    get => GetElement<ConditionalFormatFlags?, DXW.ConditionalFormatStyle>(ref _ConditionalFormatStyle, GetBackstageElement());
    set => UpdateField(ref _ConditionalFormatStyle, value);
  }
  private ConditionalFormatFlags? _ConditionalFormatStyle;
}

/// <summary>
/// Concrete class for BaseTableRowProperties.
/// </summary>
[DataContract]
[XmlRoot("BaseTableRowProperties", Namespace = "DocumentModel.Wordprocessing")]
public class BaseTableRowProperties : BaseTableRowProperties<DXW.TableRowProperties>
{
}