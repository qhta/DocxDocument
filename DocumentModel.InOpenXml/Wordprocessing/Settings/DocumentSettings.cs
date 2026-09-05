namespace DocumentModel.Wordprocessing;

/// <summary>
///   Specifies all document-level properties that affect the handling, behavior, and appearance of the current Wordprocessing document.
///   Provides access to settings for proofing, borders, custom XML, templates, protection, printing, captions, compatibility, styles, and more.
///   Enables advanced configuration and management of Wordprocessing document features.
/// </summary>
[OpenXmlType(typeof(DXW.Settings))]
[DataContract]
[XmlRoot("DocumentSettings", Namespace = "DocumentModel.Wordprocessing")]
[DirectAccess]
public sealed partial class DocumentSettings: ModelElement<DXW.Settings>
{
  /// <summary>
  /// Known properties that can be set in DocumentSettings.
  /// </summary>
  public static KnownProperties KnownProperties => _KnownProperties ??= new KnownProperties(typeof(DocumentSettings));
  private static KnownProperties? _KnownProperties;

  /// <summary>
  ///   Initializes a new instance of the <see cref = "DocumentSettings"/> class with default values.
  /// </summary>
  public DocumentSettings() { }

  /// <summary>
  ///   Initializes a new instance of the <see cref = "DocumentSettings"/> class and attaches it to the specified Wordprocessing document model.
  /// </summary>
  /// <param name = "document">The Wordprocessing document model to attach to.</param>
  public DocumentSettings(Wordprocessing.Document document)
  {
    if (document.WordprocessingDocument != null)
      Attach(document.WordprocessingDocument);
  }

  /// <summary>
  ///   Attaches this instance to the specified Wordprocessing document and loads data from the document's settings part.
  /// </summary>
  /// <param name = "wordprocessingDocument">The document to attach to.</param>
  public override void Attach(DXPP.WordprocessingDocument wordprocessingDocument)
  {
    base.Attach(wordprocessingDocument);
    var documentSettings = wordprocessingDocument.GetDocumentSettings();
    SetBackstageObject(documentSettings, "AttachAndLoad");
  }

  /// <summary>
  /// Information about the parameters of the grammar checking performed on the contents of the current document.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:activeWritingStyle
  /// </remarks>
  [MultiCategory("Proofing")]
  [DataMember]
  [OpenXmlElementCollection(typeof(DXW.ActiveWritingStyle), Order = 22)]
  public ActiveWritingStyles ActiveWritingStyles
  {
    get => _ActiveWritingStyles ??= new ActiveWritingStyles(this, GetBackstageElement());
    set => UpdateField(ref _ActiveWritingStyles, value, nameof(ActiveWritingStyles));
  }
  private ActiveWritingStyles? _ActiveWritingStyles;

  /// <summary>
  /// Specifies that paragraph and table borders shall be adjusted to align with page borders if spacing is less than or equal to 10.5 points.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:alignBordersAndEdges
  /// </remarks>
  [MultiCategory("Page layout")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.AlignBorderAndEdges), Order = 16)]
  public bool? AlignBorderAndEdges
  {
    get => GetElement<bool?, DXW.AlignBorderAndEdges>(ref _AlignBorderAndEdges, GetBackstageElement());
    set => UpdateField(ref _AlignBorderAndEdges, value, nameof(AlignBorderAndEdges));
  }
  private bool? _AlignBorderAndEdges;

  /// <summary>
  /// Specifies whether custom XML markup with no associated namespace is treated as an error and moved into a special error namespace.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:alwaysMergeEmptyNamespace
  /// </remarks>
  [MultiCategory("CustomXml")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.AlwaysMergeEmptyNamespace), Order = 76)]
  public bool? AlwaysMergeEmptyNamespace
  {
    get => GetElement<bool?, DXW.AlwaysMergeEmptyNamespace>(ref _AlwaysMergeEmptyNamespace, GetBackstageElement());
    set => UpdateField(ref _AlwaysMergeEmptyNamespace, value, nameof(AlwaysMergeEmptyNamespace));
  }
  private bool? _AlwaysMergeEmptyNamespace;

  /// <summary>
  /// Specifies that custom XML elements always show placeholder text when they contain no run content.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:alwaysShowPlaceholderText
  /// </remarks>
  [MultiCategory("CustomXml")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.AlwaysShowPlaceholderText), Order = 70)]
  public bool? AlwaysShowPlaceholderText
  {
    get => GetElement<bool?, DXW.AlwaysShowPlaceholderText>(ref _AlwaysShowPlaceholderText, GetBackstageElement());
    set => UpdateField(ref _AlwaysShowPlaceholderText, value, nameof(AlwaysShowPlaceholderText));
  }
  private bool? _AlwaysShowPlaceholderText;

  /// <summary>
  /// Specifies the custom XML schemas to be associated with this document when loaded.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:attachedSchema
  /// </remarks>
  [MultiCategory("CustomXml")]
  [DataMember]
  [OpenXmlElementCollection(typeof(DXW.AttachedSchema), Order = 84
  )]
  public AttachedSchemas? AttachedSchemas
  {
    get => _AttachedSchemas ??= new AttachedSchemas(this, GetBackstageElement());
    set => UpdateField(ref _AttachedSchemas, value, nameof(AttachedSchemas));
  }
  private AttachedSchemas? _AttachedSchemas;

  /// <summary>
  /// Specifies the location of a document template to be attached to the current document.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:attachedTemplate
  /// </remarks>
  [MultiCategory("Template")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.AttachedTemplate), Order = 25)]
  public AttachedTemplate? AttachedTemplate
  {
    get => GetElement<AttachedTemplate?, DXW.AttachedTemplate>(ref _AttachedTemplate, GetBackstageElement());
    set => UpdateField(ref _AttachedTemplate, value, nameof(AttachedTemplate));
  }
  private AttachedTemplate? _AttachedTemplate;

  /// <summary>
  /// Specifies whether automatically applied formatting can override formatting protection.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:autoFormatOverride
  /// </remarks>
  [MultiCategory("Protection")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.AutoFormatOverride), Order = 36)]
  public bool? AutoFormatOverride
  {
    get => GetElement<bool?, DXW.AutoFormatOverride>(ref _AutoFormatOverride, GetBackstageElement());
    set => UpdateField(ref _AutoFormatOverride, value, nameof(AutoFormatOverride));
  }
  private bool? _AutoFormatOverride;

  /// <summary>
  /// Specifies whether the document should automatically be hyphenated by the hosting application.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:autoHyphenation
  /// </remarks>
  [MultiCategory("Hyphenation")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.AutoHyphenation), Order = 40)]
  public bool? AutoHyphenation
  {
    get => GetElement<bool?, DXW.AutoHyphenation>(ref _AutoHyphenation, GetBackstageElement());
    set => UpdateField(ref _AutoHyphenation, value, nameof(AutoHyphenation));
  }
  private bool? _AutoHyphenation;

  /// <summary>
  /// Specifies if the document should be printed as signatures for booklet binding.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:bookFoldPrinting
  /// </remarks>
  [MultiCategory("Printing")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.BookFoldPrinting), Order = 50)]
  public bool? BookFoldPrinting
  {
    get => GetElement<bool?, DXW.BookFoldPrinting>(ref _BookFoldPrinting, GetBackstageElement());
    set => UpdateField(ref _BookFoldPrinting, value, nameof(BookFoldPrinting));
  }
  private bool? _BookFoldPrinting;

  /// <summary>
  /// Specifies the number of pages to be included in each booklet when printing signatures.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:bookFoldPrintingSheets
  /// </remarks>
  [MultiCategory("Printing")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.BookFoldPrintingSheets), Order = 51)]
  public short? BookFoldPrintingSheets
  {
    get => GetElement<short?, DXW.BookFoldPrintingSheets>(ref _BookFoldPrintingSheets, GetBackstageElement());
    set => UpdateField(ref _BookFoldPrintingSheets, value, nameof(BookFoldPrintingSheets));
  }
  private short? _BookFoldPrintingSheets;

  /// <summary>
  /// Specifies if pages are to be printed as signatures in reverse order.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:bookFoldRevPrinting
  /// </remarks>
  [MultiCategory("Printing")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.BookFoldReversePrinting), Order = 49)]
  public bool? BookFoldReversePrinting
  {
    get => GetElement<bool?, DXW.BookFoldReversePrinting>(ref _BookFoldReversePrinting, GetBackstageElement());
    set => UpdateField(ref _BookFoldReversePrinting, value, nameof(BookFoldReversePrinting));
  }
  private bool? _BookFoldReversePrinting;

  /// <summary>
  /// Specifies that the page border should not surround contents of the footer.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:bordersDoNotSurroundFooter
  /// </remarks>
  [MultiCategory("Page layout")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.BordersDoNotSurroundFooter), Order = 18)]
  public bool? BordersDoNotSurroundFooter
  {
    get => GetElement<bool?, DXW.BordersDoNotSurroundFooter>(ref _BordersDoNotSurroundFooter, GetBackstageElement());
    set => UpdateField(ref _BordersDoNotSurroundFooter, value, nameof(BordersDoNotSurroundFooter));
  }
  private bool? _BordersDoNotSurroundFooter;

  /// <summary>
  /// Specifies that the page border should not surround contents of the header.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:bordersDoNotSurroundHeader
  /// </remarks>
  [MultiCategory("Page layout")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.BordersDoNotSurroundHeader), Order = 17)]
  public bool? BordersDoNotSurroundHeader
  {
    get => GetElement<bool?, DXW.BordersDoNotSurroundHeader>(ref _BordersDoNotSurroundHeader, GetBackstageElement());
    set => UpdateField(ref _BordersDoNotSurroundHeader, value, nameof(BordersDoNotSurroundHeader));
  }
  private bool? _BordersDoNotSurroundHeader;

  /// <summary>
  /// Information about captions in the document.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:captions
  /// </remarks>
  [MultiCategory("Captions")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.Captions), Order = 90)]
  public Captions? Captions
  {
    get => GetElement<Captions?, DXW.Captions>(ref _Captions, GetBackstageElement());
    set => UpdateField(ref _Captions, value, nameof(Captions));
  }
  private Captions? _Captions;

  /// <summary>
  /// Specifies how full-width characters should be compressed to remove additional whitespace.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:characterSpacingControl
  /// </remarks>
  [MultiCategory("Wordprocessing")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.CharacterSpacingControl), Order = 61)]
  public CharacterSpacing? CharacterSpacingControl
  {
    get => GetElement<CharacterSpacing?, DXW.CharacterSpacingControl>(ref _CharacterSpacingControl, GetBackstageElement());
    set => UpdateField(ref _CharacterSpacingControl, value, nameof(CharacterSpacingControl));
  }
  private CharacterSpacing? _CharacterSpacingControl;

  /// <summary>
  /// Specifies the paragraph style to be applied to automatically created paragraphs with no other style.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:clickAndTypeStyle
  /// </remarks>
  [MultiCategory("Styling")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.ClickAndTypeStyle), Order = 46)]
  public string? ClickAndTypeStyle
  {
    get => GetElement<string?, DXW.ClickAndTypeStyle>(ref _ClickAndTypeStyle, GetBackstageElement());
    set => UpdateStringField(ref _ClickAndTypeStyle, value, nameof(ClickAndTypeStyle));
  }
  private string? _ClickAndTypeStyle;

  /// <summary>
  /// Specifies the theme color mapping for the document.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:clrSchemeMapping
  /// </remarks>
  [MultiCategory("Conformance")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.ColorSchemeMapping), Order = 86)]
  public ColorSchemeMapping? ColorSchemeMapping
  {
    get => GetElement<ColorSchemeMapping?, DXW.ColorSchemeMapping>(ref _ColorSchemeMapping, GetBackstageElement());
    set => UpdateField(ref _ColorSchemeMapping, value, nameof(ColorSchemeMapping));
  }
  private ColorSchemeMapping? _ColorSchemeMapping;

  /// <summary>
  /// Specifies the maximum number of consecutive lines ending with a hyphen.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:consecutiveHyphenLimit
  /// </remarks>
  [MultiCategory("Hyphenation")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.ConsecutiveHyphenLimit), Order = 41)]
  public ushort? ConsecutiveHyphenLimit
  {
    get => GetElement<ushort?, DXW.ConsecutiveHyphenLimit>(ref _ConsecutiveHyphenLimit, GetBackstageElement());
    set => UpdateField(ref _ConsecutiveHyphenLimit, value, nameof(ConsecutiveHyphenLimit));
  }
  private ushort? _ConsecutiveHyphenLimit;

  /// <summary>
  /// Specifies the character to be interpreted as the radix point in fields.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:decimalSymbol
  /// </remarks>
  [MultiCategory("Conformance")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.DecimalSymbol), Order = 95)]
  public string? DecimalSymbol
  {
    get => GetElement<string?, DXW.DecimalSymbol>(ref _DecimalSymbol, GetBackstageElement());
    set => UpdateStringField(ref _DecimalSymbol, value, nameof(DecimalSymbol));
  }
  private string? _DecimalSymbol;

  /// <summary>
  /// Specifies the table style to be automatically applied to newly inserted tables.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:defaultTableStyle
  /// </remarks>
  [MultiCategory("Styling")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.DefaultTableStyle), Order = 47)]
  public string? DefaultTableStyle
  {
    get => GetElement<string?, DXW.DefaultTableStyle>(ref _DefaultTableStyle, GetBackstageElement());
    set => UpdateStringField(ref _DefaultTableStyle, value, nameof(DefaultTableStyle));
  }
  private string? _DefaultTableStyle;

  /// <summary>
  /// Specifies the multiplier for automatic tab stops in the document.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:defaultTabStop
  /// </remarks>
  [MultiCategory("Conformance")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.DefaultTabStop), Order = 39)]
  [MaxValue(Int16.MaxValue)]
  public Twips? DefaultTabStop
  {
    get => GetElement<Twips?, DXW.DefaultTabStop>(ref _DefaultTabStop, GetBackstageElement());
    set => UpdateField(ref _DefaultTabStop, value, nameof(DefaultTabStop));
  }
  private Twips? _DefaultTabStop;


  /// <summary>
  /// Specifies whether background images and colors are displayed in print layout view.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:displayBackgroundShape
  /// </remarks>
  [MultiCategory("View")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.DisplayBackgroundShape), Order = 7)]
  public bool? DisplayBackgroundShape
  {
    get => GetElement<bool?, DXW.DisplayBackgroundShape>(ref _DisplayBackgroundShape, GetBackstageElement());
    set => UpdateField(ref _DisplayBackgroundShape, value, nameof(DisplayBackgroundShape));
  }
  private bool? _DisplayBackgroundShape;

  /// <summary>
  /// Specifies the number of horizontal grid units allowed between visible horizontal drawing grid lines.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:displayHorizontalDrawingGridEvery
  /// </remarks>
  [MultiCategory("Document grid")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.DisplayHorizontalDrawingGrid), Order = 54)]
  public int? DisplayHorizontalDrawingGrid
  {
    get => GetElement<int?, DXW.DisplayHorizontalDrawingGrid>(ref _DisplayHorizontalDrawingGrid, GetBackstageElement());
    set => UpdateField(ref _DisplayHorizontalDrawingGrid, value, nameof(DisplayHorizontalDrawingGrid));
  }
  private int? _DisplayHorizontalDrawingGrid;

  /// <summary>
  /// Specifies the number of vertical grid units allowed between visible vertical drawing grid lines.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:displayVerticalDrawingGridEvery
  /// </remarks>
  [MultiCategory("Document grid")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.DisplayVerticalDrawingGrid), Order = 55)]
  public int? DisplayVerticalDrawingGrid
  {
    get => GetElement<int?, DXW.DisplayVerticalDrawingGrid>(ref _DisplayVerticalDrawingGrid, GetBackstageElement());
    set => UpdateField(ref _DisplayVerticalDrawingGrid, value, nameof(DisplayVerticalDrawingGrid));
  }
  private int? _DisplayVerticalDrawingGrid;

  /// <summary>
  /// Specifies the set of document protection restrictions applied to the document.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:documentProtection
  /// </remarks>
  [MultiCategory("Protection")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.DocumentProtection), Order = 35)]
  public DocumentProtection? DocumentProtection
  {
    get => GetElement<DocumentProtection?, DXW.DocumentProtection>(ref _DocumentProtection, GetBackstageElement());
    set => UpdateField(ref _DocumentProtection, value, nameof(DocumentProtection));
  }
  private DocumentProtection? _DocumentProtection;

  /// <summary>
  /// Specifies the classification of the document for customized UI and formatting behaviors.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:documentType
  /// </remarks>
  [MultiCategory("Conformance")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.DocumentType), Order = 29)]
  public DocumentType? DocumentType
  {
    get => GetElement<DocumentType?, DXW.DocumentType>(ref _DocumentType, GetBackstageElement());
    set => UpdateField(ref _DocumentType, value, nameof(DocumentType));
  }
  private DocumentType? _DocumentType;

  /// <summary>
  /// Specifies that pictures shall not automatically be compressed when saving the document.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:doNotAutoCompressPictures
  /// </remarks>
  [MultiCategory("Images")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoNotAutoCompressPictures), Order = 88)]
  public bool? DoNotAutoCompressPictures
  {
    get => GetElement<bool?, DXW.DoNotAutoCompressPictures>(ref _DoNotAutoCompressPictures, GetBackstageElement());
    set => UpdateField(ref _DoNotAutoCompressPictures, value, nameof(DoNotAutoCompressPictures));
  }
  private bool? _DoNotAutoCompressPictures;

  /// <summary>
  /// Specifies whether a visual cue should be displayed around invalid custom XML markup.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:doNotDemarcateInvalidXml
  /// </remarks>
  [MultiCategory("CustomXml")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoNotDemarcateInvalidXml), Order = 71)]
  public bool? DoNotDemarcateInvalidXml
  {
    get => GetElement<bool?, DXW.DoNotDemarcateInvalidXml>(ref _DoNotDemarcateInvalidXml, GetBackstageElement());
    set => UpdateField(ref _DoNotDemarcateInvalidXml, value, nameof(DoNotDemarcateInvalidXml));
  }
  private bool? _DoNotDemarcateInvalidXml;

  /// <summary>
  /// Specifies whether header and footer contents are displayed in print layout view.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:doNotDisplayPageBoundaries
  /// </remarks>
  [MultiCategory("View")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoNotDisplayPageBoundaries), Order = 6)]
  public bool? DoNotDisplayPageBoundaries
  {
    get => GetElement<bool?, DXW.DoNotDisplayPageBoundaries>(ref _DoNotDisplayPageBoundaries, GetBackstageElement());
    set => UpdateField(ref _DoNotDisplayPageBoundaries, value, nameof(DoNotDisplayPageBoundaries));
  }
  private bool? _DoNotDisplayPageBoundaries;

  /// <summary>
  /// Specifies whether words in all capital letters shall be hyphenated.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:doNotHyphenateCaps
  /// </remarks>
  [MultiCategory("Hyphenation")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoNotHyphenateCaps), Order = 43)]
  public bool? DoNotHyphenateCaps
  {
    get => GetElement<bool?, DXW.DoNotHyphenateCaps>(ref _DoNotHyphenateCaps, GetBackstageElement());
    set => UpdateField(ref _DoNotHyphenateCaps, value, nameof(DoNotHyphenateCaps));
  }
  private bool? _DoNotHyphenateCaps;

  /// <summary>
  /// Specifies if content in text boxes, footnotes, and endnotes is excluded from document statistics.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:doNotIncludeSubdocsInStats
  /// </remarks>
  [MultiCategory("Conformance")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoNotIncludeSubdocsInStats), Order = 87)]
  public bool? DoNotIncludeSubdocsInStats
  {
    get => GetElement<bool?, DXW.DoNotIncludeSubdocsInStats>(ref _DoNotIncludeSubdocsInStats, GetBackstageElement());
    set => UpdateField(ref _DoNotIncludeSubdocsInStats, value, nameof(DoNotIncludeSubdocsInStats));
  }
  private bool? _DoNotIncludeSubdocsInStats;

  /// <summary>
  /// Specifies whether a visual cue should be displayed around form fields.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:doNotShadeFormData
  /// </remarks>
  [MultiCategory("Conformance")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoNotShadeFormData), Order = 59)]
  public bool? DoNotShadeFormData
  {
    get => GetElement<bool?, DXW.DoNotShadeFormData>(ref _DoNotShadeFormData, GetBackstageElement());
    set => UpdateField(ref _DoNotShadeFormData, value, nameof(DoNotShadeFormData));
  }
  private bool? _DoNotShadeFormData;

  /// <summary>
  /// Specifies that formatting revisions are not tracked when trackRevisions is turned on.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:doNotTrackFormatting
  /// </remarks>
  [MultiCategory("Tracking")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoNotTrackFormatting), Order = 34)]
  public bool? DoNotTrackFormatting
  {
    get => GetElement<bool?, DXW.DoNotTrackFormatting>(ref _DoNotTrackFormatting, GetBackstageElement());
    set => UpdateField(ref _DoNotTrackFormatting, value, nameof(DoNotTrackFormatting));
  }
  private bool? _DoNotTrackFormatting;

  /// <summary>
  /// Specifies that moves are not tracked as revisions when trackRevisions is turned on.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:doNotTrackMoves
  /// </remarks>
  [MultiCategory("Tracking")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoNotTrackMoves), Order = 33)]
  public bool? DoNotTrackMoves
  {
    get => GetElement<bool?, DXW.DoNotTrackMoves>(ref _DoNotTrackMoves, GetBackstageElement());
    set => UpdateField(ref _DoNotTrackMoves, value, nameof(DoNotTrackMoves));
  }
  private bool? _DoNotTrackMoves;

  /// <summary>
  /// Specifies that the top-left corner of the page is not used as the origin for the drawing grid.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:doNotUseMarginsForDrawingGridOrigin
  /// </remarks>
  [MultiCategory("Document grid")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoNotUseMarginsForDrawingGridOrigin), Order = 56)]
  public bool? DoNotUseMarginsForDrawingGridOrigin
  {
    get => GetElement<bool?, DXW.DoNotUseMarginsForDrawingGridOrigin>(ref _DoNotUseMarginsForDrawingGridOrigin, GetBackstageElement());
    set => UpdateField(ref _DoNotUseMarginsForDrawingGridOrigin, value, nameof(DoNotUseMarginsForDrawingGridOrigin));
  }
  private bool? _DoNotUseMarginsForDrawingGridOrigin;

  /// <summary>
  /// Specifies that custom XML markup is not validated against schemas.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:doNotValidateAgainstSchema
  /// </remarks>
  [MultiCategory("CustomXml")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoNotValidateAgainstSchema), Order = 67)]
  public bool? DoNotValidateAgainstSchema
  {
    get => GetElement<bool?, DXW.DoNotValidateAgainstSchema>(ref _DoNotValidateAgainstSchema, GetBackstageElement());
    set => UpdateField(ref _DoNotValidateAgainstSchema, value, nameof(DoNotValidateAgainstSchema));
  }
  private bool? _DoNotValidateAgainstSchema;

  /// <summary>
  /// Specifies the origin for horizontal gridlines used by the drawing grid.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:drawingGridHorizontalOrigin
  /// </remarks>
  [MultiCategory("Document grid")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.DrawingGridHorizontalOrigin), Order = 57)]
  public Twips? DrawingGridHorizontalOrigin
  {
    get => GetElement<Twips?, DXW.DrawingGridHorizontalOrigin>(ref _DrawingGridHorizontalOrigin, GetBackstageElement());
    set => UpdateField(ref _DrawingGridHorizontalOrigin, value, nameof(DrawingGridHorizontalOrigin));
  }
  private Twips? _DrawingGridHorizontalOrigin;

  /// <summary>
  /// Specifies the width of horizontal grid units in the document.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:drawingGridHorizontalSpacing
  /// </remarks>
  [MultiCategory("Document grid")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.DrawingGridHorizontalSpacing), Order = 52)]
  public Twips? DrawingGridHorizontalSpacing
  {
    get => GetElement<Twips?, DXW.DrawingGridHorizontalSpacing>(ref _DrawingGridHorizontalSpacing, GetBackstageElement());
    set => UpdateField(ref _DrawingGridHorizontalSpacing, value, nameof(DrawingGridHorizontalSpacing));
  }
  private Twips? _DrawingGridHorizontalSpacing;

  /// <summary>
  /// Specifies the origin for vertical gridlines used by the drawing grid.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:drawingGridVerticalOrigin
  /// </remarks>
  [MultiCategory("Document grid")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.DrawingGridVerticalOrigin), Order = 58)]
  public Twips? DrawingGridVerticalOrigin
  {
    get => GetElement<Twips?, DXW.DrawingGridVerticalOrigin>(ref _DrawingGridVerticalOrigin, GetBackstageElement());
    set => UpdateField(ref _DrawingGridVerticalOrigin, value, nameof(DrawingGridVerticalOrigin));
  }
  private Twips? _DrawingGridVerticalOrigin;

  /// <summary>
  /// Specifies the width of vertical grid units in the document.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:drawingGridVerticalSpacing
  /// </remarks>
  [MultiCategory("Document grid")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.DrawingGridVerticalSpacing), Order = 53)]
  public Twips? DrawingGridVerticalSpacing
  {
    get => GetElement<Twips?, DXW.DrawingGridVerticalSpacing>(ref _DrawingGridVerticalSpacing, GetBackstageElement());
    set => UpdateField(ref _DrawingGridVerticalSpacing, value, nameof(DrawingGridVerticalSpacing));
  }
  private Twips? _DrawingGridVerticalSpacing;

  /// <summary>
  /// Specifies that system fonts are embedded when font embedding is enabled.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:embedSystemFonts
  /// </remarks>
  [MultiCategory("Fonts")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.EmbedSystemFonts), Order = 12)]
  public bool? EmbedSystemFonts
  {
    get => GetElement<bool?, DXW.EmbedSystemFonts>(ref _EmbedSystemFonts, GetBackstageElement());
    set => UpdateField(ref _EmbedSystemFonts, value, nameof(EmbedSystemFonts));
  }
  private bool? _EmbedSystemFonts;

  /// <summary>
  /// Specifies that fonts in use are embedded when the document is saved.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:embedTrueTypeFonts
  /// </remarks>
  [MultiCategory("Fonts")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.EmbedTrueTypeFonts), Order = 11)]
  public bool? EmbedTrueTypeFonts
  {
    get => GetElement<bool?, DXW.EmbedTrueTypeFonts>(ref _EmbedTrueTypeFonts, GetBackstageElement());
    set => UpdateField(ref _EmbedTrueTypeFonts, value, nameof(EmbedTrueTypeFonts));
  }
  private bool? _EmbedTrueTypeFonts;

  /// <summary>
  /// Specifies the endnote properties for the document.
  /// </summary>
  [MultiCategory("Footnotes and endnotes")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.EndnoteDocumentWideProperties), Order = 79)]
  public EndnoteDocumentWideProperties? EndnoteDocumentWideProperties
  {
    get => GetElement<EndnoteDocumentWideProperties?, DXW.EndnoteDocumentWideProperties>(ref _EndnoteDocumentWideProperties, GetBackstageElement());
    set => UpdateField(ref _EndnoteDocumentWideProperties, value, nameof(EndnoteDocumentWideProperties));
  }
  private EndnoteDocumentWideProperties? _EndnoteDocumentWideProperties;

  /// <summary>
  /// Specifies whether sections have different headers and footers for even and odd pages.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:evenAndOddHeaders
  /// </remarks>
  [MultiCategory("Pagination")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.EvenAndOddHeaders), Order = 48)]
  public bool? EvenAndOddHeaders
  {
    get => GetElement<bool?, DXW.EvenAndOddHeaders>(ref _EvenAndOddHeaders, GetBackstageElement());
    set => UpdateField(ref _EvenAndOddHeaders, value, nameof(EvenAndOddHeaders));
  }
  private bool? _EvenAndOddHeaders;

  /// <summary>
  /// Specifies the footnote properties for the document.
  /// </summary>
  [MultiCategory("Footnotes and endnotes")]
  [ OpenXmlElement(typeof(DXW.FootnoteDocumentWideProperties), Order = 78)]
  public FootnoteDocumentWideProperties? FootnoteDocumentWideProperties
  {
    get => GetElement<FootnoteDocumentWideProperties?, DXW.FootnoteDocumentWideProperties>(ref _FootnoteDocumentWideProperties, GetBackstageElement());
    set => UpdateField(ref _FootnoteDocumentWideProperties, value, nameof(FootnoteDocumentWideProperties));
  }
  private FootnoteDocumentWideProperties? _FootnoteDocumentWideProperties;

  /// <summary>
  /// Specifies that the document can be upgraded and is not limited to earlier word processing formats.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:forceUpgrade
  /// </remarks>
  [MultiCategory("Conformance")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.ForceUpgrade), Order = 89)]
  public bool? ForceUpgrade
  {
    get => _ForceUpgrade ??= GetElement<bool?, DXW.ForceUpgrade>(ref _ForceUpgrade, GetBackstageElement()) ?? false;
    set => UpdateField(ref _ForceUpgrade, value, nameof(ForceUpgrade));
  }
  private bool? _ForceUpgrade;

  /// <summary>
  /// Specifies that the document was last saved while placeholder text of all structured document tags was being edited.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:formsDesign
  /// </remarks>
  [MultiCategory("Forms")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.FormsDesign), Order = 24)]
  public bool? FormsDesign
  {
    get => GetElement<bool?, DXW.FormsDesign>(ref _FormsDesign, GetBackstageElement());
    set => UpdateField(ref _FormsDesign, value, nameof(FormsDesign));
  }
  private bool? _FormsDesign;

  /// <summary>
  /// Specifies that the gutter is positioned at the top of the document's pages.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:gutterAtTop
  /// </remarks>
  [MultiCategory("Printing")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.GutterAtTop), Order = 19)]
  public bool? GutterAtTop
  {
    get => GetElement<bool?, DXW.GutterAtTop>(ref _GutterAtTop, GetBackstageElement());
    set => UpdateField(ref _GutterAtTop, value, nameof(GutterAtTop));
  }
  private bool? _GutterAtTop;

  /// <summary>
  /// Specifies whether a visual cue should be displayed around grammatical errors.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:hideGrammaticalErrors
  /// </remarks>
  [MultiCategory("Proofing")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.HideGrammaticalErrors), Order = 21)]
  public bool? HideGrammaticalErrors
  {
    get => GetElement<bool?, DXW.HideGrammaticalErrors>(ref _HideGrammaticalErrors, GetBackstageElement());
    set => UpdateField(ref _HideGrammaticalErrors, value, nameof(HideGrammaticalErrors));
  }
  private bool? _HideGrammaticalErrors;

  /// <summary>
  /// Specifies whether a visual cue should be displayed around spelling errors.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:hideSpellingErrors
  /// </remarks>
  [MultiCategory("Proofing")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.HideSpellingErrors), Order = 20)]
  public bool? HideSpellingErrors
  {
    get => GetElement<bool?, DXW.HideSpellingErrors>(ref _HideSpellingErrors, GetBackstageElement());
    set => UpdateField(ref _HideSpellingErrors, value, nameof(HideSpellingErrors));
  }
  private bool? _HideSpellingErrors;

  /// <summary>
  /// Specifies the hyphenation zone used for automatic or manual hyphenation.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:hyphenationZone
  /// </remarks>
  [MultiCategory("Hyphenation")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.HyphenationZone), Order = 42)]
  public Twips? HyphenationZone
  {
    get => GetElement<Twips?, DXW.HyphenationZone>(ref _HyphenationZone, GetBackstageElement());
    set => UpdateField(ref _HyphenationZone, value, nameof(HyphenationZone));
  }
  private Twips? _HyphenationZone;

  /// <summary>
  /// Specifies that only leaf custom XML elements are validated against schemas.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:ignoreMixedContent
  /// </remarks>
  [MultiCategory("CustomXml")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.IgnoreMixedContent), Order = 69)]
  public bool? IgnoreMixedContent
  {
    get => GetElement<bool?, DXW.IgnoreMixedContent>(ref _IgnoreMixedContent, GetBackstageElement());
    set => UpdateField(ref _IgnoreMixedContent, value, nameof(IgnoreMixedContent));
  }
  private bool? _IgnoreMixedContent;

  /// <summary>
  /// Specifies that styles are updated to match the attached template when the document is opened.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:linkStyles
  /// </remarks>
  [MultiCategory("Styling")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.LinkStyles), Order = 26)]
  public bool? LinkStyles
  {
    get => GetElement<bool?, DXW.LinkStyles>(ref _LinkStyles, GetBackstageElement());
    set => UpdateField(ref _LinkStyles, value, nameof(LinkStyles));
  }
  private bool? _LinkStyles;

  /// <summary>
  /// Specifies the character used as a list item separator in fields.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:listSeparator
  /// </remarks>
  [MultiCategory("Conformance")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.ListSeparator), Order = 96)]
  public string? ListSeparator
  {
    get => GetElement<string?, DXW.ListSeparator>(ref _ListSeparator, GetBackstageElement());
    set => UpdateStringField(ref _ListSeparator, value, nameof(ListSeparator));
  }
  private string? _ListSeparator;

  /// <summary>
  /// Specifies that left and right margins are swapped on every second page.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:mirrorMargins
  /// </remarks>
  [MultiCategory("Pagination")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.MirrorMargins), Order = 15)]
  public bool? MirrorMargins
  {
    get => GetElement<bool?, DXW.MirrorMargins>(ref _MirrorMargins, GetBackstageElement());
    set => UpdateField(ref _MirrorMargins, value, nameof(MirrorMargins));
  }
  private bool? _MirrorMargins;

  /// <summary>
  /// Specifies the set of characters restricted from ending a line for custom line breaking logic.
  /// </summary>
  [MultiCategory("Multilanguage")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.NoLineBreaksAfterKinsoku), Order = 64)]
  public NoLineBreaksAfterKinsoku? NoLineBreaksAfterKinsoku
  {
    get => GetElement<NoLineBreaksAfterKinsoku?, DXW.NoLineBreaksAfterKinsoku>(ref _NoLineBreaksAfterKinsoku, GetBackstageElement());
    set => UpdateField(ref _NoLineBreaksAfterKinsoku, value, nameof(NoLineBreaksAfterKinsoku));
  }
  private NoLineBreaksAfterKinsoku? _NoLineBreaksAfterKinsoku;

  /// <summary>
  /// Specifies the set of characters restricted from beginning a new line for custom line breaking logic.
  /// </summary>
  [MultiCategory("Multilanguage")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.NoLineBreaksBeforeKinsoku), Order = 65)]
  public NoLineBreaksBeforeKinsoku? NoLineBreaksBeforeKinsoku
  {
    get => GetElement<NoLineBreaksBeforeKinsoku?, DXW.NoLineBreaksBeforeKinsoku>(ref _NoLineBreaksBeforeKinsoku, GetBackstageElement());
    set => UpdateField(ref _NoLineBreaksBeforeKinsoku, value, nameof(NoLineBreaksBeforeKinsoku));
  }
  private NoLineBreaksBeforeKinsoku? _NoLineBreaksBeforeKinsoku;

  /// <summary>
  /// Specifies that punctuation characters are not kerned when kerning is enabled.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:noPunctuationKerning
  /// </remarks>
  [MultiCategory("Conformance")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.NoPunctuationKerning), Order = 60)]
  public bool? NoPunctuationKerning
  {
    get => GetElement<bool?, DXW.NoPunctuationKerning>(ref _NoPunctuationKerning, GetBackstageElement());
    set => UpdateField(ref _NoPunctuationKerning, value, nameof(NoPunctuationKerning));
  }
  private bool? _NoPunctuationKerning;

  /// <summary>
  /// Specifies that only WordprocessingML form fields are printed, suppressing all other content.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:printFormsData
  /// </remarks>
  [MultiCategory("Printing")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.PrintFormsData), Order = 10)]
  public bool? PrintFormsData
  {
    get => GetElement<bool?, DXW.PrintFormsData>(ref _PrintFormsData, GetBackstageElement());
    set => UpdateField(ref _PrintFormsData, value, nameof(PrintFormsData));
  }
  private bool? _PrintFormsData;

  /// <summary>
  /// Specifies that fractional character widths are used when printing the document.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:printFractionalCharacterWidth
  /// </remarks>
  [MultiCategory("Printing")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.PrintFractionalCharacterWidth), Order = 9)]
  public bool? PrintFractionalCharacterWidth
  {
    get => GetElement<bool?, DXW.PrintFractionalCharacterWidth>(ref _PrintFractionalCharacterWidth, GetBackstageElement());
    set => UpdateField(ref _PrintFractionalCharacterWidth, value, nameof(PrintFractionalCharacterWidth));
  }
  private bool? _PrintFractionalCharacterWidth;

  /// <summary>
  /// Specifies that PostScript codes are included in foreground with printed data.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:printPostScriptOverText
  /// </remarks>
  [MultiCategory("Printing")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.PrintPostScriptOverText), Order = 8)]
  public bool? PrintPostScriptOverText
  {
    get => GetElement<bool?, DXW.PrintPostScriptOverText>(ref _PrintPostScriptOverText, GetBackstageElement());
    set => UpdateField(ref _PrintPostScriptOverText, value, nameof(PrintPostScriptOverText));
  }
  private bool? _PrintPostScriptOverText;

  /// <summary>
  /// Specifies whether two pages are printed on one sheet of paper.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:printTwoOnOne
  /// </remarks>
  [MultiCategory("Printing")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.PrintTwoOnOne), Order = 62)]
  public bool? PrintTwoOnOne
  {
    get => GetElement<bool?, DXW.PrintTwoOnOne>(ref _PrintTwoOnOne, GetBackstageElement());
    set => UpdateField(ref _PrintTwoOnOne, value, nameof(PrintTwoOnOne));
  }
  private bool? _PrintTwoOnOne;

  /// <summary>
  /// Specifies if grammar and spell-checking engines completed checking before the document was last saved.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:proofState
  /// </remarks>
  [MultiCategory("Proofing")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.ProofState), Order = 23)]
  public ProofState? ProofState
  {
    get => GetElement<ProofState?, DXW.ProofState>(ref _ProofState, GetBackstageElement());
    set => UpdateField(ref _ProofState, value, nameof(ProofState));
  }
  private ProofState? _ProofState;

  /// <summary>
  /// Specifies the exact set of page and text sizing parameters for displaying the document, used for ink annotations.
  /// </summary>
  [MultiCategory("View")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.ReadModeInkLockDown), Order = 91)]
  public DMWD.ReadModeInkLockDown? ReadModeInkLockDown
  {
    get => GetElement<DMWD.ReadModeInkLockDown?, DXW.ReadModeInkLockDown>(ref _ReadModeInkLockDown, GetBackstageElement());
    set => UpdateField(ref _ReadModeInkLockDown, value, nameof(ReadModeInkLockDown));
  }
  private DMWD.ReadModeInkLockDown? _ReadModeInkLockDown;

  /// <summary>
  /// Specifies that date and time information is removed from all annotations when the document is saved.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:removeDateAndTime
  /// </remarks>
  [MultiCategory("Saving")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.RemoveDateAndTime), Order = 5)]
  public bool? RemoveDateAndTime
  {
    get => GetElement<bool?, DXW.RemoveDateAndTime>(ref _RemoveDateAndTime, GetBackstageElement());
    set => UpdateField(ref _RemoveDateAndTime, value, nameof(RemoveDateAndTime));
  }
  private bool? _RemoveDateAndTime;

  /// <summary>
  /// Specifies that all personal information of document authors is removed upon saving.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:removePersonalInformation
  /// </remarks>
  [MultiCategory("Saving")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.RemovePersonalInformation), Order = 4)]
  public bool? RemovePersonalInformation
  {
    get => GetElement<bool?, DXW.RemovePersonalInformation>(ref _RemovePersonalInformation, GetBackstageElement());
    set => UpdateField(ref _RemovePersonalInformation, value, nameof(RemovePersonalInformation));
  }
  private bool? _RemovePersonalInformation;

  /// <summary>
  /// Specifies which forms of annotations are visible when the document is displayed.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:revisionView
  /// </remarks>
  [MultiCategory("View")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.RevisionView), Order = 31)]
  public RevisionView? RevisionView
  {
    get => GetElement<RevisionView?, DXW.RevisionView>(ref _RevisionView, GetBackstageElement());
    set => UpdateField(ref _RevisionView, value, nameof(RevisionView));
  }
  private RevisionView? _RevisionView;

  /// <summary>
  /// Specifies that only WordprocessingML form fields are saved in a comma-delimited text format.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:saveFormsData
  /// </remarks>
  [MultiCategory("Saving")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.SaveFormsData), Order = 14)]
  public bool? SaveFormsData
  {
    get => GetElement<bool?, DXW.SaveFormsData>(ref _SaveFormsData, GetBackstageElement());
    set => UpdateField(ref _SaveFormsData, value, nameof(SaveFormsData));
  }
  private bool? _SaveFormsData;

  /// <summary>
  /// Specifies that the document can be saved as a single XML file even when its contents are invalid based on XML schema validation.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:saveInvalidXml
  /// </remarks>
  [MultiCategory("Saving")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.SaveInvalidXml), Order = 68)]
  public bool? SaveInvalidXml
  {
    get => GetElement<bool?, DXW.SaveInvalidXml>(ref _SaveInvalidXml, GetBackstageElement());
    set => UpdateField(ref _SaveInvalidXml, value, nameof(SaveInvalidXml));
  }
  private bool? _SaveInvalidXml;

  /// <summary>
  /// Specifies if a document's thumbnail part should be generated for the first page when saved.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:savePreviewPicture
  /// </remarks>
  [MultiCategory("Saving")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.SavePreviewPicture), Order = 66)]
  public bool? SavePreviewPicture
  {
    get => GetElement<bool?, DXW.SavePreviewPicture>(ref _SavePreviewPicture, GetBackstageElement());
    set => UpdateField(ref _SavePreviewPicture, value, nameof(SavePreviewPicture));
  }
  private bool? _SavePreviewPicture;

  /// <summary>
  /// Specifies that fonts are subsetted when font embedding is enabled.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:saveSubsetFonts
  /// </remarks>
  [MultiCategory("Saving")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.SaveSubsetFonts), Order = 13)]
  public bool? SaveSubsetFonts
  {
    get => GetElement<bool?, DXW.SaveSubsetFonts>(ref _SaveSubsetFonts, GetBackstageElement());
    set => UpdateField(ref _SaveSubsetFonts, value, nameof(SaveSubsetFonts));
  }
  private bool? _SaveSubsetFonts;

  /// <summary>
  /// Specifies the location of a custom XSL transform to be used when saving as a single XML file.
  /// </summary>
  [MultiCategory("Saving")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.SaveThroughXslt), Order = 74)]
  public SaveThroughXslt? SaveThroughXslt
  {
    get => GetElement<SaveThroughXslt?, DXW.SaveThroughXslt>(ref _SaveThroughXslt, GetBackstageElement());
    set => UpdateField(ref _SaveThroughXslt, value, nameof(SaveThroughXslt));
  }
  private SaveThroughXslt? _SaveThroughXslt;

  /// <summary>
  /// Specifies that only custom XML markup is saved as an XML file.
  /// </summary>
  [MultiCategory("Saving")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.SaveXmlDataOnly), Order = 72)]
  public bool? SaveXmlDataOnly
  {
    get => GetElement<bool?, DXW.SaveXmlDataOnly>(ref _SaveXmlDataOnly, GetBackstageElement());
    set => UpdateField(ref _SaveXmlDataOnly, value, nameof(SaveXmlDataOnly));
  }
  private bool? _SaveXmlDataOnly;

  /// <summary>
  /// Specifies that an e-mail message header is displayed when the document is opened.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:showEnvelope
  /// </remarks>
  [MultiCategory("Mailing")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.ShowEnvelope), Order = 44)]
  public bool? ShowEnvelope
  {
    get => GetElement<bool?, DXW.ShowEnvelope>(ref _ShowEnvelope, GetBackstageElement());
    set => UpdateField(ref _ShowEnvelope, value, nameof(ShowEnvelope));
  }
  private bool? _ShowEnvelope;

  /// <summary>
  /// Specifies that a visual indicator is provided for the start and end locations of custom XML markup.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:showXMLTags
  /// </remarks>
  [MultiCategory("View")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.ShowXmlTags), Order = 75)]
  public bool? ShowXmlTags
  {
    get => GetElement<bool?, DXW.ShowXmlTags>(ref _ShowXmlTags, GetBackstageElement());
    set => UpdateField(ref _ShowXmlTags, value, nameof(ShowXmlTags));
  }
  private bool? _ShowXmlTags;

  /// <summary>
  /// Specifies that the strict set of Multilanguage rules is applied to Japanese text in the document.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:strictFirstAndLastChars
  /// </remarks>
  [MultiCategory("Multilanguage")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.StrictFirstAndLastChars), Order = 63)]
  public bool? StrictFirstAndLastChars
  {
    get => GetElement<bool?, DXW.StrictFirstAndLastChars>(ref _StrictFirstAndLastChars, GetBackstageElement());
    set => UpdateField(ref _StrictFirstAndLastChars, value, nameof(StrictFirstAndLastChars));
  }
  private bool? _StrictFirstAndLastChars;

  /// <summary>
  /// Specifies suggested filters to be applied to the list of document styles in the application UI.
  /// </summary>
  [MultiCategory("StylePane")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.StylePaneFormatFilter), Order = 27)]
  public StylePaneFormatFilter? StylePaneFormatFilter
  {
    get => GetElement<StylePaneFormatFilter?, DXW.StylePaneFormatFilter>(ref _StylePaneFormatFilter, GetBackstageElement());
    set => UpdateField(ref _StylePaneFormatFilter, value, nameof(StylePaneFormatFilter));
  }
  private StylePaneFormatFilter? _StylePaneFormatFilter;

  /// <summary>
  /// Specifies a sorting to be applied to the list of styles in the document UI.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:stylePaneSortMethod
  /// </remarks>
  [MultiCategory("StylePane")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.StylePaneSortMethods), Order = 28)]
  public StylePaneSortMethods? StylePaneSortMethods
  {
    get => GetElement<StylePaneSortMethods?, DXW.StylePaneSortMethods>(ref _StylePaneSortMethods, GetBackstageElement());
    set => UpdateField(ref _StylePaneSortMethods, value, nameof(StylePaneSortMethods));
  }
  private StylePaneSortMethods? _StylePaneSortMethods;

  /// <summary>
  /// Specifies the size for automatic document summaries performed on the content of the document.
  /// </summary>
  /// <remarks>
  /// This element specifies the size for automatic document summaries performed on the content of a WordprocessingML document.
  /// An automatic document summary is a subset of text contained in a document deemed by the hosting application
  /// to summarize the content of the WordprocessingML document.
  /// This element specifies the size of an automatic document summary to be performed on a given WordprocessingML document
  /// as a percentage of the total size of the given WordprocessingML document.
  /// Performing an automatic document summary is a runtime operation outside the scope of /IEC 29500.
  /// </remarks>
  [MultiCategory("Automation")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.SummaryLength), Order = 45)]
  public Percentage? SummaryLength
  {
    get => GetElement<Percentage?, DXW.SummaryLength>(ref _SummaryLength, GetBackstageElement());
    set => UpdateField(ref _SummaryLength, value, nameof(SummaryLength));
  }
  private Percentage? _SummaryLength;

  /// <summary>
  /// Specifies the language used to determine theme fonts in the document's Theme part.
  /// </summary>
  [MultiCategory("Theme")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.ThemeFontLanguages), Order = 85)]
  public Languages? ThemeFontLanguages
  {
    get => GetElement<Languages?, DXW.ThemeFontLanguages>(ref _ThemeFontLanguages, GetBackstageElement());
    set => UpdateField(ref _ThemeFontLanguages, value, nameof(ThemeFontLanguages));
  }
  private Languages? _ThemeFontLanguages;

  /// <summary>
  /// Specifies that revisions are tracked in the document.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:trackRevisions
  /// </remarks>
  [MultiCategory("Tracking")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.TrackRevisions), Order = 32)]
  public bool? TrackRevisions
  {
    get => GetElement<bool?, DXW.TrackRevisions>(ref _TrackRevisions, GetBackstageElement());
    set => UpdateField(ref _TrackRevisions, value, nameof(TrackRevisions));
  }
  private bool? _TrackRevisions;

  /// <summary>
  /// Disables features incompatible with earlier word processing formats.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:uiCompat97To2003
  /// </remarks>
  [MultiCategory("Conformance")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.UICompatibleWith97To2003), Order = 97)]
  public bool? UICompatibleWith97To2003
  {
    get => GetElement<bool?, DXW.UICompatibleWith97To2003>(ref _UICompatibleWith97To2003, GetBackstageElement());
    set => UpdateField(ref _UICompatibleWith97To2003, value, nameof(UICompatibleWith97To2003));
  }
  private bool? _UICompatibleWith97To2003;

  /// <summary>
  /// Specifies whether fields should automatically have their result recalculated when the document is opened.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:updateFields
  /// </remarks>
  [MultiCategory("Automation")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.UpdateFieldsOnOpen), Order = 77)]
  public bool? UpdateFieldsOnOpen
  {
    get => GetElement<bool?, DXW.UpdateFieldsOnOpen>(ref _UpdateFieldsOnOpen, GetBackstageElement());
    set => UpdateField(ref _UpdateFieldsOnOpen, value, nameof(UpdateFieldsOnOpen));
  }
  private bool? _UpdateFieldsOnOpen;

  /// <summary>
  /// Specifies that the document should be saved through the custom XSLT transform when saved as a single XML file.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:useXSLTWhenSaving
  /// </remarks>
  [MultiCategory("Saving")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.UseXsltWhenSaving), Order = 73)]
  public bool? UseXsltWhenSaving
  {
    get => GetElement<bool?, DXW.UseXsltWhenSaving>(ref _UseXsltWhenSaving, GetBackstageElement());
    set => UpdateField(ref _UseXsltWhenSaving, value, nameof(UseXsltWhenSaving));
  }
  private bool? _UseXsltWhenSaving;

  /// <summary>
  /// Specifies the manner in which the document should be displayed when opened by an application.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:view
  /// </remarks>
  [MultiCategory("View")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.View), Order = 2)]
  public ViewType? View
  {
    get => GetElement<ViewType?, DXW.View>(ref _View, GetBackstageElement());
    set => UpdateField(ref _View, value, nameof(View));
  }
  private ViewType? _View;

  /// <summary>
  /// Specifies the write protection settings applied to the document.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:writeProtection
  /// </remarks>
  [MultiCategory("Protection")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.WriteProtection), Order = 1)]
  public WriteProtection? WriteProtection
  {
    get => GetElement<WriteProtection?, DXW.WriteProtection>(ref _WriteProtection, GetBackstageElement());
    set => UpdateField(ref _WriteProtection, value, nameof(WriteProtection));
  }
  private WriteProtection? _WriteProtection;

  /// <summary>
  /// Specifies the magnification level to be applied when the document is displayed.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:zoom
  /// </remarks>
  [MultiCategory("View")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.Zoom), Order = 3)]
  public Zoom? Zoom
  {
    get => GetElement<Zoom?, DXW.Zoom>(ref _Zoom, GetBackstageElement());
    set => UpdateField(ref _Zoom, value, nameof(Zoom));
  }
  private Zoom? _Zoom;

  /// <summary>
  /// Specifies all mail merge information for the document.
  /// </summary>
  [MultiCategory("Mailing")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.MailMerge), Order = 30)]
  public MailMerge? MailMerge
  {
    get => GetElement<MailMerge?, DXW.MailMerge>(ref _MailMerge, GetBackstageElement());
    set => UpdateField(ref _MailMerge, value, nameof(MailMerge));
  }
  private MailMerge? _MailMerge;

  /// <summary>
  /// Specifies the default parameters for VML objects inserted in the header and footer.
  /// </summary>
  [MultiCategory("VML")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.HeaderShapeDefaults), Order = 132)]
  public DMWV.HeaderShapeDefaults? HeaderShapeDefaults
  {
    get => GetElement<DMWV.HeaderShapeDefaults?, DXW.HeaderShapeDefaults>(ref _HeaderShapeDefaults, GetBackstageElement());
    set => UpdateField(ref _HeaderShapeDefaults, value, nameof(HeaderShapeDefaults));
  }
  private DMWV.HeaderShapeDefaults? _HeaderShapeDefaults;

  /// <summary>
  /// Specifies the document-level properties for all math in the document.
  /// </summary>
  [MultiCategory("Math")]
  [DataMember]
  [OpenXmlElement(typeof(DXM.MathProperties), Order = 83)]
  public DMM.MathProperties? MathProperties
  {
    get => GetElement<DMM.MathProperties?, DXM.MathProperties>(ref _MathProperties, GetBackstageElement());
    set => UpdateField(ref _MathProperties, value, nameof(MathProperties));
  }
  private DMM.MathProperties? _MathProperties;

  /// <summary>
  /// Specifies the set of XML namespaces associated with custom XML markup in the document.
  /// </summary>
  [MultiCategory("CustomXml")]
  [DataMember]
  [OpenXmlElement(typeof(DXCXSR.SchemaLibrary), Order = 93)]
  public DMCX.SchemaLibrary? SchemaLibrary
  {
    get => GetElement<DMCX.SchemaLibrary?, DXCXSR.SchemaLibrary>(ref _SchemaLibrary, GetBackstageElement());
    set => UpdateField(ref _SchemaLibrary, value, nameof(SchemaLibrary));
  }
  private DMCX.SchemaLibrary? _SchemaLibrary;


  /// <summary>
  /// Specifies that the user was resolving conflicting edits when the document was saved.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w14:conflictMode
  /// </remarks>
  [MultiCategory("Conformance")]
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.ConflictMode), Order = 111)]
  public bool? ConflictMode
  {
    get => GetElement<bool?, DXO10W.ConflictMode>(ref _ConflictMode, GetBackstageElement());
    set => UpdateField(ref _ConflictMode, value, nameof(ConflictMode));
  }
  private bool? _ConflictMode;


  /// <summary>
  /// Specifies the resolution in DPI at which images will be saved.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w14:defaultImageDpi
  /// </remarks>
  [MultiCategory("Images")]
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.DefaultImageDpi), Order = 112)]
  public int? DefaultImageDpi
  {
    get => GetElement<int?, DXO10W.DefaultImageDpi>(ref _DefaultImageDpi, GetBackstageElement());
    set => UpdateField(ref _DefaultImageDpi, value, nameof(DefaultImageDpi));
  }
  private int? _DefaultImageDpi;


  /// <summary>
  /// Specifies that cropped-out areas of images are not to be saved.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w14:discardImageEditingData
  /// </remarks>
  [MultiCategory("Images")]
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.DiscardImageEditingData), Order = 113)]
  public bool? DiscardImageEditingData
  {
    get => GetElement<bool?, DXO10W.DiscardImageEditingData>(ref _DiscardImageEditingData, GetBackstageElement());
    set => UpdateField(ref _DiscardImageEditingData, value, nameof(DiscardImageEditingData));
  }
  private bool? _DiscardImageEditingData;


  /// <summary>
  /// Specifies an arbitrary identifier for the context of paragraph identifiers in the document.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w14:docId
  /// </remarks>
  [MultiCategory("Identification")]
  [DataMember]
  [OpenXmlElement(typeof(DXO10W.DocumentId), Order = 114)]
  public HexInt? DocumentId
  {
    get => GetElement<HexInt?, DXO10W.DocumentId>(ref _DocumentId, GetBackstageElement());
    set => UpdateField(ref _DocumentId, value, nameof(DocumentId));
  }
  private HexInt? _DocumentId;


  /// <summary>
  /// Specifies how chart datapoint properties and data labels behave in all charts in the document.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w15:chartTrackingRefBased
  /// </remarks>
  [MultiCategory("Tracking")]
  [DataMember]
  [OpenXmlElement(typeof(DXO13W.ChartTrackingRefBased), Order = 121)]
  public bool? ChartTrackingRefBased
  {
    get => GetElement<bool?, DXO13W.ChartTrackingRefBased>(ref _ChartTrackingRefBased, GetBackstageElement());
    set => UpdateField(ref _ChartTrackingRefBased, value, nameof(ChartTrackingRefBased));
  }
  private bool? _ChartTrackingRefBased;

  /// <summary>
  /// Specifies a unique identifier for a set of documents derived from a common source.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w15:persistentDocumentId
  /// </remarks>
  [MultiCategory("Identification")]
  [DataMember]
  [OpenXmlElement(typeof(DXO13W.PersistentDocumentId), Order = 122)]
  public Guid? PersistentDocumentId
  {
    get => GetElement<Guid?, DXO13W.PersistentDocumentId>(ref _PersistentDocumentId, GetBackstageElement());
    set => UpdateField(ref _PersistentDocumentId, value, nameof(PersistentDocumentId));
  }
  private Guid? _PersistentDocumentId;

  /// <summary>
  /// Specifies the defaults used when creating new shapes, stored once per document.
  /// </summary>
  [MultiCategory("Drawings")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.ShapeDefaults), Order = 131)]
  [Obsolete]
  public DMWD.ShapeDefaults? ShapeDefaults
  {
    get => GetElement<DMWD.ShapeDefaults?, DXW.ShapeDefaults>(ref _ShapeDefaults, GetBackstageElement());
    set => UpdateField(ref _ShapeDefaults, value, nameof(ShapeDefaults));
  }
  private DMWD.ShapeDefaults? _ShapeDefaults;

  /// <summary>
  /// Specifies a set of optional compatibility options for the document.
  /// </summary>
  /// <remarks>
  /// Represents the following element tag in the schema: w:compat
  /// </remarks>
  [MultiCategory("Conformance")]
  [DataMember]
  [OpenXmlElement(typeof(DXW.Compatibility), Order = 80)]
  public CompatibilitySettings? Compatibility
  {
    get => GetElement<CompatibilitySettings?, DXW.Compatibility>(ref _Compatibility, GetBackstageElement());
    set => UpdateField(ref _Compatibility, value, nameof(Compatibility));
  }
  private CompatibilitySettings? _Compatibility;

  /// <summary>
  /// Adds a compatibility setting to the document settings. If the compatibility settings element does not exist, it will be created.
  /// </summary>
  /// <param name="compatibilitySetting">The compatibility setting to add.</param>
  public void Add(DMW.CompatibilitySetting compatibilitySetting)
  {
    _Compatibility = Compatibility;
    if (_Compatibility == null)
    {
      var openXmlCompatibility = new DXW.Compatibility();
      var updatableElement = GetBackstageElement();
      if (updatableElement != null)
      {
        updatableElement.AppendChild(openXmlCompatibility);
      }
      _Compatibility ??= new CompatibilitySettings(this, openXmlCompatibility);
    }
    _Compatibility.OtherSettings.Add(compatibilitySetting);
  }
}