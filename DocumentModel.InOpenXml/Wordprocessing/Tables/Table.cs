namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents a table element in a Wordprocessing document.
/// This class provides access to table properties and grid definitions, enabling configuration and management of table structure, formatting, and layout within the document.
/// </summary>
[OpenXmlType(typeof(DXW.Table))]
[DataContract]
[XmlRoot("Table", Namespace = "DocumentModel.Wordprocessing")]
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