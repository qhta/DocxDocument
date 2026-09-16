namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents table style conditional formatting properties for a table cell in a Wordprocessing document.
/// This class provides properties for borders, shading, text wrapping, margins, and vertical alignment, enabling advanced styling and formatting options for table cells based on conditional formatting rules.
/// </summary>
[DataContract]
[XmlRoot("TableStyleConditionalCellProperties", Namespace = "DocumentModel.Wordprocessing")]
public partial class TableStyleConditionalCellProperties : ModelElement<DXW.TableStyleConditionalFormattingTableCellProperties>
{
  /// <summary>
  /// Table cell borders, specifying the style and appearance of cell edges.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.TableCellBorders))]
  public TableCellBorders? TableCellBorders
  {
    get => GetElement(ref _TableCellBorders, GetBackstageObject(), typeof(DXW.TableCellBorders));
    set => SetProperty(ref _TableCellBorders, value);
  }
  private TableCellBorders? _TableCellBorders;

  /// <summary>
  /// Shading applied to the table cell, specifying background and pattern formatting.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Shading))]
  public Shading? Shading
  {
    get => GetElement(ref _Shading, GetBackstageObject(), typeof(DXW.Shading));
    set => SetProperty(ref _Shading, value);
  }
  private Shading? _Shading;

  /// <summary>
  /// Indicates whether text wrapping is disabled for the cell.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.NoWrap))]
  public bool? NoWrap
  {
    get => GetElement(ref _NoWrap, GetBackstageObject(), typeof(DXW.NoWrap));
    set => SetProperty(ref _NoWrap, value);
  }
  private bool? _NoWrap;

  /// <summary>
  /// Margins for the table cell, specifying padding on each side.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.TableCellMargin))]
  public TableCellMargin? TableCellMargin
  {
    get => GetElement(ref _TableCellMargin, GetBackstageObject(), typeof(DXW.TableCellMargin));
    set => SetProperty(ref _TableCellMargin, value);
  }
  private TableCellMargin? _TableCellMargin;

  /// <summary>
  /// Vertical alignment of content within the table cell.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.TableCellVerticalAlignment))]
  public TableVerticalAlignment? TableCellVerticalAlignment
  {
    get => GetElement(ref _TableCellVerticalAlignment, GetBackstageObject(), typeof(DXW.TableCellVerticalAlignment));
    set => SetProperty(ref _TableCellVerticalAlignment, value);
  }
  private TableVerticalAlignment? _TableCellVerticalAlignment;
}