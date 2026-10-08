namespace DocumentModel.Wordprocessing;
/// <summary>
///   Provides extended base table properties for WordprocessingML tables, including additional formatting and metadata not present in <see cref = "CurrentTableProperties{T}"/>.
/// </summary>
[OpenXmlType(typeof(DXW.TableProperties))]
public partial class ExtBaseTableProperties<T> : CurrentTableProperties<T> where T : DX.OpenXmlCompositeElement
{
  /// <summary>
  ///   Name of the table style applied to this table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableProperties.TableStyle))]
  public string? TableStyle 
  { 
    get => GetProperty(ref _TableStyle);
    set => SetProperty(ref _TableStyle, value);
  }
  private string? _TableStyle;

  /// <summary>
  ///   Properties controlling the positioning of the table within the document layout.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableProperties.TablePositionProperties))]
  public TablePositionProperties? TablePositionProperties
  {
    get => GetProperty(ref _TablePositionProperties);
    set => SetProperty(ref _TablePositionProperties, value);
  }
  private TablePositionProperties? _TablePositionProperties;

  /// <summary>
  ///   Specifies how the table interacts or overlaps with other tables or document content.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableProperties.TableOverlap))]
  public TableOverlap? TableOverlap
  {
    get => GetProperty(ref _TableOverlap);
    set => SetProperty(ref _TableOverlap, value);
  }
  private TableOverlap? _TableOverlap;

  /// <summary>
  ///   Indicates whether the table uses bidirectional (BiDi) visual layout for right-to-left scripts.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableProperties.BiDiVisual))]
  public bool? BiDiVisual
  {
    get => GetProperty(ref _BiDiVisual);
    set => SetProperty(ref _BiDiVisual, value);
  }
  private bool? _BiDiVisual;

  /// <summary>
  ///   Caption text providing a descriptive title for the table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableProperties.TableCaption))]
  public string? TableCaption
  {
    get => GetProperty(ref _TableCaption);
    set => SetProperty(ref _TableCaption, value);
  }
  private string? _TableCaption;

  /// <summary>
  ///   Additional description or metadata for the table, used for accessibility or documentation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.TableProperties.TableDescription))]
  public string? TableDescription
  {
    get => GetProperty(ref _TableDescription);
    set => SetProperty(ref _TableDescription, value);
  }
  private string? _TableDescription;
}