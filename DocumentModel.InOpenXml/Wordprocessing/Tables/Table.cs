namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents a table element in a Wordprocessing document.
/// This class provides access to table properties and grid definitions, enabling configuration and management of table structure, formatting, and layout within the document.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.BaseTableProperties<T></description></item>
/// <item><description>DocumentModel.Wordprocessing.BookmarkEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.BookmarkStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.CommentRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.CommentRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.ContentPart</description></item>
/// <item><description>DocumentModel.Wordprocessing.CurrentTableProperties<T></description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlConflictDeletionRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlConflictDeletionRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlConflictInsertionRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlConflictInsertionRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlDelRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlDelRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlInsRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlInsRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlMoveFromRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlMoveFromRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlMoveToRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlMoveToRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlRow</description></item>
/// <item><description>DocumentModel.Wordprocessing.MoveFromRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.MoveFromRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.MoveToRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.MoveToRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.PermEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.PermStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.ProofError</description></item>
/// <item><description>DocumentModel.Wordprocessing.SdtRow</description></item>
/// <item><description>DocumentModel.Wordprocessing.TableGrid</description></item>
/// <item><description>DocumentModel.Wordprocessing.TableProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.Table))]
[DataContract]
[XmlRoot("Table", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(AbstractBody<>))]
[ChildOf(typeof(Comment))]
[ChildOf(typeof(CustomXmlBlock))]
public partial class Table: ModelElement<DXW.Table>, IStoryContent, IChildItem<TableCell>, ISdtBlockContent,
  ICommentContent, ICustomXmlBlockContent
{
  /// <summary>
  /// Table properties, including borders, cell spacing, alignment, and other formatting options.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Table.TableProperties))]
  public TableProperties? TableProperties
  {
    get => GetProperty<TableProperties>(ref _TableProperties, GetBackstageObject()?.TableProperties);
    set => SetProperty(ref _TableProperties, value);
  }
  private TableProperties? _TableProperties;

  /// <summary>
  /// Table grid definition, specifying the column structure and widths for the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Table.TableGrid))]
  public TableGrid? TableGrid
  {
    get => GetProperty<TableGrid>(ref _TableGrid, GetBackstageObject()?.TableGrid);
    set => SetProperty(ref _TableGrid, value);
  }
  private TableGrid? _TableGrid;
}
