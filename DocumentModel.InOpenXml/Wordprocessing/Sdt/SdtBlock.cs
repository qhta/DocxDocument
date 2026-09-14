namespace DocumentModel.Wordprocessing;

/// <summary>
/// Specifies the presence of a structured document tag around one or more block-level structures (SdtBlocks, tables, etc.).
/// This class provides properties for SDT configuration and end character formatting, enabling advanced management and customization of structured document tags for block-level content.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.BookmarkEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.BookmarkStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.CommentRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.CommentRangeStart</description></item>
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
/// <item><description>DocumentModel.Wordprocessing.MoveFromRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.MoveFromRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.MoveToRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.MoveToRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.SdtEndCharProperties</description></item>
/// <item><description>DocumentModel.Wordprocessing.SdtProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.SdtBlock))]
[DataContract]
[XmlRoot("SdtBlock", Namespace = "DocumentModel.Wordprocessing")]
[DirectAccess]
[ChildOf(typeof(AbstractBody<>))]
[ChildOf(typeof(Comment))]
[ChildOf(typeof(CustomXmlBlock))]
public partial class SdtBlock: ModelElement<DXW.SdtBlock>, IHexIdentObject, IStoryContent, IChildItem<TableCell>,
  ISdtBlockContent, ICustomXmlBlockContent, ICommentContent
{
  /// <summary>
  /// Initializes a new instance of the SdtBlock class.
  /// </summary>
  /// <remarks>This constructor creates a new SdtBlock element using the default settings. Use this constructor
  /// when you want to create a new SdtBlock in a document without copying from an existing one.</remarks>
  public SdtBlock(): base() { }

  /// <summary>
  /// Initializes a new instance of the SdtBlock class with the specified parent object.
  /// </summary>
  /// <param name = "parent">The parent object that will contain this SdtBlock instance. This parameter establishes the hierarchical relationship
  /// within the object model and cannot be null.</param>
  /// <param name = "openXmlElement">The OpenXmlCompositeElement that provides the XML data for the SdtBlock instance. Cannot be null.</param>
  public SdtBlock(ModelElement parent, DXW.SdtBlock? openXmlElement): base(parent, openXmlElement) { }

  /// <summary>
  /// Initializes a new instance of the SdtBlock class using the specified OpenXmlCompositeElement.  
  /// </summary>
  /// <param name="openXmlElement">The OpenXmlCompositeElement that provides the underlying XML data for the SdtBlock.</param>
  public SdtBlock(DXW.SdtBlock openXmlElement): base(openXmlElement) { }

  private DXW.SdtBlock? _openXmlBlock => GetBackstageObject();

  /// <summary>
  /// Gets the hexadecimal identifier of the structured document tag, which is used to uniquely identify the SDT within the document.
  /// </summary>
  public HexInt? HexId => SdtProperties?.SdtId;

  /// <summary>
  /// Specifies the set of properties applied to this structured document tag.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.SdtBlock.SdtProperties))]
  public SdtProperties? SdtProperties
  {
    get => GetProperty<SdtProperties>(ref _SdtProperties, _openXmlBlock!.SdtProperties);
    set => SetProperty(ref _SdtProperties, value);
  }
  private SdtProperties? _SdtProperties;

  /// <summary>
  /// Specifies the properties applied to the physical character that delimits the end of a structured document tag.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.SdtBlock.SdtEndCharProperties))]
  public SdtEndCharProperties? SdtEndCharProperties
  {
    get => GetProperty<SdtEndCharProperties>(ref _SdtEndCharProperties, _openXmlBlock!.SdtEndCharProperties);
    set => SetProperty(ref _SdtEndCharProperties, value);
  }
  private SdtEndCharProperties? _SdtEndCharProperties;
}
