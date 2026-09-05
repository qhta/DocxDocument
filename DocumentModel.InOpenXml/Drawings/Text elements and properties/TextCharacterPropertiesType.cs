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
  ///   Indicates kumimoji (grouped characters) usage.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.Kumimoji))]
  public bool? Kumimoji
  {
    get => GetValueProperty<bool>(ref _Kumimoji, GetBackstageElement()?.Kumimoji);
    set => UpdateField(ref _Kumimoji, value);
  }
  private bool? _Kumimoji;

  /// <summary>
  ///   Languages identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.Language))]
  public string? Language
  {
    get => GetStringProperty(ref _Language, GetBackstageElement()?.Language);
    set => UpdateStringField(ref _Language, value);
  }
  private string? _Language;

  /// <summary>
  ///   Alternative language identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.AlternativeLanguage))]
  public string? AlternativeLanguage
  {
    get => GetStringProperty(ref _AlternativeLanguage, GetBackstageElement()?.AlternativeLanguage);
    set => UpdateStringField(ref _AlternativeLanguage, value);
  }
  private string? _AlternativeLanguage;

  /// <summary>
  ///   TextFormat size.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.FontSize))]
  public Int32? FontSize
  {
    get => GetValueProperty<int>(ref _FontSize, GetBackstageElement()?.FontSize);
    set => UpdateField(ref _FontSize, value);
  }
  private Int32? _FontSize;

  /// <summary>
  ///   Bold style.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.Bold))]
  public bool? Bold
  {
    get => GetValueProperty<bool>(ref _Bold, GetBackstageElement()?.Bold);
    set => UpdateField(ref _Bold, value);
  }
  private bool? _Bold;

  /// <summary>
  ///   Italic style.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.Italic))]
  public bool? Italic
  {
    get => GetValueProperty<bool>(ref _Italic, GetBackstageElement()?.Italic);
    set => UpdateField(ref _Italic, value);
  }
  private bool? _Italic;

  /// <summary>
  ///   Underline style.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.Underline))]
  public TextUnderline? Underline
  {
    get => GetValueProperty<TextUnderline>(ref _Underline, GetBackstageElement()?.Underline);
    set => UpdateField(ref _Underline, value);
  }
  private TextUnderline? _Underline;

  /// <summary>
  ///   Strike-through style.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.Strike))]
  public TextStrike? Strike
  {
    get => GetValueProperty<TextStrike>(ref _Strike, GetBackstageElement()?.Strike);
    set => UpdateField(ref _Strike, value);
  }
  private TextStrike? _Strike;

  /// <summary>
  ///   Kerning value.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.Kerning))]
  public Int32? Kerning
  {
    get => GetValueProperty<int>(ref _Kerning, GetBackstageElement()?.Kerning);
    set => UpdateField(ref _Kerning, value);
  }
  private Int32? _Kerning;

  /// <summary>
  ///   Capitalization style.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.Capital))]
  public TextCaps? Capital
  {
    get => GetValueProperty<TextCaps>(ref _Capital, GetBackstageElement()?.Capital);
    set => UpdateField(ref _Capital, value);
  }
  private TextCaps? _Capital;

  /// <summary>
  ///   Spacing value.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.Spacing))]
  public Int32? Spacing
  {
    get => GetValueProperty<int>(ref _Spacing, GetBackstageElement()?.Spacing);
    set => UpdateField(ref _Spacing, value);
  }
  private Int32? _Spacing;

  /// <summary>
  ///   Indicates normalization of height.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.NormalizeHeight))]
  public bool? NormalizeHeight
  {
    get => GetValueProperty<bool>(ref _NormalizeHeight, GetBackstageElement()?.NormalizeHeight);
    set => UpdateField(ref _NormalizeHeight, value);
  }
  private bool? _NormalizeHeight;

  /// <summary>
  ///   Baseline offset.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.Baseline))]
  public Int32? Baseline
  {
    get => GetValueProperty<int>(ref _Baseline, GetBackstageElement()?.Baseline);
    set => UpdateField(ref _Baseline, value);
  }
  private Int32? _Baseline;

  /// <summary>
  ///   Indicates proofing exclusion.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.NoProof))]
  public bool? NoProof
  {
    get => GetValueProperty<bool>(ref _NoProof, GetBackstageElement()?.NoProof);
    set => UpdateField(ref _NoProof, value);
  }
  private bool? _NoProof;

  /// <summary>
  ///   Indicates dirty state.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.Dirty))]
  public bool? Dirty
  {
    get => GetValueProperty<bool>(ref _Dirty, GetBackstageElement()?.Dirty);
    set => UpdateField(ref _Dirty, value);
  }
  private bool? _Dirty;

  /// <summary>
  ///   Indicates spelling error.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.SpellingError))]
  public bool? SpellingError
  {
    get => GetValueProperty<bool>(ref _SpellingError, GetBackstageElement()?.SpellingError);
    set => UpdateField(ref _SpellingError, value);
  }
  private bool? _SpellingError;

  /// <summary>
  ///   Indicates smart tag clean state.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.SmartTagClean))]
  public bool? SmartTagClean
  {
    get => GetValueProperty<bool>(ref _SmartTagClean, GetBackstageElement()?.SmartTagClean);
    set => UpdateField(ref _SmartTagClean, value);
  }
  private bool? _SmartTagClean;

  /// <summary>
  ///   Smart tag identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.SmartTagId))]
  public UInt32? SmartTagId
  {
    get => GetValueProperty<uint>(ref _SmartTagId, GetBackstageElement()?.SmartTagId);
    set => UpdateField(ref _SmartTagId, value);
  }
  private UInt32? _SmartTagId;

  /// <summary>
  ///   Bookmark name.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.Bookmark))]
  public string? Bookmark
  {
    get => GetStringProperty(ref _Bookmark, GetBackstageElement()?.Bookmark);
    set => UpdateStringField(ref _Bookmark, value);
  }
  private string? _Bookmark;

  /// <summary>
  ///   Outline properties for the text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextCharacterPropertiesType.Outline))]
  public LineProperties? Outline
  {
    get => GetProperty<LineProperties>(ref _Outline, GetBackstageElement()?.Outline);
    set => UpdateField(ref _Outline, value);
  }
  private LineProperties? _Outline;
}