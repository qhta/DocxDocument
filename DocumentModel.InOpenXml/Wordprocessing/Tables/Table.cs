namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents a table element in a Wordprocessing document.
/// This class provides access to table properties and grid definitions, enabling configuration and management of table structure, formatting, and layout within the document.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.BookmarkEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.BookmarkStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.CommentRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.CommentRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.ContentPart</description></item>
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
public partial class Table: ModelElementWithItems<DXW.Table>, IStoryContent, IChildItem<TableCell>, ISdtBlockContent,
  ICommentContent, ICustomXmlBlockContent
{
  /// <summary>
  /// Table properties, including borders, cell spacing, alignment, and other formatting options.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Table.TableProperties))]
  public TableProperties? TableProperties
  {
    get => GetProperty(ref _TableProperties);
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
    get => GetProperty(ref _TableGrid);
    set => SetProperty(ref _TableGrid, value);
  }
  private TableGrid? _TableGrid;

  /// <summary>
  /// Updates this table and normalizes critical child order for WordprocessingML table structure.
  /// </summary>
  /// <param name="openXmlObject">Target OpenXml object.</param>
  /// <param name="context">Optional update context.</param>
  /// <returns>True if any update was performed.</returns>
  protected override bool UpdateDataCore(object openXmlObject, object? context)
  {
    var done = base.UpdateDataCore(openXmlObject, context);

    if (openXmlObject is DXW.Table tbl)
    {
      bool reordered = false;

      var tblPr = tbl.TableProperties;
      if (tblPr != null && !ReferenceEquals(tbl.FirstChild, tblPr))
      {
        tblPr.Remove();
        tbl.PrependChild(tblPr);
        reordered = true;
      }

      var tblGrid = tbl.TableGrid;
      if (tblGrid != null)
      {
        // Ensure tblGrid is immediately after tblPr when tblPr exists; otherwise as first child.
        var expectedPrev = (DX.OpenXmlElement?)tbl.TableProperties;
        var currentPrev = tblGrid.PreviousSibling();
        bool isInExpectedPosition = expectedPrev != null
          ? ReferenceEquals(currentPrev, expectedPrev)
          : ReferenceEquals(tbl.FirstChild, tblGrid);

        if (!isInExpectedPosition)
        {
          tblGrid.Remove();
          if (tbl.TableProperties != null)
            tbl.InsertAfter(tblGrid, tbl.TableProperties);
          else
            tbl.PrependChild(tblGrid);
          reordered = true;
        }
      }

      if (reordered)
        done = true;
    }

    return done;
  }
}

