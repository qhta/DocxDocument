namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents compatibility settings for a Wordprocessing document.
/// This class provides properties for emulating legacy behaviors, adjusting layout, formatting, printing, and other document features to ensure compatibility with various versions of word processing applications.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.CompatibilitySetting</description></item>
/// </list>
/// </remarks>
[DataContract]
[XmlRoot("CompatibilitySettings", Namespace = "DocumentModel.Wordprocessing")]
[OpenXmlType(typeof(DXW.Compatibility))]
[DirectAccess]
[ChildOf(typeof(DocumentSettings))]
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
    get => GetProperty(ref _UseSingleBorderForContiguousCells);
    set => SetProperty(ref _UseSingleBorderForContiguousCells, value);
  }
  private bool? _UseSingleBorderForContiguousCells;

  /// <summary>
  /// Emulate WordPerfect 6.x paragraph justification.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.WordPerfectJustification))]
  public bool? WordPerfectJustification
  {
    get => GetProperty(ref _WordPerfectJustification);
    set => SetProperty(ref _WordPerfectJustification, value);
  }
  private bool? _WordPerfectJustification;

  /// <summary>
  /// Do not create custom tab stop for hanging indent.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.NoTabHangIndent))]
  public bool? NoTabHangIndent
  {
    get => GetProperty(ref _NoTabHangIndent);
    set => SetProperty(ref _NoTabHangIndent, value);
  }
  private bool? _NoTabHangIndent;

  /// <summary>
  /// Do not add leading between lines of text.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.NoLeading))]
  public bool? NoLeading
  {
    get => GetProperty(ref _NoLeading);
    set => SetProperty(ref _NoLeading, value);
  }
  private bool? _NoLeading;

  /// <summary>
  /// Add additional space below baseline for underlined East Asian text.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SpaceForUnderline))]
  public bool? SpaceForUnderline
  {
    get => GetProperty(ref _SpaceForUnderline);
    set => SetProperty(ref _SpaceForUnderline, value);
  }
  private bool? _SpaceForUnderline;

  /// <summary>
  /// Do not balance text columns within a section.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.NoColumnBalance))]
  public bool? NoColumnBalance
  {
    get => GetProperty(ref _NoColumnBalance);
    set => SetProperty(ref _NoColumnBalance, value);
  }
  private bool? _NoColumnBalance;

  /// <summary>
  /// Balance single byte and double byte characters.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.BalanceSingleByteDoubleByteWidth))]
  public bool? BalanceSingleByteDoubleByteWidth
  {
    get => GetProperty(ref _BalanceSingleByteDoubleByteWidth);
    set => SetProperty(ref _BalanceSingleByteDoubleByteWidth, value);
  }
  private bool? _BalanceSingleByteDoubleByteWidth;

  /// <summary>
  /// Do not center content on lines with exact line height.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.NoExtraLineSpacing))]
  public bool? NoExtraLineSpacing
  {
    get => GetProperty(ref _NoExtraLineSpacing);
    set => SetProperty(ref _NoExtraLineSpacing, value);
  }
  private bool? _NoExtraLineSpacing;

  /// <summary>
  /// Convert backslash to yen sign when entered.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoNotLeaveBackslashAlone))]
  public bool? DoNotLeaveBackslashAlone
  {
    get => GetProperty(ref _DoNotLeaveBackslashAlone);
    set => SetProperty(ref _DoNotLeaveBackslashAlone, value);
  }
  private bool? _DoNotLeaveBackslashAlone;

  /// <summary>
  /// Underline all trailing spaces.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.UnderlineTrailingSpaces))]
  public bool? UnderlineTrailingSpaces
  {
    get => GetProperty(ref _UnderlineTrailingSpaces);
    set => SetProperty(ref _UnderlineTrailingSpaces, value);
  }
  private bool? _UnderlineTrailingSpaces;

  /// <summary>
  /// Do not justify lines ending in soft line break.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoNotExpandShiftReturn))]
  public bool? DoNotExpandShiftReturn
  {
    get => GetProperty(ref _DoNotExpandShiftReturn);
    set => SetProperty(ref _DoNotExpandShiftReturn, value);
  }
  private bool? _DoNotExpandShiftReturn;

  /// <summary>
  /// Only expand/condense text by whole points.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SpacingInWholePoints))]
  public bool? SpacingInWholePoints
  {
    get => GetProperty(ref _SpacingInWholePoints);
    set => SetProperty(ref _SpacingInWholePoints, value);
  }
  private bool? _SpacingInWholePoints;

  /// <summary>
  /// Emulate Word 6.0 line wrapping for East Asian text.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.LineWrapLikeWord6))]
  public bool? LineWrapLikeWord6
  {
    get => GetProperty(ref _LineWrapLikeWord6);
    set => SetProperty(ref _LineWrapLikeWord6, value);
  }
  private bool? _LineWrapLikeWord6;

  /// <summary>
  /// Print body text before header/footer contents.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.PrintBodyTextBeforeHeader))]
  public bool? PrintBodyTextBeforeHeader
  {
    get => GetProperty(ref _PrintBodyTextBeforeHeader);
    set => SetProperty(ref _PrintBodyTextBeforeHeader, value);
  }
  private bool? _PrintBodyTextBeforeHeader;

  /// <summary>
  /// Print colors as black and white without dithering.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.PrintColorBlackWhite))]
  public bool? PrintColorBlackWhite
  {
    get => GetProperty(ref _PrintColorBlackWhite);
    set => SetProperty(ref _PrintColorBlackWhite, value);
  }
  private bool? _PrintColorBlackWhite;

  /// <summary>
  /// Use WordPerfect space width.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.WordPerfectSpaceWidth))]
  public bool? WordPerfectSpaceWidth
  {
    get => GetProperty(ref _WordPerfectSpaceWidth);
    set => SetProperty(ref _WordPerfectSpaceWidth, value);
  }
  private bool? _WordPerfectSpaceWidth;

  /// <summary>
  /// Display page/column breaks present in frames.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.ShowBreaksInFrames))]
  public bool? ShowBreaksInFrames
  {
    get => GetProperty(ref _ShowBreaksInFrames);
    set => SetProperty(ref _ShowBreaksInFrames, value);
  }
  private bool? _ShowBreaksInFrames;

  /// <summary>
  /// Increase priority of font size during font substitution.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SubFontBySize))]
  public bool? SubFontBySize
  {
    get => GetProperty(ref _SubFontBySize);
    set => SetProperty(ref _SubFontBySize, value);
  }
  private bool? _SubFontBySize;

  /// <summary>
  /// Ignore exact line height for last line on page.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SuppressBottomSpacing))]
  public bool? SuppressBottomSpacing
  {
    get => GetProperty(ref _SuppressBottomSpacing);
    set => SetProperty(ref _SuppressBottomSpacing, value);
  }
  private bool? _SuppressBottomSpacing;

  /// <summary>
  /// Ignore minimum and exact line height for first line on page.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SuppressTopSpacing))]
  public bool? SuppressTopSpacing
  {
    get => GetProperty(ref _SuppressTopSpacing);
    set => SetProperty(ref _SuppressTopSpacing, value);
  }
  private bool? _SuppressTopSpacing;

  /// <summary>
  /// Ignore minimum line height for first line on page.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SuppressSpacingAtTopOfPage))]
  public bool? SuppressSpacingAtTopOfPage
  {
    get => GetProperty(ref _SuppressSpacingAtTopOfPage);
    set => SetProperty(ref _SuppressSpacingAtTopOfPage, value);
  }
  private bool? _SuppressSpacingAtTopOfPage;

  /// <summary>
  /// Emulate WordPerfect 5.x line spacing.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SuppressTopSpacingWordPerfect))]
  public bool? SuppressTopSpacingWordPerfect
  {
    get => GetProperty(ref _SuppressTopSpacingWordPerfect);
    set => SetProperty(ref _SuppressTopSpacingWordPerfect, value);
  }
  private bool? _SuppressTopSpacingWordPerfect;

  /// <summary>
  /// Do not use space before on first line after a page break.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SuppressSpacingBeforeAfterPageBreak))]
  public bool? SuppressSpacingBeforeAfterPageBreak
  {
    get => GetProperty(ref _SuppressSpacingBeforeAfterPageBreak);
    set => SetProperty(ref _SuppressSpacingBeforeAfterPageBreak, value);
  }
  private bool? _SuppressSpacingBeforeAfterPageBreak;

  /// <summary>
  /// Swap paragraph borders on odd numbered pages.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SwapBordersFacingPages))]
  public bool? SwapBordersFacingPages
  {
    get => GetProperty(ref _SwapBordersFacingPages);
    set => SetProperty(ref _SwapBordersFacingPages, value);
  }
  private bool? _SwapBordersFacingPages;

  /// <summary>
  /// Treat backslash quotation delimiter as two quotation marks.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.ConvertMailMergeEscape))]
  public bool? ConvertMailMergeEscape
  {
    get => GetProperty(ref _ConvertMailMergeEscape);
    set => SetProperty(ref _ConvertMailMergeEscape, value);
  }
  private bool? _ConvertMailMergeEscape;

  /// <summary>
  /// Emulate WordPerfect 6.x font height calculation.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.TruncateFontHeightsLikeWordPerfect))]
  public bool? TruncateFontHeightsLikeWordPerfect
  {
    get => GetProperty(ref _TruncateFontHeightsLikeWordPerfect);
    set => SetProperty(ref _TruncateFontHeightsLikeWordPerfect, value);
  }
  private bool? _TruncateFontHeightsLikeWordPerfect;

  /// <summary>
  /// Emulate Word 5.x for the Macintosh small caps formatting.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.MacWordSmallCaps))]
  public bool? MacWordSmallCaps
  {
    get => GetProperty(ref _MacWordSmallCaps);
    set => SetProperty(ref _MacWordSmallCaps, value);
  }
  private bool? _MacWordSmallCaps;

  /// <summary>
  /// Use printer metrics to display documents.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.UsePrinterMetrics))]
  public bool? UsePrinterMetrics
  {
    get => GetProperty(ref _UsePrinterMetrics);
    set => SetProperty(ref _UsePrinterMetrics, value);
  }
  private bool? _UsePrinterMetrics;

  /// <summary>
  /// Do not suppress paragraph borders next to frames.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoNotSuppressParagraphBorders))]
  public bool? DoNotSuppressParagraphBorders
  {
    get => GetProperty(ref _DoNotSuppressParagraphBorders);
    set => SetProperty(ref _DoNotSuppressParagraphBorders, value);
  }
  private bool? _DoNotSuppressParagraphBorders;

  /// <summary>
  /// Distance wrap trailing spaces.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.WrapTrailSpaces))]
  public bool? WrapTrailSpaces
  {
    get => GetProperty(ref _WrapTrailSpaces);
    set => SetProperty(ref _WrapTrailSpaces, value);
  }
  private bool? _WrapTrailSpaces;

  /// <summary>
  /// Emulate Word 6.x/95/97 footnote placement.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.FootnoteLayoutLikeWord8))]
  public bool? FootnoteLayoutLikeWord8
  {
    get => GetProperty(ref _FootnoteLayoutLikeWord8);
    set => SetProperty(ref _FootnoteLayoutLikeWord8, value);
  }
  private bool? _FootnoteLayoutLikeWord8;

  /// <summary>
  /// Emulate Word 97 text wrapping around floating objects.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.ShapeLayoutLikeWord8))]
  public bool? ShapeLayoutLikeWord8
  {
    get => GetProperty(ref _ShapeLayoutLikeWord8);
    set => SetProperty(ref _ShapeLayoutLikeWord8, value);
  }
  private bool? _ShapeLayoutLikeWord8;

  /// <summary>
  /// Align table rows independently.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.AlignTablesRowByRow))]
  public bool? AlignTablesRowByRow
  {
    get => GetProperty(ref _AlignTablesRowByRow);
    set => SetProperty(ref _AlignTablesRowByRow, value);
  }
  private bool? _AlignTablesRowByRow;

  /// <summary>
  /// Ignore width of last tab stop when aligning paragraph if it is not left aligned.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.ForgetLastTabAlignment))]
  public bool? ForgetLastTabAlignment
  {
    get => GetProperty(ref _ForgetLastTabAlignment);
    set => SetProperty(ref _ForgetLastTabAlignment, value);
  }
  private bool? _ForgetLastTabAlignment;

  /// <summary>
  /// Add document grid line pitch to lines in table cells.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.AdjustLineHeightInTable))]
  public bool? AdjustLineHeightInTable
  {
    get => GetProperty(ref _AdjustLineHeightInTable);
    set => SetProperty(ref _AdjustLineHeightInTable, value);
  }
  private bool? _AdjustLineHeightInTable;

  /// <summary>
  /// Emulate Word 95 full-width character spacing.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.AutoSpaceLikeWord95))]
  public bool? AutoSpaceLikeWord95
  {
    get => GetProperty(ref _AutoSpaceLikeWord95);
    set => SetProperty(ref _AutoSpaceLikeWord95, value);
  }
  private bool? _AutoSpaceLikeWord95;

  /// <summary>
  /// Do not increase line height for raised/lowered text.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.NoSpaceRaiseLower))]
  public bool? NoSpaceRaiseLower
  {
    get => GetProperty(ref _NoSpaceRaiseLower);
    set => SetProperty(ref _NoSpaceRaiseLower, value);
  }
  private bool? _NoSpaceRaiseLower;

  /// <summary>
  /// Use fixed paragraph spacing for HTML auto setting.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoNotUseHTMLParagraphAutoSpacing))]
  public bool? DoNotUseHTMLParagraphAutoSpacing
  {
    get => GetProperty(ref _DoNotUseHTMLParagraphAutoSpacing);
    set => SetProperty(ref _DoNotUseHTMLParagraphAutoSpacing, value);
  }
  private bool? _DoNotUseHTMLParagraphAutoSpacing;

  /// <summary>
  /// Ignore space before table when deciding if table should wrap floating object.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.LayoutRawTableWidth))]
  public bool? LayoutRawTableWidth
  {
    get => GetProperty(ref _LayoutRawTableWidth);
    set => SetProperty(ref _LayoutRawTableWidth, value);
  }
  private bool? _LayoutRawTableWidth;

  /// <summary>
  /// Allow table rows to wrap inline objects independently.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.LayoutTableRowsApart))]
  public bool? LayoutTableRowsApart
  {
    get => GetProperty(ref _LayoutTableRowsApart);
    set => SetProperty(ref _LayoutTableRowsApart, value);
  }
  private bool? _LayoutTableRowsApart;

  /// <summary>
  /// Emulate Word 97 East Asian line breaking.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.UseWord97LineBreakRules))]
  public bool? UseWord97LineBreakRules
  {
    get => GetProperty(ref _UseWord97LineBreakRules);
    set => SetProperty(ref _UseWord97LineBreakRules, value);
  }
  private bool? _UseWord97LineBreakRules;

  /// <summary>
  /// Do not allow floating tables to break across pages.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoNotBreakWrappedTables))]
  public bool? DoNotBreakWrappedTables
  {
    get => GetProperty(ref _DoNotBreakWrappedTables);
    set => SetProperty(ref _DoNotBreakWrappedTables, value);
  }
  private bool? _DoNotBreakWrappedTables;

  /// <summary>
  /// Do not snap to document grid in table cells with objects.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoNotSnapToGridInCell))]
  public bool? DoNotSnapToGridInCell
  {
    get => GetProperty(ref _DoNotSnapToGridInCell);
    set => SetProperty(ref _DoNotSnapToGridInCell, value);
  }
  private bool? _DoNotSnapToGridInCell;

  /// <summary>
  /// Select field when first or last character is selected.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SelectFieldWithFirstOrLastChar))]
  public bool? SelectFieldWithFirstOrLastChar
  {
    get => GetProperty(ref _SelectFieldWithFirstOrLastChar);
    set => SetProperty(ref _SelectFieldWithFirstOrLastChar, value);
  }
  private bool? _SelectFieldWithFirstOrLastChar;

  /// <summary>
  /// Use legacy Ethiopic and Amharic line breaking rules.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.ApplyBreakingRules))]
  public bool? ApplyBreakingRules
  {
    get => GetProperty(ref _ApplyBreakingRules);
    set => SetProperty(ref _ApplyBreakingRules, value);
  }
  private bool? _ApplyBreakingRules;

  /// <summary>
  /// Do not allow hanging punctuation with character grid.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoNotWrapTextWithPunctuation))]
  public bool? DoNotWrapTextWithPunctuation
  {
    get => GetProperty(ref _DoNotWrapTextWithPunctuation);
    set => SetProperty(ref _DoNotWrapTextWithPunctuation, value);
  }
  private bool? _DoNotWrapTextWithPunctuation;

  /// <summary>
  /// Do not compress compressible characters when using document grid.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoNotUseEastAsianBreakRules))]
  public bool? DoNotUseEastAsianBreakRules
  {
    get => GetProperty(ref _DoNotUseEastAsianBreakRules);
    set => SetProperty(ref _DoNotUseEastAsianBreakRules, value);
  }
  private bool? _DoNotUseEastAsianBreakRules;

  /// <summary>
  /// Emulate Word 2002 table style rules.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.UseWord2002TableStyleRules))]
  public bool? UseWord2002TableStyleRules
  {
    get => GetProperty(ref _UseWord2002TableStyleRules);
    set => SetProperty(ref _UseWord2002TableStyleRules, value);
  }
  private bool? _UseWord2002TableStyleRules;

  /// <summary>
  /// Allow tables to autofit into page margins.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.GrowAutofit))]
  public bool? GrowAutofit
  {
    get => GetProperty(ref _GrowAutofit);
    set => SetProperty(ref _GrowAutofit, value);
  }
  private bool? _GrowAutofit;

  /// <summary>
  /// Do not bypass East Asian/complex script layout code.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.UseFarEastLayout))]
  public bool? UseFarEastLayout
  {
    get => GetProperty(ref _UseFarEastLayout);
    set => SetProperty(ref _UseFarEastLayout, value);
  }
  private bool? _UseFarEastLayout;

  /// <summary>
  /// Do not automatically apply list paragraph style to bulleted/numbered text.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.UseNormalStyleForList))]
  public bool? UseNormalStyleForList
  {
    get => GetProperty(ref _UseNormalStyleForList);
    set => SetProperty(ref _UseNormalStyleForList, value);
  }
  private bool? _UseNormalStyleForList;

  /// <summary>
  /// Ignore hanging indent when creating tab stop after numbering.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoNotUseIndentAsNumberingTabStop))]
  public bool? DoNotUseIndentAsNumberingTabStop
  {
    get => GetProperty(ref _DoNotUseIndentAsNumberingTabStop);
    set => SetProperty(ref _DoNotUseIndentAsNumberingTabStop, value);
  }
  private bool? _DoNotUseIndentAsNumberingTabStop;

  /// <summary>
  /// Use alternate set of East Asian line breaking rules.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.UseAltKinsokuLineBreakRules))]
  public bool? UseAltKinsokuLineBreakRules
  {
    get => GetProperty(ref _UseAltKinsokuLineBreakRules);
    set => SetProperty(ref _UseAltKinsokuLineBreakRules, value);
  }
  private bool? _UseAltKinsokuLineBreakRules;

  /// <summary>
  /// Allow contextual spacing of paragraphs in tables.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.AllowSpaceOfSameStyleInTable))]
  public bool? AllowSpaceOfSameStyleInTable
  {
    get => GetProperty(ref _AllowSpaceOfSameStyleInTable);
    set => SetProperty(ref _AllowSpaceOfSameStyleInTable, value);
  }
  private bool? _AllowSpaceOfSameStyleInTable;

  /// <summary>
  /// Do not ignore floating objects when calculating paragraph indentation.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoNotSuppressIndentation))]
  public bool? DoNotSuppressIndentation
  {
    get => GetProperty(ref _DoNotSuppressIndentation);
    set => SetProperty(ref _DoNotSuppressIndentation, value);
  }
  private bool? _DoNotSuppressIndentation;

  /// <summary>
  /// Do not autofit tables to fit next to wrapped objects.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoNotAutofitConstrainedTables))]
  public bool? DoNotAutofitConstrainedTables
  {
    get => GetProperty(ref _DoNotAutofitConstrainedTables);
    set => SetProperty(ref _DoNotAutofitConstrainedTables, value);
  }
  private bool? _DoNotAutofitConstrainedTables;

  /// <summary>
  /// Allow table columns to exceed preferred widths of constituent cells.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.AutofitToFirstFixedWidthCell))]
  public bool? AutofitToFirstFixedWidthCell
  {
    get => GetProperty(ref _AutofitToFirstFixedWidthCell);
    set => SetProperty(ref _AutofitToFirstFixedWidthCell, value);
  }
  private bool? _AutofitToFirstFixedWidthCell;

  /// <summary>
  /// Underline following character following numbering.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.UnderlineTabInNumberingList))]
  public bool? UnderlineTabInNumberingList
  {
    get => GetProperty(ref _UnderlineTabInNumberingList);
    set => SetProperty(ref _UnderlineTabInNumberingList, value);
  }
  private bool? _UnderlineTabInNumberingList;

  /// <summary>
  /// Always use fixed width for Hangul characters.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DisplayHangulFixedWidth))]
  public bool? DisplayHangulFixedWidth
  {
    get => GetProperty(ref _DisplayHangulFixedWidth);
    set => SetProperty(ref _DisplayHangulFixedWidth, value);
  }
  private bool? _DisplayHangulFixedWidth;

  /// <summary>
  /// Always move paragraph mark to page after a page break.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SplitPageBreakAndParagraphMark))]
  public bool? SplitPageBreakAndParagraphMark
  {
    get => GetProperty(ref _SplitPageBreakAndParagraphMark);
    set => SetProperty(ref _SplitPageBreakAndParagraphMark, value);
  }
  private bool? _SplitPageBreakAndParagraphMark;

  /// <summary>
  /// Do not vertically align cells containing floating objects.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoNotVerticallyAlignCellWithShape))]
  public bool? DoNotVerticallyAlignCellWithShape
  {
    get => GetProperty(ref _DoNotVerticallyAlignCellWithShape);
    set => SetProperty(ref _DoNotVerticallyAlignCellWithShape, value);
  }
  private bool? _DoNotVerticallyAlignCellWithShape;

  /// <summary>
  /// Do not break table rows around floating tables.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoNotBreakConstrainedForcedTable))]
  public bool? DoNotBreakConstrainedForcedTable
  {
    get => GetProperty(ref _DoNotBreakConstrainedForcedTable);
    set => SetProperty(ref _DoNotBreakConstrainedForcedTable, value);
  }
  private bool? _DoNotBreakConstrainedForcedTable;

  /// <summary>
  /// Ignore vertical alignment in textboxes.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoNotVerticallyAlignInTextBox))]
  public bool? DoNotVerticallyAlignInTextBox
  {
    get => GetProperty(ref _DoNotVerticallyAlignInTextBox);
    set => SetProperty(ref _DoNotVerticallyAlignInTextBox, value);
  }
  private bool? _DoNotVerticallyAlignInTextBox;

  /// <summary>
  /// Use ANSI kerning pairs from fonts.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.UseAnsiKerningPairs))]
  public bool? UseAnsiKerningPairs
  {
    get => GetProperty(ref _UseAnsiKerningPairs);
    set => SetProperty(ref _UseAnsiKerningPairs, value);
  }
  private bool? _UseAnsiKerningPairs;

  /// <summary>
  /// Use cached paragraph information for column balancing.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.CachedColumnBalance))]
  public bool? CachedColumnBalance
  {
    get => GetProperty(ref _CachedColumnBalance);
    set => SetProperty(ref _CachedColumnBalance, value);
  }
  private bool? _CachedColumnBalance;

  /// <summary>
  /// Compatibility settings collection for additional options.
  /// </summary>
  public OtherSettings OtherSettings { get => _OtherSettings ??= new OtherSettings(this, GetBackstageObject()); }
  private OtherSettings? _OtherSettings;
}
