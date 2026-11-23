namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents the table grid configuration for a table in a Wordprocessing document.
/// This class provides access to grid definitions and change tracking, enabling management of column structure and historical grid revisions.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.GridColumn</description></item>
/// <item><description>DocumentModel.Wordprocessing.TableGridChange</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.TableGrid))]
[DataContract]
[XmlRoot("TableGrid", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(Table))]
public sealed partial class TableGrid : BaseTableGrid<DXW.TableGrid>
{
  /// <summary>
  /// Change interface for the previous table grid, enabling tracking and management of grid revisions.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.TableGridChange))]
  public TableGridChange? TableGridChange
  {
    get => GetProperty(ref _TableGridChange);
    set => SetProperty(ref _TableGridChange, value);
  }
  private TableGridChange? _TableGridChange;
}
