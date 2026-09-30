namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents a table row in a Wordprocessing document.
/// This class provides access to revision identifiers, paragraph and text IDs, property exceptions, row properties, and enables advanced configuration and management of table rows and their content.
/// </summary>
[DataContract]
[OpenXmlType(typeof(DXW.TableRow))]
[XmlRoot("TableRow", Namespace = "DocumentModel.Wordprocessing")]
public partial class TableRow : ModelElementWithItems<DXW.TableRow>, IChildItem<Table>, ISdtRowContent
{
  /// <summary>
  /// Revision identifier for table row glyph formatting.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableRow.RsidTableRowMarkRevision))]
  public HexInt? RsidTableRowMarkRevision
  {
    get => GetProperty(ref _RsidTableRowMarkRevision);
    set => SetProperty(ref _RsidTableRowMarkRevision, value);
  }
  private HexInt? _RsidTableRowMarkRevision;

  /// <summary>
  /// Revision identifier for table row addition.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableRow.RsidTableRowAddition))]
  public HexInt? RsidTableRowAddition
  {
    get => GetProperty(ref _RsidTableRowAddition);
    set => SetProperty(ref _RsidTableRowAddition, value);
  }
  private HexInt? _RsidTableRowAddition;

  /// <summary>
  /// Revision identifier for table row deletion.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableRow.RsidTableRowDeletion))]
  public HexInt? RsidTableRowDeletion
  {
    get => GetProperty(ref _RsidTableRowDeletion);
    set => SetProperty(ref _RsidTableRowDeletion, value);
  }
  private HexInt? _RsidTableRowDeletion;
  /// <summary>
  /// Revision identifier for table row properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableRow.RsidTableRowProperties))]
  public HexInt? RsidTableRowProperties
  {
    get => GetProperty(ref _RsidTableRowProperties);
    set => SetProperty(ref _RsidTableRowProperties, value);
  }
  private HexInt? _RsidTableRowProperties;
  /// <summary>
  /// Paragraph identifier for the row.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableRow.ParagraphId))]
  public HexInt? ParagraphId
  {
    get => GetProperty(ref _ParagraphId);
    set => SetProperty(ref _ParagraphId, value);
  }
  private HexInt? _ParagraphId; 
  /// <summary>
  /// Text identifier for the row.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableRow.TextId))]
  public HexInt? TextId
  {
    get => GetProperty(ref _TextId);
    set => SetProperty(ref _TextId, value);
  }
  private HexInt? _TextId;
  /// <summary>
  /// Table-level property exceptions for the row, enabling advanced formatting overrides.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableRow.TablePropertyExceptions))]
  public TablePropertyExceptions? TablePropertyExceptions
  {
    get => GetProperty(ref _TablePropertyExceptions);
    set => SetProperty(ref _TablePropertyExceptions, value);
  }
  private TablePropertyExceptions? _TablePropertyExceptions;
  /// <summary>
  /// Table row properties, including formatting and layout options for the row.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableRow.TableRowProperties))]
  public TableRowProperties? TableRowProperties
  {
    get => GetProperty(ref _TableRowProperties);
    set => SetProperty(ref _TableRowProperties, value);
  }
  private TableRowProperties? _TableRowProperties;

}