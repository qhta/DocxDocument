namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents compatibility settings for a Wordprocessing document.
/// This class provides properties for emulating legacy behaviors, adjusting layout, formatting, printing, and other document features to ensure compatibility with various versions of word processing applications.
/// </summary>
[DataContract]
[XmlRoot("CompatibilitySettings", Namespace = "DocumentModel.Wordprocessing")]
[OpenXmlType(typeof(DXW.Compatibility))]
[DirectAccess]
public sealed partial class CompatibilitySettings : ModelElement<DXW.Compatibility>
{
  /// <summary>
  /// Known properties that can be set in CompatibilitySettings.
  /// </summary>
  public static KnownProperties KnownProperties => _KnownProperties ??= new KnownProperties(typeof(CompatibilitySettings));
  private static KnownProperties? _KnownProperties;

  /// <summary>
  /// Default constructor for the Compatibility class.
  /// </summary>
  public CompatibilitySettings()
  {
  }

  /// <summary>
  /// Initializes a new instance of the <see cref="CompatibilitySettings"/> class with the specified settings and compatibility.
  /// </summary>
  /// <param name="settings">The document settings.</param>
  /// <param name="compatibility">The compatibility settings.</param>
  public CompatibilitySettings(DocumentSettings settings, DXW.Compatibility compatibility) : base(settings, compatibility)
  {
  }

  /// <summary>
  ///   Initializes a new instance of the <see cref = "DocumentSettings"/> class and attaches it to the specified Wordprocessing document model.
  /// </summary>
  /// <param name = "document">The Wordprocessing document model to attach to.</param>
  public CompatibilitySettings(Wordprocessing.Document document)
  {
    if (document.WordprocessingDocument != null)
      AttachAndLoad(document.WordprocessingDocument);
  }

  /// <summary>
  /// Use simplified rules for table border conflicts.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.UseSingleBorderForContiguousCells))]
  public bool? UseSingleBorderForContiguousCells
  {
    get => GetElement<bool?, DXW.UseSingleBorderForContiguousCells>(ref _UseSingleBorderForContiguousCells, GetBackstageElement());
    set => UpdateField(ref _UseSingleBorderForContiguousCells, value, nameof(UseSingleBorderForContiguousCells));
  }
  private bool? _UseSingleBorderForContiguousCells;

  /// <summary>
  /// Emulate WordPerfect 6.x paragraph justification.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.WordPerfectJustification))]
  public bool? WordPerfectJustification
  {
    get => GetElement<bool?, DXW.WordPerfectJustification>(ref _WordPerfectJustification, GetBackstageElement());
    set => UpdateField(ref _WordPerfectJustification, value, nameof(WordPerfectJustification));
  }
  private bool? _WordPerfectJustification;

  /// <summary>
  /// Do not create custom tab stop for hanging indent.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.NoTabHangIndent))]
  public bool? NoTabHangIndent
  {
    get => GetElement<bool?, DXW.NoTabHangIndent>(ref _NoTabHangIndent, GetBackstageElement());
    set => UpdateField(ref _NoTabHangIndent, value, nameof(NoTabHangIndent));
  }
  private bool? _NoTabHangIndent;

  /// <summary>
  /// Do not add leading between lines of text.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.NoLeading))]
  public bool? NoLeading
  {
    get => GetElement<bool?, DXW.NoLeading>(ref _NoLeading, GetBackstageElement());
    set => UpdateField(ref _NoLeading, value, nameof(NoLeading));
  }
  private bool? _NoLeading;

  /// <summary>
  /// Add additional space below baseline for underlined East Asian text.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SpaceForUnderline))]
  public bool? SpaceForUnderline
  {
    get => GetElement<bool?, DXW.SpaceForUnderline>(ref _SpaceForUnderline, GetBackstageElement());
    set => UpdateField(ref _SpaceForUnderline, value, nameof(SpaceForUnderline));
  }
  private bool? _SpaceForUnderline;

  /// <summary>
  /// Do not balance text columns within a section.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.NoColumnBalance))]
  public bool? NoColumnBalance
  {
    get => GetElement<bool?, DXW.NoColumnBalance>(ref _NoColumnBalance, GetBackstageElement());
    set => UpdateField(ref _NoColumnBalance, value, nameof(NoColumnBalance));
  }
  private bool? _NoColumnBalance;

  /// <summary>
  /// Balance single byte and double byte characters.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.BalanceSingleByteDoubleByteWidth))]
  public bool? BalanceSingleByteDoubleByteWidth
  {
    get => GetElement<bool?, DXW.BalanceSingleByteDoubleByteWidth>(ref _BalanceSingleByteDoubleByteWidth, GetBackstageElement());
    set => UpdateField(ref _BalanceSingleByteDoubleByteWidth, value, nameof(BalanceSingleByteDoubleByteWidth));
  }
  private bool? _BalanceSingleByteDoubleByteWidth;

  /// <summary>
  /// Do not center content on lines with exact line height.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.NoExtraLineSpacing))]
  public bool? NoExtraLineSpacing
  {
    get => GetElement<bool?, DXW.NoExtraLineSpacing>(ref _NoExtraLineSpacing, GetBackstageElement());
    set => UpdateField(ref _NoExtraLineSpacing, value, nameof(NoExtraLineSpacing));
  }
  private bool? _NoExtraLineSpacing;

  /// <summary>
  /// Convert backslash to yen sign when entered.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoNotLeaveBackslashAlone))]
  public bool? DoNotLeaveBackslashAlone
  {
    get => GetElement<bool?, DXW.DoNotLeaveBackslashAlone>(ref _DoNotLeaveBackslashAlone, GetBackstageElement());
    set => UpdateField(ref _DoNotLeaveBackslashAlone, value, nameof(DoNotLeaveBackslashAlone));
  }
  private bool? _DoNotLeaveBackslashAlone;

  /// <summary>
  /// Underline all trailing spaces.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.UnderlineTrailingSpaces))]
  public bool? UnderlineTrailingSpaces
  {
    get => GetElement<bool?, DXW.UnderlineTrailingSpaces>(ref _UnderlineTrailingSpaces, GetBackstageElement());
    set => UpdateField(ref _UnderlineTrailingSpaces, value, nameof(UnderlineTrailingSpaces));
  }
  private bool? _UnderlineTrailingSpaces;

  /// <summary>
  /// Do not justify lines ending in soft line break.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoNotExpandShiftReturn))]
  public bool? DoNotExpandShiftReturn
  {
    get => GetElement<bool?, DXW.DoNotExpandShiftReturn>(ref _DoNotExpandShiftReturn, GetBackstageElement());
    set => UpdateField(ref _DoNotExpandShiftReturn, value, nameof(DoNotExpandShiftReturn));
  }
  private bool? _DoNotExpandShiftReturn;

  /// <summary>
  /// Only expand/condense text by whole points.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SpacingInWholePoints))]
  public bool? SpacingInWholePoints
  {
    get => GetElement<bool?, DXW.SpacingInWholePoints>(ref _SpacingInWholePoints, GetBackstageElement());
    set => UpdateField(ref _SpacingInWholePoints, value, nameof(SpacingInWholePoints));
  }
  private bool? _SpacingInWholePoints;

  /// <summary>
  /// Emulate Word 6.0 line wrapping for East Asian text.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.LineWrapLikeWord6))]
  public bool? LineWrapLikeWord6
  {
    get => GetElement<bool?, DXW.LineWrapLikeWord6>(ref _LineWrapLikeWord6, GetBackstageElement());
    set => UpdateField(ref _LineWrapLikeWord6, value, nameof(LineWrapLikeWord6));
  }
  private bool? _LineWrapLikeWord6;

  /// <summary>
  /// Print body text before header/footer contents.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.PrintBodyTextBeforeHeader))]
  public bool? PrintBodyTextBeforeHeader
  {
    get => GetElement<bool?, DXW.PrintBodyTextBeforeHeader>(ref _PrintBodyTextBeforeHeader, GetBackstageElement());
    set => UpdateField(ref _PrintBodyTextBeforeHeader, value, nameof(PrintBodyTextBeforeHeader));
  }
  private bool? _PrintBodyTextBeforeHeader;

  /// <summary>
  /// Print colors as black and white without dithering.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.PrintColorBlackWhite))]
  public bool? PrintColorBlackWhite
  {
    get => GetElement<bool?, DXW.PrintColorBlackWhite>(ref _PrintColorBlackWhite, GetBackstageElement());
    set => UpdateField(ref _PrintColorBlackWhite, value, nameof(PrintColorBlackWhite));
  }
  private bool? _PrintColorBlackWhite;

  /// <summary>
  /// Use WordPerfect space width.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.WordPerfectSpaceWidth))]
  public bool? WordPerfectSpaceWidth
  {
    get => GetElement<bool?, DXW.WordPerfectSpaceWidth>(ref _WordPerfectSpaceWidth, GetBackstageElement());
    set => UpdateField(ref _WordPerfectSpaceWidth, value, nameof(WordPerfectSpaceWidth));
  }
  private bool? _WordPerfectSpaceWidth;

  /// <summary>
  /// Display page/column breaks present in frames.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.ShowBreaksInFrames))]
  public bool? ShowBreaksInFrames
  {
    get => GetElement<bool?, DXW.ShowBreaksInFrames>(ref _ShowBreaksInFrames, GetBackstageElement());
    set => UpdateField(ref _ShowBreaksInFrames, value, nameof(ShowBreaksInFrames));
  }
  private bool? _ShowBreaksInFrames;

  /// <summary>
  /// Increase priority of font size during font substitution.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SubFontBySize))]
  public bool? SubFontBySize
  {
    get => GetElement<bool?, DXW.SubFontBySize>(ref _SubFontBySize, GetBackstageElement());
    set => UpdateField(ref _SubFontBySize, value, nameof(SubFontBySize));
  }
  private bool? _SubFontBySize;

  /// <summary>
  /// Ignore exact line height for last line on page.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SuppressBottomSpacing))]
  public bool? SuppressBottomSpacing
  {
    get => GetElement<bool?, DXW.SuppressBottomSpacing>(ref _SuppressBottomSpacing, GetBackstageElement());
    set => UpdateField(ref _SuppressBottomSpacing, value, nameof(SuppressBottomSpacing));
  }
  private bool? _SuppressBottomSpacing;

  /// <summary>
  /// Ignore minimum and exact line height for first line on page.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SuppressTopSpacing))]
  public bool? SuppressTopSpacing
  {
    get => GetElement<bool?, DXW.SuppressTopSpacing>(ref _SuppressTopSpacing, GetBackstageElement());
    set => UpdateField(ref _SuppressTopSpacing, value, nameof(SuppressTopSpacing));
  }
  private bool? _SuppressTopSpacing;

  /// <summary>
  /// Ignore minimum line height for first line on page.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SuppressSpacingAtTopOfPage))]
  public bool? SuppressSpacingAtTopOfPage
  {
    get => GetElement<bool?, DXW.SuppressSpacingAtTopOfPage>(ref _SuppressSpacingAtTopOfPage, GetBackstageElement());
    set => UpdateField(ref _SuppressSpacingAtTopOfPage, value, nameof(SuppressSpacingAtTopOfPage));
  }
  private bool? _SuppressSpacingAtTopOfPage;

  /// <summary>
  /// Emulate WordPerfect 5.x line spacing.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SuppressTopSpacingWordPerfect))]
  public bool? SuppressTopSpacingWordPerfect
  {
    get => GetElement<bool?, DXW.SuppressTopSpacingWordPerfect>(ref _SuppressTopSpacingWordPerfect, GetBackstageElement());
    set => UpdateField(ref _SuppressTopSpacingWordPerfect, value, nameof(SuppressTopSpacingWordPerfect));
  }
  private bool? _SuppressTopSpacingWordPerfect;

  /// <summary>
  /// Do not use space before on first line after a page break.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SuppressSpacingBeforeAfterPageBreak))]
  public bool? SuppressSpacingBeforeAfterPageBreak
  {
    get => GetElement<bool?, DXW.SuppressSpacingBeforeAfterPageBreak>(ref _SuppressSpacingBeforeAfterPageBreak, GetBackstageElement());
    set => UpdateField(ref _SuppressSpacingBeforeAfterPageBreak, value, nameof(SuppressSpacingBeforeAfterPageBreak));
  }
  private bool? _SuppressSpacingBeforeAfterPageBreak;

  /// <summary>
  /// Swap paragraph borders on odd numbered pages.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SwapBordersFacingPages))]
  public bool? SwapBordersFacingPages
  {
    get => GetElement<bool?, DXW.SwapBordersFacingPages>(ref _SwapBordersFacingPages, GetBackstageElement());
    set => UpdateField(ref _SwapBordersFacingPages, value, nameof(SwapBordersFacingPages));
  }
  private bool? _SwapBordersFacingPages;

  /// <summary>
  /// Treat backslash quotation delimiter as two quotation marks.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.ConvertMailMergeEscape))]
  public bool? ConvertMailMergeEscape
  {
    get => GetElement<bool?, DXW.ConvertMailMergeEscape>(ref _ConvertMailMergeEscape, GetBackstageElement());
    set => UpdateField(ref _ConvertMailMergeEscape, value, nameof(ConvertMailMergeEscape));
  }
  private bool? _ConvertMailMergeEscape;

  /// <summary>
  /// Emulate WordPerfect 6.x font height calculation.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.TruncateFontHeightsLikeWordPerfect))]
  public bool? TruncateFontHeightsLikeWordPerfect
  {
    get => GetElement<bool?, DXW.TruncateFontHeightsLikeWordPerfect>(ref _TruncateFontHeightsLikeWordPerfect, GetBackstageElement());
    set => UpdateField(ref _TruncateFontHeightsLikeWordPerfect, value, nameof(TruncateFontHeightsLikeWordPerfect));
  }
  private bool? _TruncateFontHeightsLikeWordPerfect;

  /// <summary>
  /// Emulate Word 5.x for the Macintosh small caps formatting.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.MacWordSmallCaps))]
  public bool? MacWordSmallCaps
  {
    get => GetElement<bool?, DXW.MacWordSmallCaps>(ref _MacWordSmallCaps, GetBackstageElement());
    set => UpdateField(ref _MacWordSmallCaps, value, nameof(MacWordSmallCaps));
  }
  private bool? _MacWordSmallCaps;

  /// <summary>
  /// Use printer metrics to display documents.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.UsePrinterMetrics))]
  public bool? UsePrinterMetrics
  {
    get => GetElement<bool?, DXW.UsePrinterMetrics>(ref _UsePrinterMetrics, GetBackstageElement());
    set => UpdateField(ref _UsePrinterMetrics, value, nameof(UsePrinterMetrics));
  }
  private bool? _UsePrinterMetrics;

  /// <summary>
  /// Do not suppress paragraph borders next to frames.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoNotSuppressParagraphBorders))]
  public bool? DoNotSuppressParagraphBorders
  {
    get => GetElement<bool?, DXW.DoNotSuppressParagraphBorders>(ref _DoNotSuppressParagraphBorders, GetBackstageElement());
    set => UpdateField(ref _DoNotSuppressParagraphBorders, value, nameof(DoNotSuppressParagraphBorders));
  }
  private bool? _DoNotSuppressParagraphBorders;

  /// <summary>
  /// Distance wrap trailing spaces.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.WrapTrailSpaces))]
  public bool? WrapTrailSpaces
  {
    get => GetElement<bool?, DXW.WrapTrailSpaces>(ref _WrapTrailSpaces, GetBackstageElement());
    set => UpdateField(ref _WrapTrailSpaces, value, nameof(WrapTrailSpaces));
  }
  private bool? _WrapTrailSpaces;

  /// <summary>
  /// Emulate Word 6.x/95/97 footnote placement.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.FootnoteLayoutLikeWord8))]
  public bool? FootnoteLayoutLikeWord8
  {
    get => GetElement<bool?, DXW.FootnoteLayoutLikeWord8>(ref _FootnoteLayoutLikeWord8, GetBackstageElement());
    set => UpdateField(ref _FootnoteLayoutLikeWord8, value, nameof(FootnoteLayoutLikeWord8));
  }
  private bool? _FootnoteLayoutLikeWord8;

  /// <summary>
  /// Emulate Word 97 text wrapping around floating objects.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.ShapeLayoutLikeWord8))]
  public bool? ShapeLayoutLikeWord8
  {
    get => GetElement<bool?, DXW.ShapeLayoutLikeWord8>(ref _ShapeLayoutLikeWord8, GetBackstageElement());
    set => UpdateField(ref _ShapeLayoutLikeWord8, value, nameof(ShapeLayoutLikeWord8));
  }
  private bool? _ShapeLayoutLikeWord8;

  /// <summary>
  /// Align table rows independently.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.AlignTablesRowByRow))]
  public bool? AlignTablesRowByRow
  {
    get => GetElement<bool?, DXW.AlignTablesRowByRow>(ref _AlignTablesRowByRow, GetBackstageElement());
    set => UpdateField(ref _AlignTablesRowByRow, value, nameof(AlignTablesRowByRow));
  }
  private bool? _AlignTablesRowByRow;

  /// <summary>
  /// Ignore width of last tab stop when aligning paragraph if it is not left aligned.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.ForgetLastTabAlignment))]
  public bool? ForgetLastTabAlignment
  {
    get => GetElement<bool?, DXW.ForgetLastTabAlignment>(ref _ForgetLastTabAlignment, GetBackstageElement());
    set => UpdateField(ref _ForgetLastTabAlignment, value, nameof(ForgetLastTabAlignment));
  }
  private bool? _ForgetLastTabAlignment;

  /// <summary>
  /// Add document grid line pitch to lines in table cells.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.AdjustLineHeightInTable))]
  public bool? AdjustLineHeightInTable
  {
    get => GetElement<bool?, DXW.AdjustLineHeightInTable>(ref _AdjustLineHeightInTable, GetBackstageElement());
    set => UpdateField(ref _AdjustLineHeightInTable, value, nameof(AdjustLineHeightInTable));
  }
  private bool? _AdjustLineHeightInTable;

  /// <summary>
  /// Emulate Word 95 full-width character spacing.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.AutoSpaceLikeWord95))]
  public bool? AutoSpaceLikeWord95
  {
    get => GetElement<bool?, DXW.AutoSpaceLikeWord95>(ref _AutoSpaceLikeWord95, GetBackstageElement());
    set => UpdateField(ref _AutoSpaceLikeWord95, value, nameof(AutoSpaceLikeWord95));
  }
  private bool? _AutoSpaceLikeWord95;

  /// <summary>
  /// Do not increase line height for raised/lowered text.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.NoSpaceRaiseLower))]
  public bool? NoSpaceRaiseLower
  {
    get => GetElement<bool?, DXW.NoSpaceRaiseLower>(ref _NoSpaceRaiseLower, GetBackstageElement());
    set => UpdateField(ref _NoSpaceRaiseLower, value, nameof(NoSpaceRaiseLower));
  }
  private bool? _NoSpaceRaiseLower;

  /// <summary>
  /// Use fixed paragraph spacing for HTML auto setting.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoNotUseHTMLParagraphAutoSpacing))]
  public bool? DoNotUseHTMLParagraphAutoSpacing
  {
    get => GetElement<bool?, DXW.DoNotUseHTMLParagraphAutoSpacing>(ref _DoNotUseHTMLParagraphAutoSpacing, GetBackstageElement());
    set => UpdateField(ref _DoNotUseHTMLParagraphAutoSpacing, value, nameof(DoNotUseHTMLParagraphAutoSpacing));
  }
  private bool? _DoNotUseHTMLParagraphAutoSpacing;

  /// <summary>
  /// Ignore space before table when deciding if table should wrap floating object.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.LayoutRawTableWidth))]
  public bool? LayoutRawTableWidth
  {
    get => GetElement<bool?, DXW.LayoutRawTableWidth>(ref _LayoutRawTableWidth, GetBackstageElement());
    set => UpdateField(ref _LayoutRawTableWidth, value, nameof(LayoutRawTableWidth));
  }
  private bool? _LayoutRawTableWidth;

  /// <summary>
  /// Allow table rows to wrap inline objects independently.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.LayoutTableRowsApart))]
  public bool? LayoutTableRowsApart
  {
    get => GetElement<bool?, DXW.LayoutTableRowsApart>(ref _LayoutTableRowsApart, GetBackstageElement());
    set => UpdateField(ref _LayoutTableRowsApart, value, nameof(LayoutTableRowsApart));
  }
  private bool? _LayoutTableRowsApart;

  /// <summary>
  /// Emulate Word 97 East Asian line breaking.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.UseWord97LineBreakRules))]
  public bool? UseWord97LineBreakRules
  {
    get => GetElement<bool?, DXW.UseWord97LineBreakRules>(ref _UseWord97LineBreakRules, GetBackstageElement());
    set => UpdateField(ref _UseWord97LineBreakRules, value, nameof(UseWord97LineBreakRules));
  }
  private bool? _UseWord97LineBreakRules;

  /// <summary>
  /// Do not allow floating tables to break across pages.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoNotBreakWrappedTables))]
  public bool? DoNotBreakWrappedTables
  {
    get => GetElement<bool?, DXW.DoNotBreakWrappedTables>(ref _DoNotBreakWrappedTables, GetBackstageElement());
    set => UpdateField(ref _DoNotBreakWrappedTables, value, nameof(DoNotBreakWrappedTables));
  }
  private bool? _DoNotBreakWrappedTables;

  /// <summary>
  /// Do not snap to document grid in table cells with objects.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoNotSnapToGridInCell))]
  public bool? DoNotSnapToGridInCell
  {
    get => GetElement<bool?, DXW.DoNotSnapToGridInCell>(ref _DoNotSnapToGridInCell, GetBackstageElement());
    set => UpdateField(ref _DoNotSnapToGridInCell, value, nameof(DoNotSnapToGridInCell));
  }
  private bool? _DoNotSnapToGridInCell;

  /// <summary>
  /// Select field when first or last character is selected.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SelectFieldWithFirstOrLastChar))]
  public bool? SelectFieldWithFirstOrLastChar
  {
    get => GetElement<bool?, DXW.SelectFieldWithFirstOrLastChar>(ref _SelectFieldWithFirstOrLastChar, GetBackstageElement());
    set => UpdateField(ref _SelectFieldWithFirstOrLastChar, value, nameof(SelectFieldWithFirstOrLastChar));
  }
  private bool? _SelectFieldWithFirstOrLastChar;

  /// <summary>
  /// Use legacy Ethiopic and Amharic line breaking rules.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.ApplyBreakingRules))]
  public bool? ApplyBreakingRules
  {
    get => GetElement<bool?, DXW.ApplyBreakingRules>(ref _ApplyBreakingRules, GetBackstageElement());
    set => UpdateField(ref _ApplyBreakingRules, value, nameof(ApplyBreakingRules));
  }
  private bool? _ApplyBreakingRules;

  /// <summary>
  /// Do not allow hanging punctuation with character grid.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoNotWrapTextWithPunctuation))]
  public bool? DoNotWrapTextWithPunctuation
  {
    get => GetElement<bool?, DXW.DoNotWrapTextWithPunctuation>(ref _DoNotWrapTextWithPunctuation, GetBackstageElement());
    set => UpdateField(ref _DoNotWrapTextWithPunctuation, value, nameof(DoNotWrapTextWithPunctuation));
  }
  private bool? _DoNotWrapTextWithPunctuation;

  /// <summary>
  /// Do not compress compressible characters when using document grid.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoNotUseEastAsianBreakRules))]
  public bool? DoNotUseEastAsianBreakRules
  {
    get => GetElement<bool?, DXW.DoNotUseEastAsianBreakRules>(ref _DoNotUseEastAsianBreakRules, GetBackstageElement());
    set => UpdateField(ref _DoNotUseEastAsianBreakRules, value, nameof(DoNotUseEastAsianBreakRules));
  }
  private bool? _DoNotUseEastAsianBreakRules;

  /// <summary>
  /// Emulate Word 2002 table style rules.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.UseWord2002TableStyleRules))]
  public bool? UseWord2002TableStyleRules
  {
    get => GetElement<bool?, DXW.UseWord2002TableStyleRules>(ref _UseWord2002TableStyleRules, GetBackstageElement());
    set => UpdateField(ref _UseWord2002TableStyleRules, value, nameof(UseWord2002TableStyleRules));
  }
  private bool? _UseWord2002TableStyleRules;

  /// <summary>
  /// Allow tables to autofit into page margins.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.GrowAutofit))]
  public bool? GrowAutofit
  {
    get => GetElement<bool?, DXW.GrowAutofit>(ref _GrowAutofit, GetBackstageElement());
    set => UpdateField(ref _GrowAutofit, value, nameof(GrowAutofit));
  }
  private bool? _GrowAutofit;

  /// <summary>
  /// Do not bypass East Asian/complex script layout code.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.UseFarEastLayout))]
  public bool? UseFarEastLayout
  {
    get => GetElement<bool?, DXW.UseFarEastLayout>(ref _UseFarEastLayout, GetBackstageElement());
    set => UpdateField(ref _UseFarEastLayout, value, nameof(UseFarEastLayout));
  }
  private bool? _UseFarEastLayout;

  /// <summary>
  /// Do not automatically apply list paragraph style to bulleted/numbered text.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.UseNormalStyleForList))]
  public bool? UseNormalStyleForList
  {
    get => GetElement<bool?, DXW.UseNormalStyleForList>(ref _UseNormalStyleForList, GetBackstageElement());
    set => UpdateField(ref _UseNormalStyleForList, value, nameof(UseNormalStyleForList));
  }
  private bool? _UseNormalStyleForList;

  /// <summary>
  /// Ignore hanging indent when creating tab stop after numbering.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoNotUseIndentAsNumberingTabStop))]
  public bool? DoNotUseIndentAsNumberingTabStop
  {
    get => GetElement<bool?, DXW.DoNotUseIndentAsNumberingTabStop>(ref _DoNotUseIndentAsNumberingTabStop, GetBackstageElement());
    set => UpdateField(ref _DoNotUseIndentAsNumberingTabStop, value, nameof(DoNotUseIndentAsNumberingTabStop));
  }
  private bool? _DoNotUseIndentAsNumberingTabStop;

  /// <summary>
  /// Use alternate set of East Asian line breaking rules.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.UseAltKinsokuLineBreakRules))]
  public bool? UseAltKinsokuLineBreakRules
  {
    get => GetElement<bool?, DXW.UseAltKinsokuLineBreakRules>(ref _UseAltKinsokuLineBreakRules, GetBackstageElement());
    set => UpdateField(ref _UseAltKinsokuLineBreakRules, value, nameof(UseAltKinsokuLineBreakRules));
  }
  private bool? _UseAltKinsokuLineBreakRules;

  /// <summary>
  /// Allow contextual spacing of paragraphs in tables.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.AllowSpaceOfSameStyleInTable))]
  public bool? AllowSpaceOfSameStyleInTable
  {
    get => GetElement<bool?, DXW.AllowSpaceOfSameStyleInTable>(ref _AllowSpaceOfSameStyleInTable, GetBackstageElement());
    set => UpdateField(ref _AllowSpaceOfSameStyleInTable, value, nameof(AllowSpaceOfSameStyleInTable));
  }
  private bool? _AllowSpaceOfSameStyleInTable;

  /// <summary>
  /// Do not ignore floating objects when calculating paragraph indentation.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoNotSuppressIndentation))]
  public bool? DoNotSuppressIndentation
  {
    get => GetElement<bool?, DXW.DoNotSuppressIndentation>(ref _DoNotSuppressIndentation, GetBackstageElement());
    set => UpdateField(ref _DoNotSuppressIndentation, value, nameof(DoNotSuppressIndentation));
  }
  private bool? _DoNotSuppressIndentation;

  /// <summary>
  /// Do not autofit tables to fit next to wrapped objects.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoNotAutofitConstrainedTables))]
  public bool? DoNotAutofitConstrainedTables
  {
    get => GetElement<bool?, DXW.DoNotAutofitConstrainedTables>(ref _DoNotAutofitConstrainedTables, GetBackstageElement());
    set => UpdateField(ref _DoNotAutofitConstrainedTables, value, nameof(DoNotAutofitConstrainedTables));
  }
  private bool? _DoNotAutofitConstrainedTables;

  /// <summary>
  /// Allow table columns to exceed preferred widths of constituent cells.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.AutofitToFirstFixedWidthCell))]
  public bool? AutofitToFirstFixedWidthCell
  {
    get => GetElement<bool?, DXW.AutofitToFirstFixedWidthCell>(ref _AutofitToFirstFixedWidthCell, GetBackstageElement());
    set => UpdateField(ref _AutofitToFirstFixedWidthCell, value, nameof(AutofitToFirstFixedWidthCell));
  }
  private bool? _AutofitToFirstFixedWidthCell;

  /// <summary>
  /// Underline following character following numbering.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.UnderlineTabInNumberingList))]
  public bool? UnderlineTabInNumberingList
  {
    get => GetElement<bool?, DXW.UnderlineTabInNumberingList>(ref _UnderlineTabInNumberingList, GetBackstageElement());
    set => UpdateField(ref _UnderlineTabInNumberingList, value, nameof(UnderlineTabInNumberingList));
  }
  private bool? _UnderlineTabInNumberingList;

  /// <summary>
  /// Always use fixed width for Hangul characters.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DisplayHangulFixedWidth))]
  public bool? DisplayHangulFixedWidth
  {
    get => GetElement<bool?, DXW.DisplayHangulFixedWidth>(ref _DisplayHangulFixedWidth, GetBackstageElement());
    set => UpdateField(ref _DisplayHangulFixedWidth, value, nameof(DisplayHangulFixedWidth));
  }
  private bool? _DisplayHangulFixedWidth;

  /// <summary>
  /// Always move paragraph mark to page after a page break.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SplitPageBreakAndParagraphMark))]
  public bool? SplitPageBreakAndParagraphMark
  {
    get => GetElement<bool?, DXW.SplitPageBreakAndParagraphMark>(ref _SplitPageBreakAndParagraphMark, GetBackstageElement());
    set => UpdateField(ref _SplitPageBreakAndParagraphMark, value, nameof(SplitPageBreakAndParagraphMark));
  }
  private bool? _SplitPageBreakAndParagraphMark;

  /// <summary>
  /// Do not vertically align cells containing floating objects.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoNotVerticallyAlignCellWithShape))]
  public bool? DoNotVerticallyAlignCellWithShape
  {
    get => GetElement<bool?, DXW.DoNotVerticallyAlignCellWithShape>(ref _DoNotVerticallyAlignCellWithShape, GetBackstageElement());
    set => UpdateField(ref _DoNotVerticallyAlignCellWithShape, value, nameof(DoNotVerticallyAlignCellWithShape));
  }
  private bool? _DoNotVerticallyAlignCellWithShape;

  /// <summary>
  /// Do not break table rows around floating tables.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoNotBreakConstrainedForcedTable))]
  public bool? DoNotBreakConstrainedForcedTable
  {
    get => GetElement<bool?, DXW.DoNotBreakConstrainedForcedTable>(ref _DoNotBreakConstrainedForcedTable, GetBackstageElement());
    set => UpdateField(ref _DoNotBreakConstrainedForcedTable, value, nameof(DoNotBreakConstrainedForcedTable));
  }
  private bool? _DoNotBreakConstrainedForcedTable;

  /// <summary>
  /// Ignore vertical alignment in textboxes.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoNotVerticallyAlignInTextBox))]
  public bool? DoNotVerticallyAlignInTextBox
  {
    get => GetElement<bool?, DXW.DoNotVerticallyAlignInTextBox>(ref _DoNotVerticallyAlignInTextBox, GetBackstageElement());
    set => UpdateField(ref _DoNotVerticallyAlignInTextBox, value, nameof(DoNotVerticallyAlignInTextBox));
  }
  private bool? _DoNotVerticallyAlignInTextBox;

  /// <summary>
  /// Use ANSI kerning pairs from fonts.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.UseAnsiKerningPairs))]
  public bool? UseAnsiKerningPairs
  {
    get => GetElement<bool?, DXW.UseAnsiKerningPairs>(ref _UseAnsiKerningPairs, GetBackstageElement());
    set => UpdateField(ref _UseAnsiKerningPairs, value, nameof(UseAnsiKerningPairs));
  }
  private bool? _UseAnsiKerningPairs;

  /// <summary>
  /// Use cached paragraph information for column balancing.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.CachedColumnBalance))]
  public bool? CachedColumnBalance
  {
    get => GetElement<bool?, DXW.CachedColumnBalance>(ref _CachedColumnBalance, GetBackstageElement());
    set => UpdateField(ref _CachedColumnBalance, value, nameof(CachedColumnBalance));
  }
  private bool? _CachedColumnBalance;

  /// <summary>
  /// Compatibility settings collection for additional options.
  /// </summary>
  public OtherSettings OtherSettings { get => _OtherSettings ??= new OtherSettings(this, GetBackstageElement()); }
  private OtherSettings? _OtherSettings;
}