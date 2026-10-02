namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents a table cell in a Wordprocessing document.
/// This class provides access to cell properties, alternative content chunks, custom XML blocks, structured document tags, paragraphs, and nested tables, enabling advanced configuration and content management within table cells.
/// </summary>
[OpenXmlType(typeof(DXW.TableCell))]
[DataContract]
[XmlRoot("TableCell", Namespace = "DocumentModel.Wordprocessing")]
public partial class TableCell : ModelElementWithItems<DXW.TableCell>, IChildItem<TableRow>, ISdtCellContent
{
  /// <summary>
  /// Table cell properties, including formatting, borders, and layout options for the cell.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableCell.TableCellProperties))]
  public TableCellProperties? TableCellProperties
  {
    get => GetProperty(ref _TableCellProperties);
    set => SetProperty(ref _TableCellProperties, value);
  }
  private TableCellProperties? _TableCellProperties;
}