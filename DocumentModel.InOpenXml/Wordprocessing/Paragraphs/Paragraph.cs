namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents a paragraph element in a WordprocessingML document.
/// This class extends multiple content and collection Interop, providing properties for unique identification, revision tracking, spell checking, and paragraph formatting. Enables advanced management, revision, and formatting of paragraph content within the document.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.Accent</description></item>
/// <item><description>DocumentModel.Math.Bar</description></item>
/// <item><description>DocumentModel.Math.BorderBox</description></item>
/// <item><description>DocumentModel.Math.Box</description></item>
/// <item><description>DocumentModel.Math.Delimiter</description></item>
/// <item><description>DocumentModel.Math.EquationArray</description></item>
/// <item><description>DocumentModel.Math.Fraction</description></item>
/// <item><description>DocumentModel.Math.Function</description></item>
/// <item><description>DocumentModel.Math.GroupChar</description></item>
/// <item><description>DocumentModel.Math.LimitLower</description></item>
/// <item><description>DocumentModel.Math.LimitUpper</description></item>
/// <item><description>DocumentModel.Math.Matrix</description></item>
/// <item><description>DocumentModel.Math.Nary</description></item>
/// <item><description>DocumentModel.Math.OfficeMath</description></item>
/// <item><description>DocumentModel.Math.Paragraph</description></item>
/// <item><description>DocumentModel.Math.Phantom</description></item>
/// <item><description>DocumentModel.Math.PreSubSuper</description></item>
/// <item><description>DocumentModel.Math.Radical</description></item>
/// <item><description>DocumentModel.Math.Run</description></item>
/// <item><description>DocumentModel.Math.Subscript</description></item>
/// <item><description>DocumentModel.Math.SubSuperscript</description></item>
/// <item><description>DocumentModel.Math.Superscript</description></item>
/// <item><description>DocumentModel.Wordprocessing.BidirectionalEmbedding</description></item>
/// <item><description>DocumentModel.Wordprocessing.BidirectionalOverride</description></item>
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
/// <item><description>DocumentModel.Wordprocessing.Hyperlink</description></item>
/// <item><description>DocumentModel.Wordprocessing.MoveFromRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.MoveFromRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.MoveToRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.MoveToRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.ParagraphProperties</description></item>
/// <item><description>DocumentModel.Wordprocessing.PermEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.PermStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.ProofError</description></item>
/// <item><description>DocumentModel.Wordprocessing.Run</description></item>
/// <item><description>DocumentModel.Wordprocessing.SdtRun</description></item>
/// <item><description>DocumentModel.Wordprocessing.SimpleField</description></item>
/// <item><description>DocumentModel.Wordprocessing.SubDocumentReference</description></item>
/// </list>
/// </remarks>
[DataContract]
[XmlRoot("Paragraph", Namespace = "DocumentModel.Wordprocessing")]
[OpenXmlType(typeof(DXW.Paragraph))]
[ChildOf(typeof(AbstractBody<>))]
[ChildOf(typeof(Comment))]
[ChildOf(typeof(CustomXmlBlock))]
public partial class Paragraph: ModelElementWithItems<DXW.Paragraph>, IHexIdentObject, IStoryContent, IChildItem<TableCell>, ISdtBlockContent,
  ICustomXmlBlockContent, ICommentContent, IBidirectionalContent, IChildItem<Body>
{

  private DXW.Paragraph? _openXmlParagraph => GetBackstageObject();

  /// <summary>
  /// Loads the paragraph data from the underlying OpenXmlCompositeElement, using the provided context if necessary.
  /// </summary>
  /// <param name="context">An optional context object for the load operation.</param>
  /// <returns>True if the data was successfully loaded; otherwise, false.</returns>
  public override bool LoadBackstageData(object? context) => LoadData(GetBackstageObject()!, context);

  /// <summary>
  /// If this object has direct access to the underlying OpenXml element,
  /// this method is overridden to set up the updatable object with the provided OpenXmlCompositeElement.
  /// However, it does not perform any additional data loading, as the properties are accessed directly from the OpenXml element.
  /// </summary>
  /// <param name="openXmlElement">The OpenXmlCompositeElement that provides the underlying XML data for the Paragraph.</param>
  /// <param name="context">An optional context object for the load operation.</param>
  /// <returns>True if the data was successfully loaded; otherwise, false.</returns>
  public override bool LoadData(object openXmlElement, object? context)
  {
    if (HasDirectAccess)
    {
      SetBackstageObject(openXmlElement);
      return false;
    }
    return base.LoadData(openXmlElement, context);
  }

  /// <summary>
  /// Unique identifier for the paragraph, represented as a hexadecimal integer.
  /// This property is an alias for <see cref="ParagraphId"/> and provides a convenient way to access the paragraph's unique identifier in hexadecimal format.
  /// </summary>
  public HexInt? HexId => ParagraphId;

  /// <summary>
  /// Identifier for the paragraph, unique within the document part (except across Alternate Content blocks). Values must be greater than 0 and less than 0x80000000.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Paragraph.ParagraphId), DirectAccess = true)]
  public HexInt? ParagraphId
  {
    get => GetProperty(ref _ParagraphId, _openXmlParagraph!.ParagraphId);
    set => SetProperty(ref _ParagraphId, value);
  }
  private HexInt? _ParagraphId;

  /// <summary>
  /// Version identifier for the paragraph. Values must be greater than 0 and less than 0x80000000. Requires <see cref = "ParagraphId"/>. Used for text identity across documents with the same docId.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Paragraph.TextId))]
  public HexInt? TextId
  {
    get => GetProperty(ref _TextId, _openXmlParagraph!.TextId);
    set => SetProperty(ref _TextId, value);
  }
  private HexInt? _TextId;

  /// <summary>
  /// Revision identifier for paragraph addition.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Paragraph.RsidParagraphAddition))]
  public HexInt? RsidParagraphAddition
  {
    get => GetProperty(ref _RsidParagraphAddition, _openXmlParagraph!.RsidParagraphAddition);
    set => SetProperty(ref _RsidParagraphAddition, value);
  }
  private HexInt? _RsidParagraphAddition;

  /// <summary>
  /// Revision identifier for paragraph deletion.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Paragraph.RsidParagraphDeletion))]
  public HexInt? RsidParagraphDeletion
  {
    get => GetProperty(ref _RsidParagraphDeletion, _openXmlParagraph!.RsidParagraphDeletion);
    set => SetProperty(ref _RsidParagraphDeletion, value);
  }
  private HexInt? _RsidParagraphDeletion;

  /// <summary>
  /// Revision identifier for paragraph properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Paragraph.RsidParagraphProperties))]
  public HexInt? RsidParagraphProperties
  {
    get => GetProperty(ref _RsidParagraphProperties, _openXmlParagraph!.RsidParagraphProperties);
    set => SetProperty(ref _RsidParagraphProperties, value);
  }
  private HexInt? _RsidParagraphProperties;

  /// <summary>
  /// Default revision identifier for runs within the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Paragraph.RsidRunAdditionDefault))]
  public HexInt? RsidRunAdditionDefault
  {
    get => GetProperty(ref _RsidRunAdditionDefault, _openXmlParagraph!.RsidRunAdditionDefault);
    set => SetProperty(ref _RsidRunAdditionDefault, value);
  }
  private HexInt? _RsidRunAdditionDefault;

  /// <summary>
  /// Revision identifier for paragraph glyph formatting.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Paragraph.RsidParagraphMarkRevision))]
  public HexInt? RsidParagraphMarkRevision
  {
    get => GetProperty(ref _RsidParagraphMarkRevision, _openXmlParagraph!.RsidParagraphMarkRevision);
    set => SetProperty(ref _RsidParagraphMarkRevision, value);
  }
  private HexInt? _RsidParagraphMarkRevision;

  /// <summary>
  /// Indicates whether the text of the paragraph is free of detected spelling errors.
  /// <remarks>
  /// It acts as a performance and proofing flag for word processors like Microsoft Word,
  /// indicating that the application has already spell-checked the text and cleared it.
  /// 1 (or true) means that no spelling errors were detected in this paragraph.
  /// Word won't re-flag text in this paragraph with red squiggly lines unless the text is edited.
  /// 0 (or false) specifies that no spelling information is available (Default).
  /// The word processor will dynamically run its spell checker over the paragraph when the document is opened.
  /// </remarks>
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Paragraph.NoSpellError))]
  public bool? NoSpellError
  {
    get => GetProperty(ref _NoSpellError, _openXmlParagraph!.NoSpellError);
    set => SetProperty(ref _NoSpellError, value);
  }
  private bool? _NoSpellError;

  /// <summary>
  /// Paragraph properties, specifying formatting and layout options for the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Paragraph.ParagraphProperties))]
  public ParagraphProperties? ParagraphProperties
  {
    get
    {
      var result = GetProperty(ref _ParagraphProperties, _openXmlParagraph?.ParagraphProperties);
      //if (ParagraphId == 0x1A546394 && result!=null)
      //  result.BreakTest = true;
      return result;
    }
    set => SetProperty(ref _ParagraphProperties, value);
  }

  private ParagraphProperties? _ParagraphProperties;

  /// <summary>
  /// Gets a collection of runs within the paragraph, providing access to all run elements contained in the paragraph's items.
  /// This property retrieves a collection of runs by filtering the items in the paragraph to include only those that are of type <see cref="DMW.Run"/>.
  /// </summary>
  [XmlIgnore]
  public DMW.Runs Runs => _Runs ??= new DMW.Runs(this, Items);

  private DMW.Runs? _Runs;
}

