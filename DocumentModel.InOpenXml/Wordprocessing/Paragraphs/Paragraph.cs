namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents a paragraph element in a WordprocessingML document.
/// This class extends multiple content and collection Interop, providing properties for unique identification, revision tracking, spell checking, and paragraph formatting. Enables advanced management, revision, and formatting of paragraph content within the document.
/// </summary>
[DataContract]
[XmlRoot("Paragraph", Namespace = "DocumentModel.Wordprocessing")]
[OpenXmlType(typeof(DXW.Paragraph))]
[DirectAccess]
[ContentProperty(nameof(Items))]
public partial class Paragraph: ModelElement<DXW.Paragraph>, IHexIdentObject, IStoryContent, ITableCellContent, ISdtBlockContent,
  ICustomXmlBlockContent, ICommentContent, IBidirectionalContent
{

  private DXW.Paragraph? _openXmlParagraph => GetBackstageElement();

  /// <summary>
  /// Loads the paragraph data from the underlying OpenXmlCompositeElement, using the provided context if necessary.
  /// </summary>
  /// <param name="context">An optional context object for the load operation.</param>
  /// <returns>True if the data was successfully loaded; otherwise, false.</returns>
  public override bool LoadBackstageData(object? context) => LoadData(GetBackstageObject(context)!, context);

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
      SetBackstageObject(openXmlElement, "LoadData");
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
  [OpenXmlProperty(nameof(DXW.Paragraph.ParagraphId), DirectAccess = true)]
  public HexInt? ParagraphId
  {
    get => _ParagraphId ??= (HexInt?)GetProperty<HexInt?>(_openXmlParagraph!.ParagraphId);
    set => UpdateField(ref _ParagraphId, value, nameof(ParagraphId));
  }

  private HexInt? _ParagraphId;

  /// <summary>
  /// Version identifier for the paragraph. Values must be greater than 0 and less than 0x80000000. Requires <see cref = "ParagraphId"/>. Used for text identity across documents with the same docId.
  /// </summary>
  [OpenXmlProperty(nameof(DXW.Paragraph.TextId))]
  public HexInt? TextId
  {
    get => _TextId ??= (HexInt?)GetProperty<HexInt?>(_openXmlParagraph!.TextId);
    set => UpdateField(ref _TextId, value, nameof(TextId));
  }

  private HexInt? _TextId;

  /// <summary>
  /// Revision identifier for paragraph addition.
  /// </summary>
  [OpenXmlProperty(nameof(DXW.Paragraph.RsidParagraphAddition))]
  public HexInt? RsidParagraphAddition
  {
    get => _RsidParagraphAddition ??= (HexInt?)GetProperty<HexInt?>(_openXmlParagraph!.RsidParagraphAddition);
    set => UpdateField(ref _RsidParagraphAddition, value, nameof(RsidParagraphAddition));
  }

  private HexInt? _RsidParagraphAddition;

  /// <summary>
  /// Revision identifier for paragraph deletion.
  /// </summary>
  [OpenXmlProperty(nameof(DXW.Paragraph.RsidParagraphDeletion))]
  public HexInt? RsidParagraphDeletion
  {
    get => _RsidParagraphDeletion ??= (HexInt?)GetProperty<HexInt?>(_openXmlParagraph!.RsidParagraphDeletion);
    set => UpdateField(ref _RsidParagraphDeletion, value, nameof(RsidParagraphDeletion));
  }

  private HexInt? _RsidParagraphDeletion;

  /// <summary>
  /// Revision identifier for paragraph properties.
  /// </summary>
  [OpenXmlProperty(nameof(DXW.Paragraph.RsidParagraphProperties))]
  public HexInt? RsidParagraphProperties
  {
    get => _RsidParagraphProperties ??= (HexInt?)GetProperty<HexInt?>(_openXmlParagraph!.RsidParagraphProperties);
    set => UpdateField(ref _RsidParagraphProperties, value, nameof(RsidParagraphProperties));
  }

  private HexInt? _RsidParagraphProperties;

  /// <summary>
  /// Default revision identifier for runs within the paragraph.
  /// </summary>
  [OpenXmlProperty(nameof(DXW.Paragraph.RsidRunAdditionDefault))]
  public HexInt? RsidRunAdditionDefault
  {
    get => _RsidRunAdditionDefault ??= (HexInt?)GetProperty<HexInt?>(_openXmlParagraph!.RsidRunAdditionDefault);
    set => UpdateField(ref _RsidRunAdditionDefault, value, nameof(RsidRunAdditionDefault));
  }

  private HexInt? _RsidRunAdditionDefault;

  /// <summary>
  /// Revision identifier for paragraph glyph formatting.
  /// </summary>
  [OpenXmlProperty(nameof(DXW.Paragraph.RsidParagraphMarkRevision))]
  public HexInt? RsidParagraphMarkRevision
  {
    get => _RsidParagraphMarkRevision ??= (HexInt?)GetProperty<HexInt?>(_openXmlParagraph!.RsidParagraphMarkRevision);
    set => UpdateField(ref _RsidParagraphMarkRevision, value, nameof(RsidParagraphMarkRevision));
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
  [OpenXmlProperty(nameof(DXW.Paragraph.NoSpellError))]
  public bool? NoSpellError
  {
    get => _NoSpellError ??= (bool?)GetProperty<bool?>(_openXmlParagraph!.NoSpellError);
    set => UpdateField(ref _NoSpellError, value, nameof(NoSpellError));
  }

  private bool? _NoSpellError;

  /// <summary>
  /// Paragraph properties, specifying formatting and layout options for the paragraph.
  /// </summary>
  [OpenXmlProperty(nameof(DXW.Paragraph.ParagraphProperties))]
  public ParagraphProperties? ParagraphProperties
  {
    get => _ParagraphProperties ??= (ParagraphProperties?)GetProperty<ParagraphProperties?>(_openXmlParagraph?.ParagraphProperties);
    set => UpdateField(ref _ParagraphProperties, value, nameof(ParagraphProperties));
  }

  private ParagraphProperties? _ParagraphProperties;

  /// <summary>
  /// Collection of items.
  /// </summary>
  public ContentItemsCollection Items => _Items ??= new ContentItemsCollection(this, GetBackstageElement());

  private ContentItemsCollection? _Items;


  /// <summary>
  /// Adds a new ModelElement to the paragraph's items collection.
  /// </summary>
  /// <param name="element">The ModelElement to add to the paragraph's items collection.</param>
  public void Add(ModelElement element)
  {
    Items.AddModelElement(element);
  }

  /// <summary>
  /// Gets a collection of runs within the paragraph, providing access to all run elements contained in the paragraph's items.
  /// This property retrieves a collection of runs by filtering the items in the paragraph to include only those that are of type <see cref="DMW.Run"/>.
  /// </summary>
  [XmlIgnore]
  public DMW.Runs Runs => _Runs ??= new DMW.Runs(this, Items);

  private DMW.Runs? _Runs;

}