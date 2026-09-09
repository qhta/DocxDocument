namespace DocumentModel.Wordprocessing;
/// <summary>
///   Provides extended base table properties for WordprocessingML tables, including additional formatting and metadata not present in <see cref = "CurrentTableProperties{T}"/>.
/// </summary>
public partial class ExtBaseTableProperties<T> : CurrentTableProperties<T> where T : DX.OpenXmlCompositeElement
{
  /// <summary>
  ///   Name of the table style applied to this table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty("TableStyle")]
  public string? TableStyle 
  { 
    get => GetProperty(ref _TableStyle, GetBackstageElement(), "TableStyle");
    set => SetProperty(ref _TableStyle, value);
  }
  private string? _TableStyle;

  /// <summary>
  ///   Properties controlling the positioning of the table within the document layout.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.TablePositionProperties))]
  public TablePositionProperties? TablePositionProperties
  {
    get => GetElement<TablePositionProperties, DXW.TablePositionProperties>(ref _TablePositionProperties, GetBackstageElement());
    set => SetProperty(ref _TablePositionProperties, value);
  }
  private TablePositionProperties? _TablePositionProperties;

  /// <summary>
  ///   Specifies how the table interacts or overlaps with other tables or document content.
  /// </summary>
  [DataMember]
  [OpenXmlProperty("TableOverlap")]
  public TableOverlap? TableOverlap
  {
    get => GetProperty(ref _TableOverlap, GetBackstageElement(), "TableOverlap");
    set => SetProperty(ref _TableOverlap, value);
  }
  private TableOverlap? _TableOverlap;

  /// <summary>
  ///   Indicates whether the table uses bidirectional (BiDi) visual layout for right-to-left scripts.
  /// </summary>
  [DataMember]
  [OpenXmlProperty("BiDiVisual")]
  public bool? BiDiVisual
  {
    get => GetProperty(ref _BiDiVisual, GetBackstageElement(), "BiDiVisual");
    set => SetProperty(ref _BiDiVisual, value);
  }
  private bool? _BiDiVisual;

  /// <summary>
  ///   Caption text providing a descriptive title for the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty("TableCaption")]
  public string? TableCaption
  {
    get => GetProperty(ref _TableCaption, GetBackstageElement(), "TableCaption");
    set => SetProperty(ref _TableCaption, value);
  }
  private string? _TableCaption;

  /// <summary>
  ///   Additional description or metadata for the table, used for accessibility or documentation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty("TableDescription")]
  public string? TableDescription
  {
    get => GetProperty(ref _TableDescription, GetBackstageElement(), "TableDescription");
    set => SetProperty(ref _TableDescription, value);
  }
  private string? _TableDescription;
}