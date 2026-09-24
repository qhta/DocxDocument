namespace DocumentModel.Drawings.ChartsStyle;
/// <summary>
/// Represents a style entry containing references to line, fill, effect, font, shape, and text formatting properties for chart elements.
/// </summary>
[DataContract]
[XmlRoot("StyleEntry", Namespace = "DocumentModel.Drawings.ChartsStyle")]
public partial class StyleEntry: ModelElement<DXO13DCS.StyleEntry>
{
  ///// <summary>
  ///// List of string modifiers that customize the style entry.
  ///// </summary>
  //public List<String>? Modifiers { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
  /// <summary>
  /// Reference to the line style for borders or outlines.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.StyleEntry.LineReference))]
  public LineReference? LineReference
  {
    get => GetProperty(ref _LineReference);
    set => SetProperty(ref _LineReference, value);
  }
  private LineReference? _LineReference;
  /// <summary>
  /// Scale factor for the line width.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.StyleEntry.LineWidthScale))]
  public string? LineWidthScale
  {
    get => GetProperty(ref _LineWidthScale);
    set => SetProperty(ref _LineWidthScale, value);
  }
  private string? _LineWidthScale;
  /// <summary>
  /// Reference to the fill style for backgrounds.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.StyleEntry.FillReference))]
  public FillReference? FillReference
  {
    get => GetProperty(ref _FillReference);
    set => SetProperty(ref _FillReference, value);
  }
  private FillReference? _FillReference;
  /// <summary>
  /// Reference to the effect style for visual enhancements.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.StyleEntry.EffectReference))]
  public EffectReference? EffectReference
  {
    get => GetProperty(ref _EffectReference);
    set => SetProperty(ref _EffectReference, value);
  }
  private EffectReference? _EffectReference;
  /// <summary>
  /// Reference to the font style for text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.StyleEntry.FontReference))]
  public FontReference? FontReference
  {
    get => GetProperty(ref _FontReference);
    set => SetProperty(ref _FontReference, value);
  }
  private FontReference? _FontReference;
  /// <summary>
  /// Shape properties for customizing the appearance of chart elements.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.StyleEntry.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => GetProperty(ref _ShapeProperties);
    set => SetProperty(ref _ShapeProperties, value);
  }
  private ShapeProperties? _ShapeProperties;
  /// <summary>
  /// Character-level text formatting for labels and titles.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.StyleEntry.TextCharacterPropertiesType))]
  public TextCharacterPropertiesType? TextCharacterPropertiesType
  {
    get => GetProperty(ref _TextCharacterPropertiesType);
    set => SetProperty(ref _TextCharacterPropertiesType, value);
  }
  private TextCharacterPropertiesType? _TextCharacterPropertiesType;
  /// <summary>
  /// Body-level text formatting and layout for chart elements.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.StyleEntry.TextBodyProperties))]
  public TextBodyProperties? TextBodyProperties
  {
    get => GetProperty(ref _TextBodyProperties);
    set => SetProperty(ref _TextBodyProperties, value);
  }
  private TextBodyProperties? _TextBodyProperties;
  /// <summary>
  /// Extension list for additional OfficeArt features.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.StyleEntry.OfficeArtExtensionList))]
  public OfficeArtExtensionList? OfficeArtExtensionList
  {
    get => GetProperty(ref _OfficeArtExtensionList);
    set => SetProperty(ref _OfficeArtExtensionList, value);
  }
  private OfficeArtExtensionList? _OfficeArtExtensionList;
}