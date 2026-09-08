namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents style conditional table formatting properties for a table in a Wordprocessing document.
/// This class provides properties for conditional formatting type, paragraph and run properties, and conditional formatting for tables, rows, and cells, enabling advanced styling and formatting options based on table style rules.
/// </summary>
[OpenXmlType(typeof(DXW.TableStyleProperties))]
[DataContract]
[XmlRoot("TableStyleProperties", Namespace = "DocumentModel.Wordprocessing")]
public partial class TableStyleProperties: ModelElement<DXW.TableStyleProperties>
{
  /// <summary>
  /// Table style conditional formatting type, specifying the override kind for conditional formatting.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableStyleProperties.Type))]
  public TableStyleOverride? Type
  {
    get => GetProperty<TableStyleOverride>(ref _Type, GetBackstageElement()?.Type);
    set => UpdateField(ref _Type, value);
  }
  private TableStyleOverride? _Type;

  /// <summary>
  /// Table style conditional formatting paragraph properties, specifying formatting for paragraphs within the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableStyleProperties.StyleParagraphProperties))]
  public StyleParagraphProperties? StyleParagraphProperties
  {
    get => GetProperty<StyleParagraphProperties>(ref _StyleParagraphProperties,GetBackstageElement()?.StyleParagraphProperties);
    set => UpdateField(ref _StyleParagraphProperties, value);
  }
  private StyleParagraphProperties? _StyleParagraphProperties;

  /// <summary>
  /// Table style conditional formatting run properties, specifying formatting for text runs within the table.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.RunProperties))]
  public TableStyleRunProperties? TableStyleRunProperties
  {
    get => GetElement<TableStyleRunProperties?, DXW.RunProperties>(ref _TableStyleRunProperties, GetBackstageElement());
    set => UpdateField(ref _TableStyleRunProperties, value);
  }
  private TableStyleRunProperties? _TableStyleRunProperties;

  /// <summary>
  /// Table style conditional formatting table properties, specifying formatting for the table as a whole.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.TableStyleConditionalFormattingTableProperties))]
  public TableStyleConditionalTableProperties? TableStyleConditionalTableProperties
  {
    get => GetElement<TableStyleConditionalTableProperties?, DXW.TableStyleConditionalFormattingTableProperties>(ref _TableStyleConditionalTableProperties, GetBackstageElement());
    set => UpdateField(ref _TableStyleConditionalTableProperties, value);
  }
  private TableStyleConditionalTableProperties? _TableStyleConditionalTableProperties;

  /// <summary>
  /// Table style conditional formatting table row properties, specifying formatting for individual rows.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.TableStyleConditionalFormattingTableRowProperties))]
  public TableStyleConditionalRowProperties? TableStyleConditionalRowProperties
  {
    get => GetElement<TableStyleConditionalRowProperties?, DXW.TableStyleConditionalFormattingTableRowProperties>(ref _TableStyleConditionalRowProperties, GetBackstageElement());
    set => UpdateField(ref _TableStyleConditionalRowProperties, value);
  }
  private TableStyleConditionalRowProperties? _TableStyleConditionalRowProperties;

  /// <summary>
  /// Table style conditional formatting table cell properties, specifying formatting for individual cells.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.TableStyleConditionalFormattingTableCellProperties))]
  public TableStyleConditionalCellProperties? TableStyleConditionalCellProperties
  {
    get => GetElement<TableStyleConditionalCellProperties?, DXW.TableStyleConditionalFormattingTableCellProperties>(ref _TableStyleConditionalCellProperties, GetBackstageElement());
    set => UpdateField(ref _TableStyleConditionalCellProperties, value);
  }
  private TableStyleConditionalCellProperties? _TableStyleConditionalCellProperties;
}