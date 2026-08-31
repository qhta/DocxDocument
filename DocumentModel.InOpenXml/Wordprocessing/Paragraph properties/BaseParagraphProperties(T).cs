namespace DocumentModel.Wordprocessing;

/// <summary>
/// Base interface for all paragraph properties classes in a WordprocessingML document.
/// Contains common properties for controlling paragraph formatting, layout, alignment, borders, spacing, indentation, and advanced typography features.
/// </summary>
[DirectAccess]
public abstract partial class BaseParagraphProperties<T>: ModelElement<T> //, IBaseParagraphProperties
  where T: DX.OpenXmlCompositeElement
{
  /// <summary>
  /// Indicates whether the paragraph should be kept on the same page as the next paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.KeepNext))]
  public bool? KeepNext
  {
    get => _KeepNext ??= (bool?)GetProperty<bool?>(GetBackstageElement(), nameof(DXW.ParagraphProperties.KeepNext));
    set => UpdateField(ref _KeepNext, value, nameof(KeepNext));
  }
  private bool? _KeepNext;

  /// <summary>
  /// Indicates whether all lines in the paragraph should be kept together on the same page.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.KeepLines))]
  public bool? KeepLines
  {
    get => _KeepLines ??= (bool?)GetProperty<bool?>(GetBackstageElement(), nameof(DXW.ParagraphProperties.KeepLines));
    set => UpdateField(ref _KeepLines, value, nameof(KeepLines));
  }
  private bool? _KeepLines;

  /// <summary>
  /// Indicates whether a page break should be inserted before the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.PageBreakBefore))]
  public bool? PageBreakBefore
  {
    get => _PageBreakBefore ??=
      (bool?)GetProperty<bool?>(GetBackstageElement(), nameof(DXW.ParagraphProperties.PageBreakBefore));
    set => UpdateField(ref _PageBreakBefore, value, nameof(PageBreakBefore));
  }
  private bool? _PageBreakBefore;

  /// <summary>
  /// Frame properties for the paragraph, specifying frame layout and positioning.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.FrameProperties))]
  public FrameProperties? FrameProperties
  {
    get => _FrameProperties ??=
      (FrameProperties?)GetProperty<FrameProperties?>(GetBackstageElement(),
        nameof(DXW.ParagraphProperties.FrameProperties));
    set => UpdateField(ref _FrameProperties, value, nameof(FrameProperties));
  }
  private FrameProperties? _FrameProperties;

  /// <summary>
  /// Indicates whether widow and orphan control is enabled for the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.WidowControl))]
  public bool? WidowControl
  {
    get => _WidowControl ??=
      (bool?)GetProperty<bool?>(GetBackstageElement(), nameof(DXW.ParagraphProperties.WidowControl));
    set => UpdateField(ref _WidowControl, value, nameof(WidowControl));
  }
  private bool? _WidowControl;

  /// <summary>
  /// Indicates whether line numbers should be suppressed for the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.SuppressLineNumbers))]
  public bool? SuppressLineNumbers
  {
    get => _SuppressLineNumbers ??=
      (bool?)GetProperty<bool?>(GetBackstageElement(), nameof(DXW.ParagraphProperties.SuppressLineNumbers));
    set => UpdateField(ref _SuppressLineNumbers, value, nameof(SuppressLineNumbers));
  }
  private bool? _SuppressLineNumbers;

  /// <summary>
  /// Border settings for the paragraph, specifying borders on all sides and between paragraphs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.ParagraphBorders))]
  public ParagraphBorders? Borders
  {
    get => _borders ??= (ParagraphBorders?)GetProperty<ParagraphBorders?>(GetBackstageElement(),
      nameof(DXW.ParagraphProperties.ParagraphBorders));
    set => UpdateField(ref _borders, value, nameof(Borders));
  }
  private ParagraphBorders? _borders;

  /// <summary>
  /// Shading (background color and pattern) for the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.Shading))]
  public Shading? Shading
  {
    get => _Shading ??= (Shading?)GetProperty<Shading?>(GetBackstageElement(), nameof(DXW.ParagraphProperties.Shading));
    set => UpdateField(ref _Shading, value, nameof(Shading));
  }
  private Shading? _Shading;

  /// <summary>
  /// Tab stop settings for the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.Tabs))]
  public Tabs? Tabs
  {
    get => _Tabs ??= (Tabs?)GetProperty<Tabs?>(GetBackstageElement(), nameof(DXW.ParagraphProperties.Tabs));
    set => UpdateField(ref _Tabs, value, nameof(Tabs));
  }
  private Tabs? _Tabs;

  /// <summary>
  /// Indicates whether automatic hyphenation is suppressed for the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.SuppressAutoHyphens))]
  public bool? SuppressAutoHyphens
  {
    get => _SuppressAutoHyphens ??=
      (bool?)GetProperty<bool?>(GetBackstageElement(), nameof(DXW.ParagraphProperties.SuppressAutoHyphens));
    set => UpdateField(ref _SuppressAutoHyphens, value, nameof(SuppressAutoHyphens));
  }
  private bool? _SuppressAutoHyphens;

  /// <summary>
  /// Indicates whether kinsoku shori (line breaking rules for East Asian text) is enabled.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.Kinsoku))]
  public bool? Kinsoku
  {
    get => _Kinsoku ??= (bool?)GetProperty<bool?>(GetBackstageElement(), nameof(DXW.ParagraphProperties.Kinsoku));
    set => UpdateField(ref _Kinsoku, value, nameof(Kinsoku));
  }
  private bool? _Kinsoku;

  /// <summary>
  /// Indicates whether word wrapping is enabled for the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.WordWrap))]
  public bool? WordWrap
  {
    get => _WordWrap ??= (bool?)GetProperty<bool?>(GetBackstageElement(), nameof(DXW.ParagraphProperties.WordWrap));
    set => UpdateField(ref _WordWrap, value, nameof(WordWrap));
  }
  private bool? _WordWrap;

  /// <summary>
  /// Indicates whether overflow punctuation is allowed at the end of a line.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.OverflowPunctuation))]
  public bool? OverflowPunctuation
  {
    get => _OverflowPunctuation ??=
      (bool?)GetProperty<bool?>(GetBackstageElement(), nameof(DXW.ParagraphProperties.OverflowPunctuation));
    set => UpdateField(ref _OverflowPunctuation, value, nameof(OverflowPunctuation));
  }
  private bool? _OverflowPunctuation;

  /// <summary>
  /// Indicates whether top line punctuation is enabled for the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.TopLinePunctuation))]
  public bool? TopLinePunctuation
  {
    get => _TopLinePunctuation ??=
      (bool?)GetProperty<bool?>(GetBackstageElement(), nameof(DXW.ParagraphProperties.TopLinePunctuation));
    set => UpdateField(ref _TopLinePunctuation, value, nameof(TopLinePunctuation));
  }
  private bool? _TopLinePunctuation;

  /// <summary>
  /// Indicates whether automatic spacing is added between East Asian and Latin text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.AutoSpaceDE))]
  public bool? AutoSpaceDE
  {
    get => _AutoSpaceDE ??=
      (bool?)GetProperty<bool?>(GetBackstageElement(), nameof(DXW.ParagraphProperties.AutoSpaceDE));
    set => UpdateField(ref _AutoSpaceDE, value, nameof(AutoSpaceDE));
  }
  private bool? _AutoSpaceDE;

  /// <summary>
  /// Indicates whether automatic spacing is added between East Asian and numeric text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.AutoSpaceDN))]
  public bool? AutoSpaceDN
  {
    get => _AutoSpaceDN ??=
      (bool?)GetProperty<bool?>(GetBackstageElement(), nameof(DXW.ParagraphProperties.AutoSpaceDN));
    set => UpdateField(ref _AutoSpaceDN, value, nameof(AutoSpaceDN));
  }
  private bool? _AutoSpaceDN;

  /// <summary>
  /// Indicates whether the paragraph is formatted for bidirectional (right-to-left) text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.BiDi))]
  public bool? BiDi
  {
    get => _BiDi ??= (bool?)GetProperty<bool?>(GetBackstageElement(), nameof(DXW.ParagraphProperties.BiDi));
    set => UpdateField(ref _BiDi, value, nameof(BiDi));
  }
  private bool? _BiDi;

  /// <summary>
  /// Indicates whether the right indent should be automatically adjusted for the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.AdjustRightIndent))]
  public bool? AdjustRightIndent
  {
    get => _AdjustRightIndent ??=
      (bool?)GetProperty<bool?>(GetBackstageElement(), nameof(DXW.ParagraphProperties.AdjustRightIndent));
    set => UpdateField(ref _AdjustRightIndent, value, nameof(AdjustRightIndent));
  }
  private bool? _AdjustRightIndent;

  /// <summary>
  /// Indicates whether the paragraph should snap to the document grid.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.SnapToGrid))]
  public bool? SnapToGrid
  {
    get => _SnapToGrid ??= (bool?)GetProperty<bool?>(GetBackstageElement(), nameof(DXW.ParagraphProperties.SnapToGrid));
    set => UpdateField(ref _SnapToGrid, value, nameof(SnapToGrid));
  }
  private bool? _SnapToGrid;

  /// <summary>
  /// Spacing above the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlLoadData(nameof(LoadBefore))]
  [OpenXmlUpdateData(nameof(UpdateBefore))]
  public ParagraphSpacing? SpacingBefore
  {
    get => _SpacingBefore ??= LoadBefore(GetBackstageElement());
    set => UpdateField(ref _SpacingBefore, value, nameof(SpacingBefore));
  }
  private ParagraphSpacing? _SpacingBefore;

  /// <summary>
  /// Spacing below the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlLoadData(nameof(LoadAfter))]
  [OpenXmlUpdateData(nameof(UpdateAfter))]
  public ParagraphSpacing? SpacingAfter
  {
    get => _SpacingAfter ??= LoadAfter(GetBackstageElement());
    set => UpdateField(ref _SpacingAfter, value, nameof(SpacingAfter));
  }
  private ParagraphSpacing? _SpacingAfter;

  /// <summary>
  /// Spacing between lines within the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlLoadData(nameof(LoadInterlines))]
  [OpenXmlUpdateData(nameof(UpdateInterlines))]
  public Interline? SpacingInterline
  {
    get => _SpacingInterline ??= LoadInterlines(GetBackstageElement());
    set => UpdateField(ref _SpacingInterline, value, nameof(SpacingInterline));
  }
  private Interline? _SpacingInterline;

  /// <summary>
  /// Indicates whether contextual spacing is enabled, allowing spacing to be determined by surrounding paragraphs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.ContextualSpacing))]
  public bool? SpacingByContext
  {
    get => _spacingByContext ??=
      (bool?)GetProperty<bool?>(GetBackstageElement(), nameof(DXW.ParagraphProperties.ContextualSpacing));
    set => UpdateField(ref _spacingByContext, value, nameof(SpacingByContext));
  }
  private bool? _spacingByContext;

  /// <summary>
  /// Left indentation settings for the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlLoadData(nameof(LoadLeftIndent))]
  [OpenXmlUpdateData(nameof(UpdateLeftIndent))]
  public ParagraphIndent? LeftIndent
  {
    get => _LeftIndent ??= LoadLeftIndent(GetBackstageElement());
    set => UpdateField(ref _LeftIndent, value, nameof(LeftIndent));
  }
  private ParagraphIndent? _LeftIndent;
  
  /// <summary>
  /// Right indentation settings for the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlLoadData(nameof(LoadRightIndent))]
  [OpenXmlUpdateData(nameof(UpdateRightIndent))]
  public ParagraphIndent? RightIndent
  {
    get => _RightIndent ??= LoadRightIndent(GetBackstageElement());
    set => UpdateField(ref _RightIndent, value, nameof(RightIndent));
  }
  private ParagraphIndent? _RightIndent;
  
  /// <summary>
  /// Start indentation settings for the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlLoadData(nameof(LoadStartIndent))]
  [OpenXmlUpdateData(nameof(UpdateStartIndent))]
  public ParagraphIndent? StartIndent
  {
    get => _StartIndent ??= LoadStartIndent(GetBackstageElement());
    set => UpdateField(ref _StartIndent, value, nameof(StartIndent));
  }
  private ParagraphIndent? _StartIndent;

  /// <summary>
  /// End indentation settings for the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlLoadData(nameof(LoadEndIndent))]
  [OpenXmlUpdateData(nameof(UpdateEndIndent))]
  public ParagraphIndent? EndIndent
  {
    get => _EndIndent ??= LoadEndIndent(GetBackstageElement());
    set => UpdateField(ref _EndIndent, value, nameof(EndIndent));
  }
  private ParagraphIndent? _EndIndent;

  /// <summary>
  /// Hanging indentation settings for the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlLoadData(nameof(LoadHangingIndent))]
  [OpenXmlUpdateData(nameof(UpdateHangingIndent))]
  public ParagraphIndent? HangingIndent
  {
    get => _HangingIndent ??= LoadHangingIndent(GetBackstageElement());
    set => UpdateField(ref _HangingIndent, value, nameof(HangingIndent));
  }
  private ParagraphIndent? _HangingIndent;

  /// <summary>
  /// FirstLine indentation settings for the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlLoadData(nameof(LoadFirstLineIndent))]
  [OpenXmlUpdateData(nameof(UpdateFirstLineIndent))]
  public ParagraphIndent? FirstLineIndent
  {
    get => _FirstLineIndent ??= LoadFirstLineIndent(GetBackstageElement());
    set => UpdateField(ref _FirstLineIndent, value, nameof(FirstLineIndent));
  }
  private ParagraphIndent? _FirstLineIndent;

  /// <summary>
  /// Indicates whether mirror indents are enabled for the paragraph (used for facing pages).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.MirrorIndents))]
  public bool? MirrorIndents
  {
    get => _MirrorIndents ??=
      (bool?)GetProperty<bool?>(GetBackstageElement(), nameof(DXW.ParagraphProperties.MirrorIndents));
    set => UpdateField(ref _MirrorIndents, value, nameof(MirrorIndents));
  }
  private bool? _MirrorIndents;

  /// <summary>
  /// Indicates whether paragraph overlap is suppressed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.SuppressOverlap))]
  public bool? SuppressOverlap
  {
    get => _SuppressOverlap ??=
      (bool?)GetProperty<bool?>(GetBackstageElement(), nameof(DXW.ParagraphProperties.SuppressOverlap));
    set => UpdateField(ref _SuppressOverlap, value, nameof(SuppressOverlap));
  }
  private bool? _SuppressOverlap;

  /// <summary>
  /// Justification setting for the paragraph (e.g., left, right, center, both).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.Justification))]
  public Justification? Justification
  {
    get => _Justification ??=
      (Justification?)GetProperty<Justification?>(GetBackstageElement(), nameof(DXW.ParagraphProperties.Justification));
    set => UpdateField(ref _Justification, value, nameof(Justification));
  }
  private Justification? _Justification;

  /// <summary>
  /// Text direction for the paragraph (e.g., left-to-right, right-to-left, top-to-bottom).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.TextDirection))]
  public TextDirection? TextDirection
  {
    get => _TextDirection ??=
      (TextDirection?)GetProperty<TextDirection?>(GetBackstageElement(), nameof(DXW.ParagraphProperties.TextDirection));
    set => UpdateField(ref _TextDirection, value, nameof(TextDirection));
  }
  private TextDirection? _TextDirection;

  /// <summary>
  /// Vertical text alignment for the paragraph (e.g., baseline, top, center, bottom).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.TextAlignment))]
  public VerticalTextAlignment? VerticalTextAlignment
  {
    get => _verticalTextAlignment ??=
      (VerticalTextAlignment?)GetProperty<VerticalTextAlignment?>(GetBackstageElement(),
        nameof(DXW.ParagraphProperties.TextAlignment));
    set => UpdateField(ref _verticalTextAlignment, value, nameof(VerticalTextAlignment));
  }
  private VerticalTextAlignment? _verticalTextAlignment;

  /// <summary>
  /// Text box tight wrap setting for the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.TextBoxTightWrap))]
  public TextBoxTightWrap? TextBoxTightWrap
  {
    get => _TextBoxTightWrap ??= (TextBoxTightWrap?)GetProperty<TextBoxTightWrap?>(GetBackstageElement(),
      nameof(DXW.ParagraphProperties.TextBoxTightWrap));
    set => UpdateField(ref _TextBoxTightWrap, value, nameof(TextBoxTightWrap));
  }
  private TextBoxTightWrap? _TextBoxTightWrap;

  /// <summary>
  /// Outline level for the paragraph, used for document structure and navigation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.OutlineLevel))]
  public OutlineLevel? OutlineLevel
  {
    get => _OutlineLevel ??=
      (OutlineLevel?)GetProperty<OutlineLevel?>(GetBackstageElement(), nameof(DXW.ParagraphProperties.OutlineLevel));
    set => UpdateField(ref _OutlineLevel, value, nameof(OutlineLevel));
  }
  private OutlineLevel? _OutlineLevel;

  /// <summary>
  /// Numbering properties for the paragraph, specifying list and outline numbering.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.ParagraphProperties.NumberingProperties))]
  public NumberingProperties? NumberingProperties
  {
    get => _NumberingProperties ??= (NumberingProperties?)GetProperty<NumberingProperties?>(GetBackstageElement(),
      nameof(DXW.ParagraphProperties.NumberingProperties));
    set => UpdateField(ref _NumberingProperties, value, nameof(NumberingProperties));
  }
  private NumberingProperties? _NumberingProperties;

  /// <summary>
  /// Loads the spacing information that appears before a paragraph from the specified OpenXmlElement.
  /// </summary>
  /// <remarks>This method inspects the provided OpenXmlElement for spacing properties related to the space
  /// before a paragraph. If no relevant spacing information is present, the method performs no action.</remarks>
  /// <param name = "openXmlElement">The OpenXmlElement instance from which
  /// to extract the 'before' paragraph spacing settings. Must not be null.</param>
  public ParagraphSpacing? LoadBefore(DX.OpenXmlElement? openXmlElement)
  {
    if (openXmlElement == null)
      return null;

    var paragraphSpacing = openXmlElement.GetType().GetProperty("SpacingBetweenLines")?.GetValue(openXmlElement);
    if (paragraphSpacing is DXW.SpacingBetweenLines source)
    {
      if (source.Before == null && source.BeforeLines == null && source.BeforeAutoSpacing == null)
        return null;

      _SpacingBefore = new ParagraphSpacing();
      _SpacingBefore.FromOpenXml(source.Before, source.BeforeLines, source.BeforeAutoSpacing);
      return _SpacingBefore;
    }
    return null;
  }

  /// <summary>
  /// Updates the spacing before a paragraph by setting the corresponding properties
  /// on the specified OpenXmlElement.
  /// </summary>
  /// <remarks>This method applies the values from the 'Before' property, if present, to the
  /// 'SpacingBetweenLines' property of the provided OpenXmlElement.
  /// If 'Before' is null, no changes are made.</remarks>
  /// <param name = "openXmlElement">The OpenXmlElement to update with spacing information.
  /// Must not be null and should support a 'SpacingBetweenLines'
  /// property.</param>
  public void UpdateBefore(DX.OpenXmlElement openXmlElement)
  {
    if (SpacingBefore == null)
      return;

    var paragraphSpacing = openXmlElement.GetType().GetProperty("SpacingBetweenLines")?.GetValue(openXmlElement);
    if (paragraphSpacing is not DXW.SpacingBetweenLines target)
    {
      target = new DXW.SpacingBetweenLines();
      openXmlElement.GetType().GetProperty("SpacingBetweenLines")?.SetValue(openXmlElement, target);
    }
    var (sourceVal, sourceLines, sourceAutoSpacing) = SpacingBefore.ToOpenXml();
    if (sourceVal != null)
      target.Before = sourceVal;
    if (sourceLines != null)
      target.BeforeLines = sourceLines.Value;
    if (sourceAutoSpacing != null)
      target.BeforeAutoSpacing = sourceAutoSpacing.Value;
  }

  /// <summary>
  /// Loads the spacing information that appears after a paragraph from the specified OpenXmlElement.
  /// </summary>
  /// <remarks>This method inspects the provided OpenXmlElement for spacing properties related to the space
  /// after a paragraph. If no relevant spacing information is present, the method performs no action.</remarks>
  /// <param name = "openXmlElement">The OpenXmlElement instance from which
  /// to extract the 'After' paragraph spacing settings. Must not be null.</param>
  public ParagraphSpacing? LoadAfter(DX.OpenXmlElement? openXmlElement)
  {
    if (openXmlElement == null)
      return null;

    var paragraphSpacing = openXmlElement.GetType().GetProperty("SpacingBetweenLines")?.GetValue(openXmlElement);
    if (paragraphSpacing is DXW.SpacingBetweenLines source)
    {
      if (source.After == null && source.AfterLines == null && source.AfterAutoSpacing == null)
        return null;

      _SpacingAfter = new ParagraphSpacing();
      _SpacingAfter.FromOpenXml(source.After, source.AfterLines, source.AfterAutoSpacing);
      return _SpacingAfter;
    }
    return null;
  }

  /// <summary>
  /// Updates the spacing after a paragraph by setting the corresponding properties
  /// on the specified OpenXmlElement.
  /// </summary>
  /// <remarks>This method applies the values from the 'After' property, if present, to the
  /// 'SpacingBetweenLines' property of the provided OpenXmlElement.
  /// If 'After' is null, no changes are made.</remarks>
  /// <param name = "openXmlElement">The OpenXmlElement to update with spacing information.
  /// Must not be null and should support a 'SpacingBetweenLines'
  /// property.</param>
  public void UpdateAfter(DX.OpenXmlElement openXmlElement)
  {
    if (SpacingAfter == null)
      return;

    var paragraphSpacing = openXmlElement.GetType().GetProperty("SpacingBetweenLines")?.GetValue(openXmlElement);
    if (paragraphSpacing is not DXW.SpacingBetweenLines target)
    {
      target = new DXW.SpacingBetweenLines();
      openXmlElement.GetType().GetProperty("SpacingBetweenLines")?.SetValue(openXmlElement, target);
    }
    var (sourceVal, sourceLines, sourceAutoSpacing) = SpacingAfter.ToOpenXml();
    if (sourceVal != null)
      target.After = sourceVal;
    if (sourceLines != null)
      target.AfterLines = sourceLines.Value;
    if (sourceAutoSpacing != null)
      target.AfterAutoSpacing = sourceAutoSpacing.Value;
  }

  /// <summary>
  /// Loads paragraph line spacing information from the specified OpenXmlElement and updates the Interlines property
  /// accordingly.
  /// </summary>
  /// <remarks>If the specified element does not contain line spacing information, the Interlines property is
  /// not modified.</remarks>
  /// <param name = "openXmlElement">The OpenXmlElement instance from which to extract line spacing information. Must represent a paragraph element
  /// that may contain spacing settings.</param>
  public Interline? LoadInterlines(DX.OpenXmlElement? openXmlElement)
  {
    if (openXmlElement == null)
      return null;

    var paragraphSpacing = openXmlElement.GetType().GetProperty("SpacingBetweenLines")?.GetValue(openXmlElement);
    if (paragraphSpacing is DXW.SpacingBetweenLines source)
    {
      if (source.Line == null && source.LineRule == null)
        return null;

      _SpacingInterline = new Interline
      {
        Distance = (source.Line?.Value) != null ? new Twips(source.Line.Value) : null,
        Rule = source.LineRule?.GetEnumValue<DXW.LineSpacingRuleValues, LineSpacingRule>()
      };
      return _SpacingInterline;
    }
    return null;
  }

  /// <summary>
  /// Updates the line spacing properties of the specified OpenXmlElement to match the current interline settings.
  /// </summary>
  /// <remarks>If the interline settings are not defined, this method performs no action. The method creates or
  /// updates the SpacingBetweenLines property on the provided element as needed.</remarks>
  /// <param name = "openXmlElement">The OpenXmlElement whose line spacing properties will be updated. Must support a property named
  /// "SpacingBetweenLines" compatible with WordprocessingML.</param>
  public void UpdateInterlines(DX.OpenXmlElement openXmlElement)
  {
    if (SpacingInterline == null)
      return;

    var paragraphSpacing = openXmlElement.GetType().GetProperty("SpacingBetweenLines")?.GetValue(openXmlElement);
    if (paragraphSpacing is not DXW.SpacingBetweenLines target)
    {
      target = new DXW.SpacingBetweenLines();
      openXmlElement.GetType().GetProperty("SpacingBetweenLines")?.SetValue(openXmlElement, target);
    }
    if (SpacingInterline.Distance != null)
      target.Line = SpacingInterline.Distance.IntValue.ToString();
    if (SpacingInterline.Rule != null)
      target.LineRule =
        EnumTypeConverter.CreateOpenXmlEnumValue<DXW.LineSpacingRuleValues, LineSpacingRule>(SpacingInterline.Rule
          .Value);
  }

  /// <summary>
  /// Loads the left indentation settings for the paragraph from the specified OpenXmlElement.
  /// </summary>
  /// <param name="openXmlElement">The OpenXmlElement instance from which to extract left indentation information. Must represent a paragraph element
  /// that may contain indentation settings.</param>
  /// <returns>The left indentation settings if available; otherwise, null.</returns>
  public ParagraphIndent? LoadLeftIndent(DX.OpenXmlElement? openXmlElement)
  {
    if (openXmlElement == null)
      return null;

    var paragraphIndent = openXmlElement.GetType().GetProperty("Indentation")?.GetValue(openXmlElement);
    if (paragraphIndent is DXW.Indentation source)
    {
      if (source.Left == null && source.LeftChars == null)
        return null;

      _LeftIndent = new ParagraphIndent
      {
        Distance = (source.Left?.Value) != null ? new Twips(source.Left.Value) : null,
        Chars = source.LeftChars?.Value
      };
      return _LeftIndent;
    }
    return null;
  }
  
  /// <summary>
  /// Updates the left indentation properties of the specified OpenXmlElement to match the current left indentation settings.
  /// </summary>
  /// <remarks>If the left indentation settings are not defined, this method performs no action. The method creates or
  /// updates the Indentation property on the provided element as needed.</remarks>
  /// <param name = "openXmlElement">The OpenXmlElement whose left indentation properties will be updated. Must support a property named
  /// "Indentation" compatible with WordprocessingML.</param>   
  public void UpdateLeftIndent(DX.OpenXmlElement openXmlElement)
  {
    if (LeftIndent == null)
      return;

    var indentation = openXmlElement.GetType().GetProperty("Indentation")?.GetValue(openXmlElement);
    if (indentation is not DXW.Indentation target)
    {
      target = new DXW.Indentation();
      openXmlElement.GetType().GetProperty("Indentation")?.SetValue(openXmlElement, target);
    }
    if (LeftIndent.Distance != null)
      target.Left = LeftIndent.Distance.IntValue.ToString();
    if (LeftIndent.Chars != null)
      target.LeftChars = LeftIndent.Chars.Value;
  }


  /// <summary>
  /// Loads the right indentation settings for the paragraph from the specified OpenXmlElement.
  /// </summary>
  /// <param name="openXmlElement">The OpenXmlElement instance from which to extract right indentation information. Must represent a paragraph element
  /// that may contain indentation settings.</param>
  /// <returns>The right indentation settings if available; otherwise, null.</returns>
  public ParagraphIndent? LoadRightIndent(DX.OpenXmlElement? openXmlElement)
  {
    if (openXmlElement == null)
      return null;

    var paragraphIndent = openXmlElement.GetType().GetProperty("Indentation")?.GetValue(openXmlElement);
    if (paragraphIndent is DXW.Indentation source)
    {
      if (source.Right == null && source.RightChars == null)
        return null;

      _RightIndent = new ParagraphIndent
      {
        Distance = (source.Right?.Value) != null ? new Twips(source.Right.Value) : null,
        Chars = source.RightChars?.Value
      };
      return _RightIndent;
    }
    return null;
  }

  /// <summary>
  /// Updates the right indentation properties of the specified OpenXmlElement to match the current right indentation settings.
  /// </summary>
  /// <remarks>If the right indentation settings are not defined, this method performs no action. The method creates or
  /// updates the Indentation property on the provided element as needed.</remarks>
  /// <param name = "openXmlElement">The OpenXmlElement whose right indentation properties will be updated. Must support a property named
  /// "Indentation" compatible with WordprocessingML.</param>   
  public void UpdateRightIndent(DX.OpenXmlElement openXmlElement)
  {
    if (RightIndent == null)
      return;

    var indentation = openXmlElement.GetType().GetProperty("Indentation")?.GetValue(openXmlElement);
    if (indentation is not DXW.Indentation target)
    {
      target = new DXW.Indentation();
      openXmlElement.GetType().GetProperty("Indentation")?.SetValue(openXmlElement, target);
    }
    if (RightIndent.Distance != null)
      target.Right = RightIndent.Distance.IntValue.ToString();
    if (RightIndent.Chars != null)
      target.RightChars = RightIndent.Chars.Value;
  }


  /// <summary>
  /// Loads the start indentation settings for the paragraph from the specified OpenXmlElement.
  /// </summary>
  /// <param name="openXmlElement">The OpenXmlElement instance from which to extract start indentation information. Must represent a paragraph element
  /// that may contain indentation settings.</param>
  /// <returns>The start indentation settings if available; otherwise, null.</returns>
  public ParagraphIndent? LoadStartIndent(DX.OpenXmlElement? openXmlElement)
  {
    if (openXmlElement == null)
      return null;

    var paragraphIndent = openXmlElement.GetType().GetProperty("Indentation")?.GetValue(openXmlElement);
    if (paragraphIndent is DXW.Indentation source)
    {
      if (source.Start == null && source.StartCharacters == null)
        return null;

      _StartIndent = new ParagraphIndent
      {
        Distance = (source.Start?.Value) != null ? new Twips(source.Start.Value) : null,
        Chars = source.StartCharacters?.Value
      };
      return _StartIndent;
    }
    return null;
  }

  /// <summary>
  /// Updates the start indentation properties of the specified OpenXmlElement to match the current start indentation settings.
  /// </summary>
  /// <remarks>If the start indentation settings are not defined, this method performs no action. The method creates or
  /// updates the Indentation property on the provided element as needed.</remarks>
  /// <param name = "openXmlElement">The OpenXmlElement whose start indentation properties will be updated. Must support a property named
  /// "Indentation" compatible with WordprocessingML.</param>   
  public void UpdateStartIndent(DX.OpenXmlElement openXmlElement)
  {
    if (StartIndent == null)
      return;

    var indentation = openXmlElement.GetType().GetProperty("Indentation")?.GetValue(openXmlElement);
    if (indentation is not DXW.Indentation target)
    {
      target = new DXW.Indentation();
      openXmlElement.GetType().GetProperty("Indentation")?.SetValue(openXmlElement, target);
    }
    if (StartIndent.Distance != null)
      target.Start = StartIndent.Distance.IntValue.ToString();
    if (StartIndent.Chars != null)
      target.StartCharacters = StartIndent.Chars.Value;
  }


  /// <summary>
  /// Loads the end indentation settings for the paragraph from the specified OpenXmlElement.
  /// </summary>
  /// <param name="openXmlElement">The OpenXmlElement instance from which to extract end indentation information. Must represent a paragraph element
  /// that may contain indentation settings.</param>
  /// <returns>The end indentation settings if available; otherwise, null.</returns>
  public ParagraphIndent? LoadEndIndent(DX.OpenXmlElement? openXmlElement)
  {
    if (openXmlElement == null)
      return null;

    var paragraphIndent = openXmlElement.GetType().GetProperty("Indentation")?.GetValue(openXmlElement);
    if (paragraphIndent is DXW.Indentation source)
    {
      if (source.End == null && source.EndCharacters == null)
        return null;

      _EndIndent = new ParagraphIndent
      {
        Distance = (source.End?.Value) != null ? new Twips(source.End.Value) : null,
        Chars = source.EndCharacters?.Value
      };
      return _EndIndent;
    }
    return null;
  }

  /// <summary>
  /// Updates the end indentation properties of the specified OpenXmlElement to match the current end indentation settings.
  /// </summary>
  /// <remarks>If the end indentation settings are not defined, this method performs no action. The method creates or
  /// updates the Indentation property on the provided element as needed.</remarks>
  /// <param name = "openXmlElement">The OpenXmlElement whose end indentation properties will be updated. Must support a property named
  /// "Indentation" compatible with WordprocessingML.</param>   
  public void UpdateEndIndent(DX.OpenXmlElement openXmlElement)
  {
    if (EndIndent == null)
      return;

    var indentation = openXmlElement.GetType().GetProperty("Indentation")?.GetValue(openXmlElement);
    if (indentation is not DXW.Indentation target)
    {
      target = new DXW.Indentation();
      openXmlElement.GetType().GetProperty("Indentation")?.SetValue(openXmlElement, target);
    }
    if (EndIndent.Distance != null)
      target.End = EndIndent.Distance.IntValue.ToString();
    if (EndIndent.Chars != null)
      target.EndCharacters = EndIndent.Chars.Value;
  }


  /// <summary>
  /// Loads the hanging indentation settings for the paragraph from the specified OpenXmlElement.
  /// </summary>
  /// <param name="openXmlElement">The OpenXmlElement instance from which to extract hanging indentation information. Must represent a paragraph element
  /// that may contain indentation settings.</param>
  /// <returns>The hanging indentation settings if available; otherwise, null.</returns>
  public ParagraphIndent? LoadHangingIndent(DX.OpenXmlElement? openXmlElement)
  {
    if (openXmlElement == null)
      return null;

    var paragraphIndent = openXmlElement.GetType().GetProperty("Indentation")?.GetValue(openXmlElement);
    if (paragraphIndent is DXW.Indentation source)
    {
      if (source.Hanging == null && source.HangingChars == null)
        return null;

      _HangingIndent = new ParagraphIndent
      {
        Distance = (source.Hanging?.Value) != null ? new Twips(source.Hanging.Value) : null,
        Chars = source.HangingChars?.Value
      };
      return _HangingIndent;
    }
    return null;
  }

  /// <summary>
  /// Updates the hanging indentation properties of the specified OpenXmlElement to match the current hanging indentation settings.
  /// </summary>
  /// <remarks>If the hanging indentation settings are not defined, this method performs no action. The method creates or
  /// updates the Indentation property on the provided element as needed.</remarks>
  /// <param name = "openXmlElement">The OpenXmlElement whose hanging indentation properties will be updated. Must support a property named
  /// "Indentation" compatible with WordprocessingML.</param>   
  public void UpdateHangingIndent(DX.OpenXmlElement openXmlElement)
  {
    if (HangingIndent == null)
      return;

    var indentation = openXmlElement.GetType().GetProperty("Indentation")?.GetValue(openXmlElement);
    if (indentation is not DXW.Indentation target)
    {
      target = new DXW.Indentation();
      openXmlElement.GetType().GetProperty("Indentation")?.SetValue(openXmlElement, target);
    }
    if (HangingIndent.Distance != null)
      target.Hanging = HangingIndent.Distance.IntValue.ToString();
    if (HangingIndent.Chars != null)
      target.HangingChars = HangingIndent.Chars.Value;
  }


  /// <summary>
  /// Loads the firstline indentation settings for the paragraph from the specified OpenXmlElement.
  /// </summary>
  /// <param name="openXmlElement">The OpenXmlElement instance from which to extract firstline indentation information. Must represent a paragraph element
  /// that may contain indentation settings.</param>
  /// <returns>The firstline indentation settings if available; otherwise, null.</returns>
  public ParagraphIndent? LoadFirstLineIndent(DX.OpenXmlElement? openXmlElement)
  {
    if (openXmlElement == null)
      return null;

    var paragraphIndent = openXmlElement.GetType().GetProperty("Indentation")?.GetValue(openXmlElement);
    if (paragraphIndent is DXW.Indentation source)
    {
      if (source.FirstLine == null && source.FirstLineChars == null)
        return null;

      _FirstLineIndent = new ParagraphIndent
      {
        Distance = (source.FirstLine?.Value) != null ? new Twips(source.FirstLine.Value) : null,
        Chars = source.FirstLineChars?.Value
      };
      return _FirstLineIndent;
    }
    return null;
  }

  /// <summary>
  /// Updates the firstline indentation properties of the specified OpenXmlElement to match the current firstline indentation settings.
  /// </summary>
  /// <remarks>If the firstline indentation settings are not defined, this method performs no action. The method creates or
  /// updates the Indentation property on the provided element as needed.</remarks>
  /// <param name = "openXmlElement">The OpenXmlElement whose firstline indentation properties will be updated. Must support a property named
  /// "Indentation" compatible with WordprocessingML.</param>   
  public void UpdateFirstLineIndent(DX.OpenXmlElement openXmlElement)
  {
    if (FirstLineIndent == null)
      return;

    var indentation = openXmlElement.GetType().GetProperty("Indentation")?.GetValue(openXmlElement);
    if (indentation is not DXW.Indentation target)
    {
      target = new DXW.Indentation();
      openXmlElement.GetType().GetProperty("Indentation")?.SetValue(openXmlElement, target);
    }
    if (FirstLineIndent.Distance != null)
      target.FirstLine = FirstLineIndent.Distance.IntValue.ToString();
    if (FirstLineIndent.Chars != null)
      target.FirstLineChars = FirstLineIndent.Chars.Value;
  }


}

/// <summary>
/// Concrete class for BaseParagraphProperties.
/// </summary>
[DataContract]
[XmlRoot("BaseParagraphProperties", Namespace = "DocumentModel.Wordprocessing")]
public class BaseParagraphProperties: BaseParagraphProperties<DXW.ParagraphPropertiesBaseStyle> { }