namespace DocumentModel.Wordprocessing;
/// <summary>
/// Specifies the set of properties to be applied to a specific table cell.
/// Each unique property is specified by a child element. In any instance where there is a conflict between table-level, table-level exception, or row-level properties with a corresponding table cell property, these properties overwrite the table or row-wide properties.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.CellDeletion</description></item>
/// <item><description>DocumentModel.Wordprocessing.CellInsertion</description></item>
/// <item><description>DocumentModel.Wordprocessing.CellMerge</description></item>
/// <item><description>DocumentModel.Wordprocessing.Shading</description></item>
/// <item><description>DocumentModel.Wordprocessing.TableCellBorders</description></item>
/// <item><description>DocumentModel.Wordprocessing.TableCellMargin</description></item>
/// <item><description>DocumentModel.Wordprocessing.TableCellPropertiesChange</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.TableCellProperties))]
[DataContract]
[XmlRoot("TableCellProperties", Namespace = "DocumentModel.Wordprocessing")]
public partial class TableCellProperties : CurrentTableCellProperties<DXW.TableCellProperties>
{
  /// <summary>
  /// Details about a single revision to a set of table cell properties in a WordprocessingML document.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.TableCellPropertiesChange))]
  public TableCellPropertiesChange? TableCellPropertiesChange
  {
    get => GetProperty(ref _TableCellPropertiesChange);
    set => SetProperty(ref _TableCellPropertiesChange, value);
  }
  private TableCellPropertiesChange? _TableCellPropertiesChange;
}
