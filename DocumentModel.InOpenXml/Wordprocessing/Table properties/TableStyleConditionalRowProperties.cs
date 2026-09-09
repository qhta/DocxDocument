namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents table style conditional formatting properties for a table row in a Wordprocessing document.
/// This class provides properties for row visibility, splitting, header status, cell spacing, and justification, enabling advanced styling and formatting options for table rows based on conditional formatting rules.
/// </summary>
[DataContract]
[XmlRoot("TableStyleConditionalRowProperties", Namespace = "DocumentModel.Wordprocessing")]
public partial class TableStyleConditionalRowProperties : ModelElement<DXW.TableStyleConditionalFormattingTableRowProperties>
{
  /// <summary>
  /// Indicates whether the row is hidden from view in the table.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Hidden))]
 public bool? Hidden
 {
   get => GetElement<bool?, DXW.Hidden>(ref _Hidden, GetBackstageElement());
   set => SetProperty(ref _Hidden, value);
 }
 private bool? _Hidden;

 /// <summary>
 /// Indicates whether the row cannot be split across pages.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXW.CantSplit))]
 public bool? CantSplit
 {
   get => GetElement<bool?, DXW.CantSplit>(ref _CantSplit, GetBackstageElement());
   set => SetProperty(ref _CantSplit, value);
 }
 private bool? _CantSplit;

 /// <summary>
 /// Indicates whether the row is styled as a table header row.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXW.TableHeader))]
 public bool? TableHeader
 {
   get => GetElement<bool?, DXW.TableHeader>(ref _TableHeader, GetBackstageElement());
   set => SetProperty(ref _TableHeader, value);
 }
 private bool? _TableHeader;

 /// <summary>
 /// Cell spacing for the row, specifying the space between adjacent cells.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXW.TableCellSpacing))]
 public TableMeasure? TableCellSpacing
 {
   get => GetElement<TableMeasure?, DXW.TableCellSpacing>(ref _TableCellSpacing, GetBackstageElement());
   set => SetProperty(ref _TableCellSpacing, value);
 }
 private TableMeasure? _TableCellSpacing;

 /// <summary>
 /// Table row justification, specifying horizontal alignment of the row within the table.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXW.TableJustification))]
 public TableRowAlignment? TableJustification
 {
   get => GetElement<TableRowAlignment?, DXW.TableJustification>(ref _TableJustification, GetBackstageElement());
   set => SetProperty(ref _TableJustification, value);
 }
 private TableRowAlignment? _TableJustification;
}