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
    get => GetElement(ref _RowHeight, GetBackstageObject(), typeof(DXW.TableRowHeight));
    set => SetProperty(ref _RowHeight, value);
  }
  private HeightMeasure? _RowHeight;

  /// <summary>
  /// Specifies whether the contents within the current cell shall be rendered on a single page. If set, all contents of a table row are rendered on the same page by moving the start of the row to a new page if necessary.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.CantSplit))]
  public bool? CantSplit
  {
    get => GetElement(ref _CantSplit, GetBackstageObject(), typeof(DXW.CantSplit));
    set => SetProperty(ref _CantSplit, value);
  }
  private bool? _CantSplit;

  /// <summary>
  /// Specifies that the current table row shall be repeated at the top of each new page on which part of this table is displayed, giving the row header behavior.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.TableHeader))]
  public bool? IsHeader
  {
    get => GetElement(ref _IsHeader, GetBackstageObject(), typeof(DXW.TableHeader));
    set => SetProperty(ref _IsHeader, value);
  }
  private bool? _IsHeader;

  /// <summary>
  /// Specifies the alignment of a single row in the parent table with respect to the text margins in the current section.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Hidden))]
  public TableRowAlignment? RowAlignment
  {
    get => GetElement(ref _RowAlignment, GetBackstageObject(), typeof(DXW.Hidden));
    set => SetProperty(ref _RowAlignment, value);
  }
  private TableRowAlignment? _RowAlignment;

  /// <summary>
  /// Specifies the default table cell spacing for all cells in the parent row, determining the minimum space between cells including borders.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.TableCellSpacing))]
  public TableMeasure? CellSpacing
  {
    get => GetElement(ref _CellSpacing, GetBackstageObject(), typeof(DXW.TableCellSpacing));
    set => SetProperty(ref _CellSpacing, value);
  }
  private TableMeasure? _CellSpacing;

  /// <summary>
  /// Specifies that the glyph representing the end character of the current table row shall not be displayed in the document.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Hidden))]
  public bool? GlyphHidden
  {
    get => GetElement(ref _GlyphHidden, GetBackstageObject(), typeof(DXW.Hidden));
    set => SetProperty(ref _GlyphHidden, value);
  }
  private bool? _GlyphHidden;

  /// <summary>
  /// Specifies the number of grid columns in the parent table's grid to skip before adding the row's cells, used for non-standard table layouts.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.GridBefore))]
  public Int32? GridBefore
  {
    get => GetElement(ref _GridBefore, GetBackstageObject(), typeof(DXW.GridBefore));
    set => SetProperty(ref _GridBefore, value);
  }
  private Int32? _GridBefore;

  /// <summary>
  /// Specifies the number of grid columns in the parent table's grid to leave after the last cell in the row, used for non-standard table layouts.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.GridAfter))]
  public Int32? GridAfter
  {
    get => GetElement(ref _GridAfter, GetBackstageObject(), typeof(DXW.GridAfter));
    set => SetProperty(ref _GridAfter, value);
  }
  private Int32? _GridAfter;

  /// <summary>
  /// Specifies the preferred width for the total number of grid columns before this table row, used in table layout algorithms.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.WidthBeforeTableRow))]
  public TableMeasure? WidthBefore
  {
    get => GetElement(ref _WidthBefore, GetBackstageObject(), typeof(DXW.WidthBeforeTableRow));
    set => SetProperty(ref _WidthBefore, value);
  }
  private TableMeasure? _WidthBefore;

  /// <summary>
  /// Specifies the preferred width for the total number of grid columns after this table row, used in table layout algorithms.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.WidthAfterTableRow))]
  public TableMeasure? WidthAfter
  {
    get => GetElement(ref _WidthAfter, GetBackstageObject(), typeof(DXW.WidthAfterTableRow));
    set => SetProperty(ref _WidthAfter, value);
  }
  private TableMeasure? _WidthAfter;

  /// <summary>
  /// Specifies the HTML div information associated with the current table row, used for round-tripping HTML div formatting.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DivId))]
  public string? DivId
  {
    get => GetElement(ref _DivId, GetBackstageObject(), typeof(DXW.DivId));
    set => SetProperty(ref _DivId, value);
  }
  private string? _DivId;

  /// <summary>
  /// Specifies the set of conditional table style formatting properties applied to this table row, used for style hierarchy and optimization.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.ConditionalFormatStyle))]
  public ConditionalFormatFlags? ConditionalFormatStyle
  {
    get => GetElement(ref _ConditionalFormatStyle, GetBackstageObject(), typeof(DXW.ConditionalFormatStyle));
    set => SetProperty(ref _ConditionalFormatStyle, value);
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