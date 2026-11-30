namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents a cell insertion track change in a WordprocessingML document.
/// This class extends <see cref = "TrackChangeType"/> and is used to indicate that a table cell has been inserted as part of tracked changes, enabling revision tracking and review of cell insertions in tables.
/// </summary>
[OpenXmlType(typeof(DXW.CellDeletion))]
[DataContract]
[XmlRoot("CellInsertion", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(BaseTableCellProperties<>))]
[ChildOf(typeof(CurrentTableCellProperties<>))]
[ChildOf(typeof(PreviousTableCellProperties))]
[ChildOf(typeof(TableCellProperties))]
public partial class CellInsertion : TrackChangeType<DXW.CellDeletion>
{
}