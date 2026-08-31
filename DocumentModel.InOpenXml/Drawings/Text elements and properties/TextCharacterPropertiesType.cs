namespace DocumentModel.Drawings;

/// <summary>
///   Represents character-level formatting properties for text, including font, style, language, spacing, underline, strike, and outline settings.
/// </summary>
[OpenXmlType(typeof(DXD.TextCharacterPropertiesType))]
[DataContract]
[XmlRoot("TextCharacterPropertiesType", Namespace = "DocumentModel.Drawings")]
public partial class TextCharacterPropertiesType: ModelElement<DXD.TextCharacterPropertiesType>
{
  /// <summary>
  ///   Value available for backwards compatibility.
  /// </summary>
  public bool? SmtClean { get => _SmtClean; set => UpdateField(ref _SmtClean, value, nameof(SmtClean)); }

  private bool? _SmtClean;

  /// <summary>
  ///   Value available for backwards compatibility.
  /// </summary>
  public UInt32? SmtId { get => _SmtId; set => UpdateField(ref _SmtId, value, nameof(SmtId)); }

  private UInt32? _SmtId;

  /// <summary>
  ///   Indicates kumimoji (grouped characters) usage.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.Kumimoji))]
  public bool? Kumimoji
  {
    get => _Kumimoji ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.Kumimoji);
    set => UpdateField(ref _Kumimoji, value, nameof(Kumimoji));
  }

  private bool? _Kumimoji;

  /// <summary>
  ///   Languages identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.Language))]
  public string? Language
  {
    get => _Language ??= (string?)GetProperty<string?>(GetBackstageElement()?.Language);
    set => UpdateField(ref _Language, value, nameof(Language));
  }

  private string? _Language;

  /// <summary>
  ///   Alternative language identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.AlternativeLanguage))]
  public string? AlternativeLanguage
  {
    get => _AlternativeLanguage ??= (string?)GetProperty<string?>(GetBackstageElement()?.AlternativeLanguage);
    set => UpdateField(ref _AlternativeLanguage, value, nameof(AlternativeLanguage));
  }

  private string? _AlternativeLanguage;

  /// <summary>
  ///   TextFormat size.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.FontSize))]
  public Int32? FontSize
  {
    get => _FontSize ??= (Int32?)GetProperty<Int32?>(GetBackstageElement()?.FontSize);
    set => UpdateField(ref _FontSize, value, nameof(FontSize));
  }

  private Int32? _FontSize;

  /// <summary>
  ///   Bold style.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.Bold))]
  public bool? Bold
  {
    get => _Bold ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.Bold);
    set => UpdateField(ref _Bold, value, nameof(Bold));
  }

  private bool? _Bold;

  /// <summary>
  ///   Italic style.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.Italic))]
  public bool? Italic
  {
    get => _Italic ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.Italic);
    set => UpdateField(ref _Italic, value, nameof(Italic));
  }

  private bool? _Italic;

  /// <summary>
  ///   Underline style.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.Underline))]
  public TextUnderline? Underline
  {
    get => _Underline ??= (TextUnderline?)GetProperty<TextUnderline?>(GetBackstageElement()?.Underline);
    set => UpdateField(ref _Underline, value, nameof(Underline));
  }

  private TextUnderline? _Underline;

  /// <summary>
  ///   Strike-through style.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.Strike))]
  public TextStrike? Strike
  {
    get => _Strike ??= (TextStrike?)GetProperty<TextStrike?>(GetBackstageElement()?.Strike);
    set => UpdateField(ref _Strike, value, nameof(Strike));
  }

  private TextStrike? _Strike;

  /// <summary>
  ///   Kerning value.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.Kerning))]
  public Int32? Kerning
  {
    get => _Kerning ??= (Int32?)GetProperty<Int32?>(GetBackstageElement()?.Kerning);
    set => UpdateField(ref _Kerning, value, nameof(Kerning));
  }

  private Int32? _Kerning;

  /// <summary>
  ///   Capitalization style.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.Capital))]
  public TextCaps? Capital
  {
    get => _Capital ??= (TextCaps?)GetProperty<TextCaps?>(GetBackstageElement()?.Capital);
    set => UpdateField(ref _Capital, value, nameof(Capital));
  }

  private TextCaps? _Capital;

  /// <summary>
  ///   Spacing value.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.Spacing))]
  public Int32? Spacing
  {
    get => _Spacing ??= (Int32?)GetProperty<Int32?>(GetBackstageElement()?.Spacing);
    set => UpdateField(ref _Spacing, value, nameof(Spacing));
  }

  private Int32? _Spacing;

  /// <summary>
  ///   Indicates normalization of height.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.NormalizeHeight))]
  public bool? NormalizeHeight
  {
    get => _NormalizeHeight ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.NormalizeHeight);
    set => UpdateField(ref _NormalizeHeight, value, nameof(NormalizeHeight));
  }

  private bool? _NormalizeHeight;

  /// <summary>
  ///   Baseline offset.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.Baseline))]
  public Int32? Baseline
  {
    get => _Baseline ??= (Int32?)GetProperty<Int32?>(GetBackstageElement()?.Baseline);
    set => UpdateField(ref _Baseline, value, nameof(Baseline));
  }

  private Int32? _Baseline;

  /// <summary>
  ///   Indicates proofing exclusion.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.NoProof))]
  public bool? NoProof
  {
    get => _NoProof ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.NoProof);
    set => UpdateField(ref _NoProof, value, nameof(NoProof));
  }

  private bool? _NoProof;

  /// <summary>
  ///   Indicates dirty state.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.Dirty))]
  public bool? Dirty
  {
    get => _Dirty ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.Dirty);
    set => UpdateField(ref _Dirty, value, nameof(Dirty));
  }

  private bool? _Dirty;

  /// <summary>
  ///   Indicates spelling error.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.SpellingError))]
  public bool? SpellingError
  {
    get => _SpellingError ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.SpellingError);
    set => UpdateField(ref _SpellingError, value, nameof(SpellingError));
  }

  private bool? _SpellingError;

  /// <summary>
  ///   Indicates smart tag clean state.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.SmartTagClean))]
  public bool? SmartTagClean
  {
    get => _SmartTagClean ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.SmartTagClean);
    set => UpdateField(ref _SmartTagClean, value, nameof(SmartTagClean));
  }

  private bool? _SmartTagClean;

  /// <summary>
  ///   Smart tag identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.SmartTagId))]
  public UInt32? SmartTagId
  {
    get => _SmartTagId ??= (UInt32?)GetProperty<UInt32?>(GetBackstageElement()?.SmartTagId);
    set => UpdateField(ref _SmartTagId, value, nameof(SmartTagId));
  }

  private UInt32? _SmartTagId;

  /// <summary>
  ///   Bookmark name.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.Bookmark))]
  public string? Bookmark
  {
    get => _Bookmark ??= (string?)GetProperty<string?>(GetBackstageElement()?.Bookmark);
    set => UpdateField(ref _Bookmark, value, nameof(Bookmark));
  }

  private string? _Bookmark;

  /// <summary>
  ///   Outline properties for the text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.Outline))]
  public LineProperties? Outline
  {
    get => _Outline ??= (LineProperties?)GetProperty<LineProperties?>(GetBackstageElement()?.Outline);
    set => UpdateField(ref _Outline, value, nameof(Outline));
  }

  private LineProperties? _Outline;
}