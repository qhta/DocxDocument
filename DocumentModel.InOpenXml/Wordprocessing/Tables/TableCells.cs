namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents a collection of table cell elements in a WordprocessingML document.
/// This class provides access to and management of <see cref = "TableCell"/> objects, enabling advanced organization and manipulation of table cell structures within a table row.
/// </summary>
[OpenXmlElementCollection(typeof(DXW.TableCell))]
[DataContract]
[XmlRoot("TableCells", Namespace = "DocumentModel.Wordprocessing")]
public partial class TableCells : ModelElementCollection<TableCell, DXW.TableRow, DXW.TableCell>
{

  /// <summary>
  /// Constructor that initializes a new instance of the <see cref="TableCells"/> class with a specified parent <see cref="TableRow"/>.
  /// </summary>
  /// <param name="parent"></param>
  public TableCells(TableRow parent) : base(parent, parent.GetBackstageObject(true))
  {

  }
}