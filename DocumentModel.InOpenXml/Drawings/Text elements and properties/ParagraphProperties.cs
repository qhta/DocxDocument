namespace DocumentModel.Drawings;

/// <summary>
///   Represents properties for a text paragraph, including margins, indentation, alignment, tab size, line breaks, font alignment, spacing, and other formatting options.
/// </summary>
[OpenXmlType(typeof(DXD.ParagraphProperties))]
[DataContract]
[XmlRoot("ParagraphProperties", Namespace = "DocumentModel.Drawings")]
public partial class ParagraphProperties: ModelElement<DXD.ParagraphProperties>
{
  /// <summary>
  ///   Left margin of the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ParagraphProperties.LeftMargin))]
  public Int32? LeftMargin
  {
    get => _LeftMargin ??= GetValueProperty<int>(GetBackstageElement()?.LeftMargin);
    set => UpdateField(ref _LeftMargin, value, nameof(LeftMargin));
  }

  private Int32? _LeftMargin;

  /// <summary>
  ///   Right margin of the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ParagraphProperties.RightMargin))]
  public Int32? RightMargin
  {
    get => _RightMargin ??= GetValueProperty<int>(GetBackstageElement()?.RightMargin);
    set => UpdateField(ref _RightMargin, value, nameof(RightMargin));
  }

  private Int32? _RightMargin;

  /// <summary>
  ///   Outline level of the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ParagraphProperties.Level))]
  public Int32? Level
  {
    get => _Level ??= GetValueProperty<int>(GetBackstageElement()?.Level);
    set => UpdateField(ref _Level, value, nameof(Level));
  }

  private Int32? _Level;

  /// <summary>
  ///   Indentation value for the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ParagraphProperties.Indent))]
  public Int32? Indent
  {
    get => _Indent ??= GetValueProperty<int>(GetBackstageElement()?.Indent);
    set => UpdateField(ref _Indent, value, nameof(Indent));
  }

  private Int32? _Indent;

  /// <summary>
  ///   Alignment of the paragraph text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ParagraphProperties.Alignment))]
  public TextAlignment? Alignment
  {
    get => _Alignment ??= GetValueProperty<TextAlignment>(GetBackstageElement()?.Alignment);
    set => UpdateField(ref _Alignment, value, nameof(Alignment));
  }

  private TextAlignment? _Alignment;

  /// <summary>
  ///   Default tab size for the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ParagraphProperties.DefaultTabSize))]
  public Int32? DefaultTabSize
  {
    get => _DefaultTabSize ??= GetValueProperty<int>(GetBackstageElement()?.DefaultTabSize);
    set => UpdateField(ref _DefaultTabSize, value, nameof(DefaultTabSize));
  }

  private Int32? _DefaultTabSize;

  /// <summary>
  ///   Indicates right-to-left text direction.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ParagraphProperties.RightToLeft))]
  public bool? RightToLeft
  {
    get => _RightToLeft ??= GetValueProperty<bool>(GetBackstageElement()?.RightToLeft);
    set => UpdateField(ref _RightToLeft, value, nameof(RightToLeft));
  }

  private bool? _RightToLeft;

  /// <summary>
  ///   Enables East Asian line break rules.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ParagraphProperties.EastAsianLineBreak))]
  public bool? EastAsianLineBreak
  {
    get => _EastAsianLineBreak ??= GetValueProperty<bool>(GetBackstageElement()?.EastAsianLineBreak);
    set => UpdateField(ref _EastAsianLineBreak, value, nameof(EastAsianLineBreak));
  }

  private bool? _EastAsianLineBreak;

  /// <summary>
  ///   TextFormat alignment within the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ParagraphProperties.FontAlignment))]
  public TextFontAlignment? FontAlignment
  {
    get => _FontAlignment ??= GetValueProperty<TextFontAlignment>(GetBackstageElement()?.FontAlignment);
    set => UpdateField(ref _FontAlignment, value, nameof(FontAlignment));
  }

  private TextFontAlignment? _FontAlignment;

  /// <summary>
  ///   Enables Latin line break rules.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ParagraphProperties.LatinLineBreak))]
  public bool? LatinLineBreak
  {
    get => _LatinLineBreak ??= GetValueProperty<bool>(GetBackstageElement()?.LatinLineBreak);
    set => UpdateField(ref _LatinLineBreak, value, nameof(LatinLineBreak));
  }

  private bool? _LatinLineBreak;

  /// <summary>
  ///   Enables hanging punctuation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ParagraphProperties.Height))]
  public bool? Height
  {
    get => _Height ??= GetValueProperty<bool>(GetBackstageElement()?.Height);
    set => UpdateField(ref _Height, value, nameof(Height));
  }

  private bool? _Height;

  /// <summary>
  ///   Distance spacing for the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ParagraphProperties.LineSpacing))]
  public LineSpacing? LineSpacing
  {
    get => GetProperty<LineSpacing>(ref _LineSpacing, GetBackstageElement()?.LineSpacing);
    set => UpdateField(ref _LineSpacing, value, nameof(LineSpacing));
  }

  private LineSpacing? _LineSpacing;

  /// <summary>
  ///   Space before the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ParagraphProperties.SpaceBefore))]
  public SpaceBefore? SpaceBefore
  {
    get => GetProperty<SpaceBefore>(ref _SpaceBefore, GetBackstageElement()?.SpaceBefore);
    set => UpdateField(ref _SpaceBefore, value, nameof(SpaceBefore));
  }

  private SpaceBefore? _SpaceBefore;

  /// <summary>
  ///   Space after the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ParagraphProperties.SpaceAfter))]
  public SpaceAfter? SpaceAfter
  {
    get => GetProperty<SpaceAfter>(ref _SpaceAfter, GetBackstageElement()?.SpaceAfter);
    set => UpdateField(ref _SpaceAfter, value, nameof(SpaceAfter));
  }

  private SpaceAfter? _SpaceAfter;

  /// <summary>
  ///  Specifies the paragraph has an auto-numbered bullet applied to it.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.AutoNumberedBullet))]
  public Boolean? AutoNumberedBullet
  {
    get => GetElement<Boolean?, DXD.AutoNumberedBullet>(ref _AutoNumberedBullet, GetBackstageElement());
    set => UpdateField(ref _AutoNumberedBullet, value, nameof(AutoNumberedBullet));
  }

  private Boolean? _AutoNumberedBullet;

  /// <summary>
  ///  Specifies the color to be used on bullet characters.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.BulletColor))]
  public ColorType? BulletColor
  {
    get => GetElement<ColorType, DXD.BulletColor>(ref _BulletColor, GetBackstageElement());
    set => UpdateField(ref _BulletColor, value, nameof(BulletColor));
  }

  private ColorType? _BulletColor;

  /// <summary>
  ///  Specifies the color of the bullets should be the same as of the text run.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.BulletColorText))]
  public Boolean? BulletColorText
  {
    get => GetElement<Boolean?, DXD.BulletColorText>(ref _BulletColorText, GetBackstageElement());
    set => UpdateField(ref _BulletColorText, value, nameof(BulletColorText));
  }

  private Boolean? _BulletColorText;

  /// <summary>
  ///  Specifies the typeface name of the font of bullet characters.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.BulletFont))]
  public string? BulletFont
  {
    get => GetElement<string, DXD.BulletFont>(ref _BulletFont, GetBackstageElement());
    set => UpdateStringField(ref _BulletFont, value, nameof(BulletFont));
  }

  private string? _BulletFont;

  /// <summary>
  ///  Specifies the font of the bullets should be the same as of the text run.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.BulletFontText))]
  public Boolean? BulletFontText
  {
    get => GetElement<Boolean?, DXD.BulletFontText>(ref _BulletFontText, GetBackstageElement());
    set => UpdateField(ref _BulletFontText, value, nameof(BulletFontText));
  }

  private Boolean? _BulletFontText;

  /// <summary>
  ///  Specifies the percentage of the text size of the bullets. This attribute should not be lower than 25% and not be higher than 400%..
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.BulletSizePercentage))]
  public Percentage? BulletSizePercentage
  {
    get => GetElement<Percentage?, DXD.BulletSizePercentage>(ref _BulletSizePercentage, GetBackstageElement());
    set => UpdateField(ref _BulletSizePercentage, value, nameof(BulletSizePercentage));
  }

  private Percentage? _BulletSizePercentage;

  /// <summary>
  ///  Specifies text size of the bullets in hundredths of a point. 
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.BulletSizePoints))]
  public CPS? BulletSizePoints
  {
    get => GetElement<CPS, DXD.BulletSizePoints>(ref _BulletSizePoints, GetBackstageElement());
    set => UpdateField(ref _BulletSizePoints, value, nameof(BulletSizePoints));
  }

  private CPS? _BulletSizePoints;
}