namespace DocumentModel.Wordprocessing;
/// <summary>
/// Defines the section properties for a section of the document.
/// If it occurs as the last body element, then it specifies the properties of the last section of the document.
/// For any other section the properties are stored as a child element of the paragraph element corresponding to the last paragraph in the given section.
/// </summary>
[OpenXmlElement(typeof(DXW.SectionProperties))]
public abstract partial class BaseSectionProperties<T> : ModelElement<T> where T : DX.OpenXmlCompositeElement
{
  /// <summary>
  /// Physical section mark character revision ID.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.SectionProperties.RsidRPr))]
  public HexInt? RsidRPr { get => _RsidRPr ??= GetValueProperty<HexInt>(GetBackstageElement(), "RsidRPr"); set => UpdateField(ref _RsidRPr, value, nameof(RsidRPr)); }
  private HexInt? _RsidRPr;

  /// <summary>
  /// Section deletion revision ID.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.SectionProperties.RsidDel))]
  public HexInt? RsidDel { get => _RsidDel ??= GetValueProperty<HexInt>(GetBackstageElement(), "RsidDel"); set => UpdateField(ref _RsidDel, value, nameof(RsidDel)); }
  private HexInt? _RsidDel;

  /// <summary>
  /// Section addition revision ID.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.SectionProperties.RsidR))]
  public HexInt? RsidR { get => _RsidR ??= GetValueProperty<HexInt>(GetBackstageElement(), "RsidR"); set => UpdateField(ref _RsidR, value, nameof(RsidR)); }
  private HexInt? _RsidR;

  /// <summary>
  /// Section properties revision ID.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.SectionProperties.RsidSect))]
  public HexInt? RsidSect { get => _RsidSect ??= GetValueProperty<HexInt>(GetBackstageElement(), "RsidSect"); set => UpdateField(ref _RsidSect, value, nameof(RsidSect)); }
  private HexInt? _RsidSect;

  /// <summary>
  /// Type of the section mark.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SectionMarkValues))]
  public SectionStart? SectionType { get => _SectionType ??= GetValueProperty<SectionStart>(GetBackstageElement(), "SectionType"); set => UpdateField(ref _SectionType, value, nameof(SectionType)); }
  private SectionStart? _SectionType;

  /// <summary>
  /// Indicates whether form protection is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.FormProtection))]
  public bool? FormProtection { get => _FormProtection ??= GetValueProperty<bool>(GetBackstageElement(), "FormProtection"); set => UpdateField(ref _FormProtection, value, nameof(FormProtection)); }
  private bool? _FormProtection;

  /// <summary>
  /// Vertical alignment of text on the page.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.VerticalTextAlignment))]
  public VerticalJustification? VerticalTextAlignmentOnPage { get => _VerticalTextAlignmentOnPage ??= GetValueProperty<VerticalJustification>(GetBackstageElement(), "VerticalTextAlignmentOnPage"); set => UpdateField(ref _VerticalTextAlignmentOnPage, value, nameof(VerticalTextAlignmentOnPage)); }
  private VerticalJustification? _VerticalTextAlignmentOnPage;

  /// <summary>
  /// Indicates whether endnotes are omitted from the document output.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.NoEndnote))]
  public bool? NoEndnote { get => _NoEndnote ??= GetValueProperty<bool>(GetBackstageElement(), "NoEndnote"); set => UpdateField(ref _NoEndnote, value, nameof(NoEndnote)); }
  private bool? _NoEndnote;

  /// <summary>
  /// Indicates whether the section occurs on a title page.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.TitlePage))]
  public bool? TitlePage { get => _TitlePage ??= GetValueProperty<bool>(GetBackstageElement(), "TitlePage"); set => UpdateField(ref _TitlePage, value, nameof(TitlePage)); }
  private bool? _TitlePage;

  /// <summary>
  /// Text direction for the section.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.TextDirection))]
  public TextDirection? TextDirection { get => _TextDirection ??= GetValueProperty<TextDirection>(GetBackstageElement(), "TextDirection"); set => UpdateField(ref _TextDirection, value, nameof(TextDirection)); }
  private TextDirection? _TextDirection;

  /// <summary>
  /// Indicates whether bidirectional (BiDi) text support is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.BiDi))]
  public bool? BiDi { get => _BiDi ??= GetValueProperty<bool>(GetBackstageElement(), "BiDi"); set => UpdateField(ref _BiDi, value, nameof(BiDi)); }
  private bool? _BiDi;

  /// <summary>
  /// Indicates whether the gutter is displayed on the right side.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.GutterOnRight))]
  public bool? GutterOnRight { get => _GutterOnRight ??= GetValueProperty<bool>(GetBackstageElement(), "GutterOnRight"); set => UpdateField(ref _GutterOnRight, value, nameof(GutterOnRight)); }
  private bool? _GutterOnRight;

  /// <summary>
  /// Number of columns to use when displaying footnotes.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO13W.FootnoteColumns))]
  public Int32? FootnoteColumns { get => _FootnoteColumns ??= GetValueProperty<Int32>(GetBackstageElement(), "FootnoteColumns"); set => UpdateField(ref _FootnoteColumns, value, nameof(FootnoteColumns)); }
  private Int32? _FootnoteColumns;

  /// <summary>
  /// Collection of properties that define the formatting and behavior of footnotes.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.FootnoteProperties))]
  public FootnoteProperties? FootnoteProperties 
  { get => GetElement<FootnoteProperties, DXW.FootnoteProperties>(ref _FootnoteProperties, GetBackstageElement()); 
    set => UpdateField(ref _FootnoteProperties, value, nameof(FootnoteProperties)); }
  private FootnoteProperties? _FootnoteProperties;

  /// <summary>
  /// Endnote properties for the document element.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.EndnoteProperties))]
  public EndnoteProperties? EndnoteProperties { get => GetElement<EndnoteProperties, DXW.EndnoteProperties>(ref _EndnoteProperties, GetBackstageElement()); set => UpdateField(ref _EndnoteProperties, value, nameof(EndnoteProperties)); }
  private EndnoteProperties? _EndnoteProperties;

  /// <summary>
  /// Page size to use when retrieving paged results.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.PageSize))]
  public PageSize? PageSize
  {
    get => GetElement<PageSize, DXW.PageSize>(ref _PageSize, GetBackstageElement()); 
    set => UpdateField(ref _PageSize, value, nameof(PageSize));
  }
  private PageSize? _PageSize;

  /// <summary>
  /// Page margin settings for the document section.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.PageMargin))]
  public PageMargin? PageMargin { get => GetElement<PageMargin, DXW.PageMargin>(ref _PageMargin, GetBackstageElement()); set => UpdateField(ref _PageMargin, value, nameof(PageMargin)); }
  private PageMargin? _PageMargin;

  /// <summary>
  /// Paper source to use for printing.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.PaperSource))]
  public PaperSource? PaperSource { get => GetElement<PaperSource, DXW.PaperSource>(ref _PaperSource, GetBackstageElement()); set => UpdateField(ref _PaperSource, value, nameof(PaperSource)); }
  private PaperSource? _PaperSource;

  /// <summary>
  /// Borders applied to the page.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.PageBorders))]
  public PageBorders? PageBorders { get => GetElement<PageBorders, DXW.PageBorders>(ref _PageBorders, GetBackstageElement()); set => UpdateField(ref _PageBorders, value, nameof(PageBorders)); }
  private PageBorders? _PageBorders;

  /// <summary>
  /// Type of line number.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.LineNumberType))]
  public LineNumberType? LineNumberType { get => GetElement<LineNumberType, DXW.LineNumberType>(ref _LineNumberType, GetBackstageElement()); set => UpdateField(ref _LineNumberType, value, nameof(LineNumberType)); }
  private LineNumberType? _LineNumberType;

  /// <summary>
  /// Type of page numbering to use.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.PageNumberType))]
  public PageNumberType? PageNumberType { get => GetElement<PageNumberType, DXW.PageNumberType>(ref _PageNumberType, GetBackstageElement()); set => UpdateField(ref _PageNumberType, value, nameof(PageNumberType)); }
  private PageNumberType? _PageNumberType;

  /// <summary>
  /// Columns in this section.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Columns))]
  public TextColumns? Columns { get => GetElement<TextColumns, DXW.Columns>(ref _Columns, GetBackstageElement()); set => UpdateField(ref _Columns, value, nameof(Columns)); }
  private TextColumns? _Columns;

  /// <summary>
  /// Document grid settings for the current document.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DocGrid))]
  public DocGrid? DocGrid { get => GetElement<DocGrid, DXW.DocGrid>(ref _DocGrid, GetBackstageElement()); set => UpdateField(ref _DocGrid, value, nameof(DocGrid)); }
  private DocGrid? _DocGrid;

  /// <summary>
  /// Reference to the printer settings associated with this object.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.PrinterSettingsReference))]
  public PrinterSettingsReference? PrinterSettingsReference { get => GetElement<PrinterSettingsReference, DXW.PrinterSettingsReference>(ref _PrinterSettingsReference, GetBackstageElement()); set => UpdateField(ref _PrinterSettingsReference, value, nameof(PrinterSettingsReference)); }
  private PrinterSettingsReference? _PrinterSettingsReference;
}

/// <summary>
/// Concrete class of <see cref = "BaseSectionProperties{T}"/> representing the section properties for a section in a Wordprocessing document.
/// </summary>
[DataContract]
[XmlRoot("BaseSectionProperties", Namespace = "DocumentModel.Wordprocessing")]
public class BaseSectionProperties : BaseSectionProperties<DXW.SectionProperties>
{
}