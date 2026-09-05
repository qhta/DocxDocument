namespace DocumentModel.Wordprocessing;

/// <summary>
/// Specifies the appearance and behavior of a numbering level within a given abstract numbering definition in a WordprocessingML document.
/// A numbering level contains a set of properties for the display of numbering for a given level, including formatting, starting value, restart behavior, text, picture bullets, and associated paragraph/run properties.
/// </summary>
/// <remarks>
/// A numbering level definition is identical to a numbering level override definition, except it is defined as part of a numbering definition instance using the abstractNum element rather than as part of an abstract numbering definition using the num element.
/// </remarks>
[OpenXmlType(typeof(DXW.Level))]
[DataContract]
[XmlRoot("NumberingLevel", Namespace = "DocumentModel.Wordprocessing")]
public partial class NumberingLevel: ModelElement<DXW.Level>
{
  /// <summary>
  /// Zero-based index of the numbering level defined by this set of properties (e.g., 2 is the 3rd list level).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Level.LevelIndex))]
  [Required]
  public NumLevel? LevelIndex
  {
    get => GetValueProperty<NumLevel>(ref _LevelIndex, GetBackstageElement()?.LevelIndex);
    set => UpdateField(ref _LevelIndex, value);
  }

  private NumLevel? _LevelIndex;

  /// <summary>
  /// Indicates that this numbering level was saved by a producer but not used in the parent document, allowing redefinition by future consumers.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Level.Tentative))]
  public bool? Tentative
  {
    get => GetValueProperty<bool>(ref _Tentative, GetBackstageElement()?.Tentative);
    set => UpdateField(ref _Tentative, value);
  }

  private bool? _Tentative;

  /// <summary>
  /// Starting value for numbering at this level, used when the level starts or is restarted. Defaults to zero if omitted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Level.StartNumberingValue))]
  public Int32? StartNumberingValue
  {
    get => GetValueProperty<int>(ref _StartNumberingValue, GetBackstageElement()?.StartNumberingValue);
    set => UpdateField(ref _StartNumberingValue, value);
  }

  private Int32? _StartNumberingValue;

  /// <summary>
  /// One-based index determining when this numbering level should restart to its start value, based on higher or earlier levels.
  /// A numbering level restarts when an instance of the specified numbering level, which shall be higher (earlier than this level)
  /// or any earlier level is used in the given document's contents.
  /// (e.g., If this value is 2, then both level two and level one reset this value.)
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Level.LevelRestart))]
  public NumLevel? LevelRestart
  {
    get => GetValueProperty<NumLevel>(ref _LevelRestart, GetBackstageElement()?.LevelRestart);
    set => UpdateField(ref _LevelRestart, value);
  }

  private NumLevel? _LevelRestart;

  /// <summary>
  /// Number format used to display numbering at this level, replacing %x in the level text string with the appropriate value.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Level.NumberingFormat))]
  public NumberingFormat? NumberingFormat
  {
    get => GetProperty<NumberingFormat>(ref _NumberingFormat, GetBackstageElement()?.NumberingFormat);
    set => UpdateField(ref _NumberingFormat, value);
  }

  private NumberingFormat? _NumberingFormat;

  /// <summary>
  /// Paragraph style ID associated with this numbering level.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Level.ParagraphStyleIdInLevel))]
  public string? ParagraphStyleIdInLevel
  {
    get => GetStringProperty(ref _ParagraphStyleIdInLevel, GetBackstageElement()?.ParagraphStyleIdInLevel);
    set => UpdateStringField(ref _ParagraphStyleIdInLevel, value);
  }

  private string? _ParagraphStyleIdInLevel;

  /// <summary>
  /// Indicates that all levels are displayed using Arabic numerals.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Level.IsLegalNumberingStyle))]
  public bool? IsLegalNumberingStyle
  {
    get => GetValueProperty<bool>(ref _IsLegalNumberingStyle, GetBackstageElement()?.IsLegalNumberingStyle);
    set => UpdateField(ref _IsLegalNumberingStyle, value);
  }

  private bool? _IsLegalNumberingStyle;

  /// <summary>
  /// Content added between the numbering level's text and the text of every numbered paragraph referencing this level. Defaults to tab if omitted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Level.LevelSuffix))]
  public LevelSuffix? LevelSuffix
  {
    get => GetValueProperty<LevelSuffix>(ref _LevelSuffix, GetBackstageElement()?.LevelSuffix);
    set => UpdateField(ref _LevelSuffix, value);
  }

  private LevelSuffix? _LevelSuffix;

  /// <summary>
  /// Textual content displayed for paragraphs at this numbering level, with %x replaced by the appropriate number.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Level.LevelText))]
  public NumberingLevelText? LevelText
  {
    get => GetProperty<NumberingLevelText>(ref _LevelText, GetBackstageElement()?.LevelText);
    set => UpdateField(ref _LevelText, value);
  }

  private NumberingLevelText? _LevelText;

  /// <summary>
  /// Identifier for the picture bullet to use as the numbering symbol at this level.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Level.LevelPictureBulletId))]
  public Int32? LevelPictureBulletId
  {
    get => GetValueProperty<int>(ref _LevelPictureBulletId, GetBackstageElement()?.LevelPictureBulletId);
    set => UpdateField(ref _LevelPictureBulletId, value);
  }

  private Int32? _LevelPictureBulletId;

  /// <summary>
  /// Unique hexadecimal value for UI location of this numbering level, interpretation is application-defined.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Level.TemplateCode))]
  public HexInt? TemplateCode
  {
    get => GetValueProperty<HexInt>(ref _TemplateCode, GetBackstageElement()?.TemplateCode);
    set => UpdateField(ref _TemplateCode, value);
  }

  private HexInt? _TemplateCode;

  /// <summary>
  /// Indicates that this numbering level is from an earlier word processor that did not support full WordprocessingML numbering properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Level.LegacyNumbering))]
  public LegacyNumbering? LegacyNumbering
  {
    get => GetProperty<LegacyNumbering>(ref _LegacyNumbering, GetBackstageElement()?.LegacyNumbering);
    set => UpdateField(ref _LegacyNumbering, value);
  }

  private LegacyNumbering? _LegacyNumbering;

  /// <summary>
  /// Justification for the numbering level (e.g., left, center, right).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Level.LevelJustification))]
  public LevelJustification? Justification
  {
    get => GetValueProperty<LevelJustification>(ref _justification, GetBackstageElement()?.LevelJustification);
    set => UpdateField(ref _justification, value);
  }

  private LevelJustification? _justification;

  /// <summary>
  /// Run properties for the numbering symbol at this level, specifying formatting for the symbol.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Level.NumberingSymbolRunProperties))]
  public NumberingSymbolRunProperties? NumberingSymbolRunProperties
  {
    get => GetProperty<NumberingSymbolRunProperties>(ref _NumberingSymbolRunProperties, GetBackstageElement()?.NumberingSymbolRunProperties);
    set => UpdateField(ref _NumberingSymbolRunProperties, value);
  }

  private NumberingSymbolRunProperties? _NumberingSymbolRunProperties;

  /// <summary>
  /// Paragraph properties for paragraphs at this numbering level, specifying formatting and layout for the paragraphs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Level.PreviousParagraphProperties))]
  public NumberingLevelParagraphProperties? ParagraphProperties
  {
    get => GetProperty<NumberingLevelParagraphProperties>(ref _ParagraphProperties, GetBackstageElement()?.PreviousParagraphProperties);
    set => UpdateField(ref _ParagraphProperties, value);
  }

  private NumberingLevelParagraphProperties? _ParagraphProperties;
}