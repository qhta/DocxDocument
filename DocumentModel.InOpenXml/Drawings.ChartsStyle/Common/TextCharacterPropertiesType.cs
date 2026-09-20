namespace DocumentModel.Drawings.ChartsStyle;

/// <summary>
/// Describes character-level formatting properties for text in chart elements, including font, style, language, effects, and hyperlinks.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.BlipFill</description></item>
/// <item><description>DocumentModel.Drawings.EffectDag</description></item>
/// <item><description>DocumentModel.Drawings.EffectList</description></item>
/// <item><description>DocumentModel.Drawings.ExtensionList</description></item>
/// <item><description>DocumentModel.Drawings.GradientFill</description></item>
/// <item><description>DocumentModel.Drawings.GroupFill</description></item>
/// <item><description>DocumentModel.Drawings.Highlight</description></item>
/// <item><description>DocumentModel.Drawings.HyperlinkOnClick</description></item>
/// <item><description>DocumentModel.Drawings.HyperlinkOnMouseOver</description></item>
/// <item><description>DocumentModel.Drawings.NoFill</description></item>
/// <item><description>DocumentModel.Drawings.PatternFill</description></item>
/// <item><description>DocumentModel.Drawings.SolidFill</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO13DCS.TextCharacterPropertiesType))]
[DataContract]
[XmlRoot("TextCharacterPropertiesType", Namespace = "DocumentModel.Drawings.ChartsStyle")]
public partial class TextCharacterPropertiesType: ModelElement<DXO13DCS.TextCharacterPropertiesType>
{
  /// <summary>
  /// Indicates if the smart tag is clean (backwards compatibility).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Outline))]
  public bool? SmtClean
  {
    get => GetElement(ref _SmtClean, GetBackstageObject(), typeof(DXD.Outline));
    set => SetProperty(ref _SmtClean, value);
  }
  private bool? _SmtClean;

  /// <summary>
  /// Identifier for the smart tag (backwards compatibility).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.NoFill))]
  public UInt32? SmtId
  {
    get => GetElement(ref _SmtId, GetBackstageObject(), typeof(DXD.NoFill));
    set => SetProperty(ref _SmtId, value);
  }
  private UInt32? _SmtId;

  /// <summary>
  /// Indicates if the text uses kumimoji (grouped characters).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextCharacterPropertiesType.Kumimoji))]
  public bool? Kumimoji
  {
    get => GetProperty(ref _Kumimoji, GetBackstageObject()?.Kumimoji);
    set => SetProperty(ref _Kumimoji, value);
  }
  private bool? _Kumimoji;

  /// <summary>
  /// Languages code for the text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextCharacterPropertiesType.Language))]
  public string? Language
  {
    get => GetProperty(ref _Language, GetBackstageObject()?.Language);
    set => SetProperty(ref _Language, value);
  }
  private string? _Language;

  /// <summary>
  /// Alternative language code for the text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextCharacterPropertiesType.AlternativeLanguage))]
  public string? AlternativeLanguage
  {
    get => GetProperty(ref _AlternativeLanguage, GetBackstageObject()?.AlternativeLanguage);
    set => SetProperty(ref _AlternativeLanguage, value);
  }
  private string? _AlternativeLanguage;

  /// <summary>
  /// TextFormat size for the text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextCharacterPropertiesType.FontSize))]
  public Int32? FontSize
  {
    get => GetProperty(ref _FontSize, GetBackstageObject()?.FontSize);
    set => SetProperty(ref _FontSize, value);
  }
  private Int32? _FontSize;

  /// <summary>
  /// Indicates if the text is bold.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextCharacterPropertiesType.Bold))]
  public bool? Bold
  {
    get => GetProperty(ref _Bold, GetBackstageObject()?.Bold);
    set => SetProperty(ref _Bold, value);
  }
  private bool? _Bold;

  /// <summary>
  /// Indicates if the text is italic.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextCharacterPropertiesType.Italic))]
  public bool? Italic
  {
    get => GetProperty(ref _Italic, GetBackstageObject()?.Italic);
    set => SetProperty(ref _Italic, value);
  }
  private bool? _Italic;

  /// <summary>
  /// Underline style for the text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextCharacterPropertiesType.Underline))]
  public TextUnderline? Underline
  {
    get => GetProperty(ref _Underline, GetBackstageObject()?.Underline);
    set => SetProperty(ref _Underline, value);
  }
  private TextUnderline? _Underline;

  /// <summary>
  /// Strike-through style for the text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextCharacterPropertiesType.Strike))]
  public TextStrike? Strike
  {
    get => GetProperty(ref _Strike, GetBackstageObject()?.Strike);
    set => SetProperty(ref _Strike, value);
  }
  private TextStrike? _Strike;

  /// <summary>
  /// Kerning value for the text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextCharacterPropertiesType.Kerning))]
  public Int32? Kerning
  {
    get => GetProperty(ref _Kerning, GetBackstageObject()?.Kerning);
    set => SetProperty(ref _Kerning, value);
  }
  private Int32? _Kerning;

  /// <summary>
  /// Capitalization style for the text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextCharacterPropertiesType.Capital))]
  public TextCaps? Capital
  {
    get => GetProperty(ref _Capital, GetBackstageObject()?.Capital);
    set => SetProperty(ref _Capital, value);
  }
  private TextCaps? _Capital;

  /// <summary>
  /// Spacing value between characters.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextCharacterPropertiesType.Spacing))]
  public Int32? Spacing
  {
    get => GetProperty(ref _Spacing, GetBackstageObject()?.Spacing);
    set => SetProperty(ref _Spacing, value);
  }
  private Int32? _Spacing;

  /// <summary>
  /// Indicates if the text height is normalized.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextCharacterPropertiesType.NormalizeHeight))]
  public bool? NormalizeHeight
  {
    get => GetProperty(ref _NormalizeHeight, GetBackstageObject()?.NormalizeHeight);
    set => SetProperty(ref _NormalizeHeight, value);
  }
  private bool? _NormalizeHeight;

  /// <summary>
  /// Baseline offset for the text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextCharacterPropertiesType.Baseline))]
  public Int32? Baseline
  {
    get => GetProperty(ref _Baseline, GetBackstageObject()?.Baseline);
    set => SetProperty(ref _Baseline, value);
  }
  private Int32? _Baseline;

  /// <summary>
  /// Indicates if proofing is disabled for the text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextCharacterPropertiesType.NoProof))]
  public bool? NoProof
  {
    get => GetProperty(ref _NoProof, GetBackstageObject()?.NoProof);
    set => SetProperty(ref _NoProof, value);
  }
  private bool? _NoProof;

  /// <summary>
  /// Indicates if the text is marked as dirty (needs reprocessing).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextCharacterPropertiesType.Dirty))]
  public bool? Dirty
  {
    get => GetProperty(ref _Dirty, GetBackstageObject()?.Dirty);
    set => SetProperty(ref _Dirty, value);
  }
  private bool? _Dirty;

  /// <summary>
  /// Indicates if the text contains a spelling error.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextCharacterPropertiesType.SpellingError))]
  public bool? SpellingError
  {
    get => GetProperty(ref _SpellingError, GetBackstageObject()?.SpellingError);
    set => SetProperty(ref _SpellingError, value);
  }
  private bool? _SpellingError;

  /// <summary>
  /// Indicates if the smart tag is clean (alternative property).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextCharacterPropertiesType.SmartTagClean))]
  public bool? SmartTagClean
  {
    get => GetProperty(ref _SmartTagClean, GetBackstageObject()?.SmartTagClean);
    set => SetProperty(ref _SmartTagClean, value);
  }
  private bool? _SmartTagClean;

  /// <summary>
  /// Identifier for the smart tag (alternative property).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextCharacterPropertiesType.SmartTagId))]
  public UInt32? SmartTagId
  {
    get => GetProperty(ref _SmartTagId, GetBackstageObject()?.SmartTagId);
    set => SetProperty(ref _SmartTagId, value);
  }
  private UInt32? _SmartTagId;

  /// <summary>
  /// Bookmark name associated with the text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextCharacterPropertiesType.Bookmark))]
  public string? Bookmark
  {
    get => GetProperty(ref _Bookmark, GetBackstageObject()?.Bookmark);
    set => SetProperty(ref _Bookmark, value);
  }
  private string? _Bookmark;

  /// <summary>
  /// Outline properties for the text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextCharacterPropertiesType.Outline))]
  public Outline? Outline
  {
    get => GetProperty(ref _Outline, GetBackstageObject()?.Outline);
    set => SetProperty(ref _Outline, value);
  }
  private Outline? _Outline;

  /// <summary>
  /// Fill properties for the text.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.BlipFill))]
  [OpenXmlElement(typeof(DXD.GradientFill))]
  [OpenXmlElement(typeof(DXD.GroupFill))]
  [OpenXmlElement(typeof(DXD.NoFill))]
  [OpenXmlElement(typeof(DXD.PatternFill))]
  [OpenXmlElement(typeof(DXD.SolidFill))]
  public Fill? Fill
  {
    get => GetElement(ref _Fill, GetBackstageObject(), typeof(DXD.NoFill));
    set => SetProperty(ref _Fill, value);
  }
  private Fill? _Fill;

  /// <summary>
  /// List of effects applied to the text.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.EffectList))]
  public EffectList? EffectList
  {
    get => GetElement(ref _EffectList, GetBackstageObject(), typeof(DXD.EffectList));
    set => SetProperty(ref _EffectList, value);
  }
  private EffectList? _EffectList;

  /// <summary>
  /// Effect DAG (Directed Acyclic Graph) for advanced text effects.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.EffectDag))]
  public EffectDag? EffectDag
  {
    get => GetElement(ref _EffectDag, GetBackstageObject(), typeof(DXD.EffectDag));
    set => SetProperty(ref _EffectDag, value);
  }
  private EffectDag? _EffectDag;

  /// <summary>
  /// Highlight formatting for the text.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Highlight))]
  public Highlight? Highlight
  {
    get => GetElement(ref _Highlight, GetBackstageObject(), typeof(DXD.Highlight));
    set => SetProperty(ref _Highlight, value);
  }
  private Highlight? _Highlight;

  /// <summary>
  /// Indicates if underline follows the text formatting.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.UnderlineFollowsText))]
  public bool? UnderlineFollowsText
  {
    get => GetElement(ref _UnderlineFollowsText, GetBackstageObject(), typeof(DXD.UnderlineFollowsText));
    set => SetProperty(ref _UnderlineFollowsText, value);
  }
  private bool? _UnderlineFollowsText;

  /// <summary>
  /// Indicates if underline uses the text fill.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.UnderlineFillText))]
  public bool? UnderlineFillText
  {
    get => GetElement(ref _UnderlineFillText, GetBackstageObject(), typeof(DXD.UnderlineFillText));
    set => SetProperty(ref _UnderlineFillText, value);
  }
  private bool? _UnderlineFillText;

  /// <summary>
  /// Fill properties for the underline.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.UnderlineFill))]
  public Fill? UnderlineFill
  {
    get => GetElement(ref _UnderlineFill, GetBackstageObject(), typeof(DXD.UnderlineFill));
    set => SetProperty(ref _UnderlineFill, value);
  }
  private Fill? _UnderlineFill;

  /// <summary>
  /// Latin font settings for the text.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.LatinFont))]
  public TextFontType? LatinFont
  {
    get => GetElement(ref _LatinFont, GetBackstageObject(), typeof(DXD.LatinFont));
    set => SetProperty(ref _LatinFont, value);
  }
  private TextFontType? _LatinFont;

  /// <summary>
  /// East Asian font settings for the text.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.EastAsianFont))]
  public TextFontType? EastAsianFont
  {
    get => GetElement(ref _EastAsianFont, GetBackstageObject(), typeof(DXD.EastAsianFont));
    set => SetProperty(ref _EastAsianFont, value);
  }
  private TextFontType? _EastAsianFont;

  /// <summary>
  /// Complex script font settings for the text.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ComplexScriptFont))]
  public TextFontType? ComplexScriptFont
  {
    get => GetElement(ref _ComplexScriptFont, GetBackstageObject(), typeof(DXD.ComplexScriptFont));
    set => SetProperty(ref _ComplexScriptFont, value);
  }
  private TextFontType? _ComplexScriptFont;

  /// <summary>
  /// Symbol font settings for the text.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.SymbolFont))]
  public TextFontType? SymbolFont
  {
    get => GetElement(ref _SymbolFont, GetBackstageObject(), typeof(DXD.SymbolFont));
    set => SetProperty(ref _SymbolFont, value);
  }
  private TextFontType? _SymbolFont;

  /// <summary>
  /// Hyperlink settings for click events.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.HyperlinkOnClick))]
  public HyperlinkOnClick? HyperlinkOnClick
  {
    get => GetElement(ref _HyperlinkOnClick, GetBackstageObject(), typeof(DXD.HyperlinkOnClick));
    set => SetProperty(ref _HyperlinkOnClick, value);
  }
  private HyperlinkOnClick? _HyperlinkOnClick;

  /// <summary>
  /// Hyperlink settings for mouse-over events.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.HyperlinkOnMouseOver))]
  public HyperlinkOnMouseOver? HyperlinkOnMouseOver
  {
    get => GetElement(ref _HyperlinkOnMouseOver, GetBackstageObject(), typeof(DXD.HyperlinkOnMouseOver));
    set => SetProperty(ref _HyperlinkOnMouseOver, value);
  }
  private HyperlinkOnMouseOver? _HyperlinkOnMouseOver;

  /// <summary>
  /// Indicates if the text is rendered right-to-left.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.RightToLeft))]
  public bool? RightToLeft
  {
    get => GetElement(ref _RightToLeft, GetBackstageObject(), typeof(DXD.RightToLeft));
    set => SetProperty(ref _RightToLeft, value);
  }
  private bool? _RightToLeft;

  /// <summary>
  /// Extension list for additional character properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetElement(ref _ExtensionList, GetBackstageObject(), typeof(DXD.ExtensionList));
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}

