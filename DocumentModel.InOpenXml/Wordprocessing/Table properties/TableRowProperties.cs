namespace DocumentModel.Wordprocessing;
/// <summary>
/// Specifies the set of row-level properties applied to the current table row.
/// Each unique property is specified by a child element. These properties affect the appearance of all cells in the current row within the parent table, but can be overridden by individual cell-level properties as defined by each property.
/// </summary>
[DataContract]
[XmlRoot("TableRowProperties", Namespace = "DocumentModel.Wordprocessing")]
public partial class TableRowProperties : BaseTableRowProperties<DXW.TableRowProperties>
{
  /// <summary>
  /// Indicates that the parent table row is treated as an inserted row whose insertion has been tracked as a revision. This only affects the table row itself, not its cells or contents.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Inserted))]
  public Inserted? Inserted { get => GetProperty(ref _Inserted); set => SetProperty(ref _Inserted, value); }
  private Inserted? _Inserted;

  /// <summary>
  /// Indicates that the parent table row is treated as a deleted row whose deletion has been tracked as a revision. This only affects the table row itself, not its cells or contents.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Deleted))]
  public Deleted? Deleted { get => GetProperty(ref _Deleted); set => SetProperty(ref _Deleted, value); }
  private Deleted? _Deleted;

  /// <summary>
  /// Details about a single revision to a set of table row properties in a WordprocessingML document.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.TableRowPropertiesChange))]
  public TableRowPropertiesChange? TableRowPropertiesChange { get => GetProperty(ref _TableRowPropertiesChange); set => SetProperty(ref _TableRowPropertiesChange, value); }
  private TableRowPropertiesChange? _TableRowPropertiesChange;

  /// <summary>
  /// Indicates that the parent object has been inserted in conflict with edits made by other users.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.ConflictInsertion))]
  public ConflictInsertion? ConflictInsertion { get => GetProperty(ref _ConflictInsertion); set => SetProperty(ref _ConflictInsertion, value); }
  private ConflictInsertion? _ConflictInsertion;

  /// <summary>
  /// Indicates that the parent object has been deleted in conflict with edits made by other users.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.ConflictDeletion))]
  public ConflictDeletion? ConflictDeletion { get => GetProperty(ref _ConflictDeletion); set => SetProperty(ref _ConflictDeletion, value); }
  private ConflictDeletion? _ConflictDeletion;
}