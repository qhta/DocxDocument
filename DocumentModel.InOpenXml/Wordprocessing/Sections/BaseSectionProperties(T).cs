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
  public HexInt? RsidRPr
  {
    get => GetProperty<HexInt>(ref _RsidRPr, GetBackstageElement(), "RsidRPr");
    set => SetProperty(ref _RsidRPr, value);
  }
  private HexInt? _RsidRPr;

  /// <summary>
  /// Section deletion revision ID.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.SectionProperties.RsidDel))]
  public HexInt? RsidDel
  {
    get => GetProperty<HexInt>(ref _RsidDel, GetBackstageElement(), "RsidDel");
    set => SetProperty(ref _RsidDel, value);
  }
  private HexInt? _RsidDel;

  /// <summary>
  /// Section addition revision ID.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.SectionProperties.RsidR))]
  public HexInt? RsidR
  {
    get => GetProperty<HexInt>(ref _RsidR, GetBackstageElement(), "RsidR");
    set => SetProperty(ref _RsidR, value);
  }
  private HexInt? _RsidR;

  /// <summary>
  /// Section properties revision ID.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.SectionProperties.RsidSect))]
  public HexInt? RsidSect
  {
    get => GetProperty<HexInt>(ref _RsidSect, GetBackstageElement(), "RsidSect");
    set => SetProperty(ref _RsidSect, value);
  }
  private HexInt? _RsidSect;

  /// <summary>
  /// Type of the section mark.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SectionMarkValues))]
  public SectionStart? SectionType
  {
    get => GetProperty<SectionStart>(ref _SectionType, GetBackstageElement(), "SectionType");
    set => SetProperty(ref _SectionType, value);
  }
  private SectionStart? _SectionType;

  /// <summary>
  /// Indicates whether form protection is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.FormProtection))]
  public bool? FormProtection
  {
    get => GetProperty<bool>(ref _FormProtection, GetBackstageElement(), "FormProtection");
    set => SetProperty(ref _FormProtection, value);
  }
  private bool? _FormProtection;

  /// <summary>
  /// Vertical alignment of text on the page.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.VerticalTextAlignment))]
  public VerticalJustification? VerticalTextAlignmentOnPage
  {
    get => GetProperty<VerticalJustification>(ref _VerticalTextAlignmentOnPage, GetBackstageElement(), "VerticalTextAlignmentOnPage");
    set => SetProperty(ref _VerticalTextAlignmentOnPage, value);
  }
  private VerticalJustification? _VerticalTextAlignmentOnPage;

  /// <summary>
  /// Indicates whether endnotes are omitted from the document output.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.NoEndnote))]
  public bool? NoEndnote
  {
    get => GetProperty<bool>(ref _NoEndnote, GetBackstageElement(), "NoEndnote");
    set => SetProperty(ref _NoEndnote, value);
  }
  private bool? _NoEndnote;

  /// <summary>
  /// Indicates whether the section occurs on a title page.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.TitlePage))]
  public bool? TitlePage
  {
    get => GetProperty<bool>(ref _TitlePage, GetBackstageElement(), "TitlePage");
    set => SetProperty(ref _TitlePage, value);
  }
  private bool? _TitlePage;

  /// <summary>
  /// Text direction for the section.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.TextDirection))]
  public TextDirection? TextDirection
  {
    get => GetProperty<TextDirection>(ref _TextDirection, GetBackstageElement(), "TextDirection");
    set => SetProperty(ref _TextDirection, value);
  }
  private TextDirection? _TextDirection;

  /// <summary>
  /// Indicates whether bidirectional (BiDi) text support is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.BiDi))]
  public bool? BiDi
  {
    get => GetProperty<bool>(ref _BiDi, GetBackstageElement(), "BiDi");
    set => SetProperty(ref _BiDi, value);
  }
  private bool? _BiDi;

  /// <summary>
  /// Indicates whether the gutter is displayed on the right side.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.GutterOnRight))]
  public bool? GutterOnRight
  {
    get => GetProperty<bool>(ref _GutterOnRight, GetBackstageElement(), "GutterOnRight");
    set => SetProperty(ref _GutterOnRight, value);
  }
  private bool? _GutterOnRight;

  /// <summary>
  /// Number of columns to use when displaying footnotes.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO13W.FootnoteColumns))]
  public Int32? FootnoteColumns
  {
    get => GetProperty<Int32>(ref _FootnoteColumns, GetBackstageElement(), "FootnoteColumns");
    set => SetProperty(ref _FootnoteColumns, value);
  }
  private Int32? _FootnoteColumns;

  /// <summary>
  /// Collection of properties that define the formatting and behavior of footnotes.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.FootnoteProperties))]
  public FootnoteProperties? FootnoteProperties 
  { get => GetElement<FootnoteProperties, DXW.FootnoteProperties>(ref _FootnoteProperties, GetBackstageElement()); 
    set => SetProperty(ref _FootnoteProperties, value); }
  private FootnoteProperties? _FootnoteProperties;

  /// <summary>
  /// Endnote properties for the document element.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.EndnoteProperties))]
  public EndnoteProperties? EndnoteProperties
  {
    get => GetElement<EndnoteProperties, DXW.EndnoteProperties>(ref _EndnoteProperties, GetBackstageElement());
    set => SetProperty(ref _EndnoteProperties, value);
  }
  private EndnoteProperties? _EndnoteProperties;

  /// <summary>
  /// Page size to use when retrieving paged results.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.PageSize))]
  public PageSize? PageSize
  {
    get => GetElement<PageSize, DXW.PageSize>(ref _PageSize, GetBackstageElement()); 
    set => SetProperty(ref _PageSize, value);
  }
  private PageSize? _PageSize;

  /// <summary>
  /// Page margin settings for the document section.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.PageMargin))]
  public PageMargin? PageMargin
  {
    get => GetElement<PageMargin, DXW.PageMargin>(ref _PageMargin, GetBackstageElement());
    set => SetProperty(ref _PageMargin, value);
  }
  private PageMargin? _PageMargin;

  /// <summary>
  /// Paper source to use for printing.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.PaperSource))]
  public PaperSource? PaperSource
  {
    get => GetElement<PaperSource, DXW.PaperSource>(ref _PaperSource, GetBackstageElement());
    set => SetProperty(ref _PaperSource, value);
  }
  private PaperSource? _PaperSource;

  /// <summary>
  /// Borders applied to the page.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.PageBorders))]
  public PageBorders? PageBorders
  {
    get => GetElement<PageBorders, DXW.PageBorders>(ref _PageBorders, GetBackstageElement());
    set => SetProperty(ref _PageBorders, value);
  }
  private PageBorders? _PageBorders;

  /// <summary>
  /// Type of line number.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.LineNumberType))]
  public LineNumberType? LineNumberType
  {
    get => GetElement<LineNumberType, DXW.LineNumberType>(ref _LineNumberType, GetBackstageElement());
    set => SetProperty(ref _LineNumberType, value);
  }
  private LineNumberType? _LineNumberType;

  /// <summary>
  /// Type of page numbering to use.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.PageNumberType))]
  public PageNumberType? PageNumberType
  {
    get => GetElement<PageNumberType, DXW.PageNumberType>(ref _PageNumberType, GetBackstageElement());
    set => SetProperty(ref _PageNumberType, value);
  }
  private PageNumberType? _PageNumberType;

  /// <summary>
  /// Columns in this section.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Columns))]
  public TextColumns? Columns
  {
    get => GetElement<TextColumns, DXW.Columns>(ref _Columns, GetBackstageElement());
    set => SetProperty(ref _Columns, value);
  }
  private TextColumns? _Columns;

  /// <summary>
  /// Document grid settings for the current document.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DocGrid))]
  public DocGrid? DocGrid
  {
    get => GetElement<DocGrid, DXW.DocGrid>(ref _DocGrid, GetBackstageElement());
    set => SetProperty(ref _DocGrid, value);
  }
  private DocGrid? _DocGrid;

  /// <summary>
  /// Reference to the printer settings associated with this object.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.PrinterSettingsReference))]
  public PrinterSettingsReference? PrinterSettingsReference
  {
    get => GetElement<PrinterSettingsReference, DXW.PrinterSettingsReference>(ref _PrinterSettingsReference, GetBackstageElement());
    set => SetProperty(ref _PrinterSettingsReference, value);
  }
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