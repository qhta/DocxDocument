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
  [OpenXmlElement(typeof(DXW.TableRowHeight), Order = 7)]
  public HeightMeasure? RowHeight { get => GetProperty(ref _RowHeight); set => SetProperty(ref _RowHeight, value); }

  private HeightMeasure? _RowHeight;
  /// <summary>
  /// Specifies whether the contents within the current cell shall be rendered on a single page. If set, all contents of a table row are rendered on the same page by moving the start of the row to a new page if necessary.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.CantSplit), Order = 6)]
  public bool? CantSplit { get => GetProperty(ref _CantSplit); set => SetProperty(ref _CantSplit, value); }

  private bool? _CantSplit;
  /// <summary>
  /// Specifies that the current table row shall be repeated at the top of each new page on which part of this table is displayed, giving the row header behavior.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.TableHeader), Order = 8)]
  public bool? IsHeader { get => GetProperty(ref _IsHeader); set => SetProperty(ref _IsHeader, value); }

  private bool? _IsHeader;
  /// <summary>
  /// Specifies the alignment of the parent table with respect to the text margins in the current section, determining how the table is positioned horizontally on the page.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.TableJustification), Order = 10)]
  public TableRowAlignment? TableJustification { get => GetProperty(ref _TableJustification); set => SetProperty(ref _TableJustification, value); }

  private TableRowAlignment? _TableJustification;
  /// <summary>
  /// Specifies the alignment of a single row in the parent table with respect to the text margins in the current section.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Hidden), Order = 11)]
  public TableRowAlignment? RowAlignment { get => GetProperty(ref _RowAlignment); set => SetProperty(ref _RowAlignment, value); }

  private TableRowAlignment? _RowAlignment;
  /// <summary>
  /// Specifies the default table cell spacing for all cells in the parent row, determining the minimum space between cells including borders.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.TableCellSpacing), Order = 9)]
  public TableMeasure? CellSpacing { get => GetProperty(ref _CellSpacing); set => SetProperty(ref _CellSpacing, value); }

  private TableMeasure? _CellSpacing;
  /// <summary>
  /// Specifies that the glyph representing the end character of the current table row shall not be displayed in the document.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Hidden), Order = 11)]
  public bool? GlyphHidden { get => GetProperty(ref _GlyphHidden); set => SetProperty(ref _GlyphHidden, value); }

  private bool? _GlyphHidden;
  /// <summary>
  /// Specifies the number of grid columns in the parent table's grid to skip before adding the row's cells, used for non-standard table layouts.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.GridBefore), Order = 2)]
  public Int32? GridBefore { get => GetProperty(ref _GridBefore); set => SetProperty(ref _GridBefore, value); }

  private Int32? _GridBefore;
  /// <summary>
  /// Specifies the number of grid columns in the parent table's grid to leave after the last cell in the row, used for non-standard table layouts.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.GridAfter), Order = 3)]
  public Int32? GridAfter { get => GetProperty(ref _GridAfter); set => SetProperty(ref _GridAfter, value); }

  private Int32? _GridAfter;
  /// <summary>
  /// Specifies the preferred width for the total number of grid columns before this table row, used in table layout algorithms.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.WidthBeforeTableRow), Order = 4)]
  public TableMeasure? WidthBefore { get => GetProperty(ref _WidthBefore); set => SetProperty(ref _WidthBefore, value); }

  private TableMeasure? _WidthBefore;
  /// <summary>
  /// Specifies the preferred width for the total number of grid columns after this table row, used in table layout algorithms.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.WidthAfterTableRow), Order = 5)]
  public TableMeasure? WidthAfter { get => GetProperty(ref _WidthAfter); set => SetProperty(ref _WidthAfter, value); }

  private TableMeasure? _WidthAfter;
  /// <summary>
  /// Specifies the HTML div information associated with the current table row, used for round-tripping HTML div formatting.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DivId), Order = 1)]
  public string? DivId { get => GetProperty(ref _DivId); set => SetProperty(ref _DivId, value); }

  private string? _DivId;
  /// <summary>
  /// Specifies the set of conditional table style formatting properties applied to this table row.
  /// </summary>
  [DataMember]
  public ConditionalFormatFlags? ConditionalFormatFlags
  {
    get => ConditionalFormatStyle?.FormatFlags;
    set
    {
      if (value.HasValue)
      {
        if (ConditionalFormatStyle == null)
        {
          ConditionalFormatStyle = new ConditionalFormatStyle();
        }

        ConditionalFormatStyle.FormatFlags = value.Value;
      }
      else
      {
        ConditionalFormatStyle = null;
      }
    }
  }

  /// <summary>
  /// Specifies the set of conditional table style formatting properties applied to this table row.
  /// </summary>
  [XmlIgnore]
  [JsonIgnore]
  [OpenXmlElement(typeof(DXW.ConditionalFormatStyle), Order = 0)]
  public ConditionalFormatStyle? ConditionalFormatStyle { get => GetProperty(ref _ConditionalFormatStyle); set => SetProperty(ref _ConditionalFormatStyle, value); }

  private ConditionalFormatStyle? _ConditionalFormatStyle;
}

/// <summary>
/// Concrete class for BaseTableRowProperties.
/// </summary>
[DataContract]
[XmlRoot("BaseTableRowProperties", Namespace = "DocumentModel.Wordprocessing")]
public class BaseTableRowProperties : BaseTableRowProperties<DXW.TableRowProperties>
{
}