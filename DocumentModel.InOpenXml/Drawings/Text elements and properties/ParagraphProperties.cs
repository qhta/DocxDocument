namespace DocumentModel.Drawings;

/// <summary>
///   Represents properties for a text paragraph, including margins, indentation, alignment, tab size, line breaks, font alignment, spacing, and other formatting options.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.AutoNumberedBullet</description></item>
/// <item><description>DocumentModel.Drawings.BulletColor</description></item>
/// <item><description>DocumentModel.Drawings.CharacterBullet</description></item>
/// <item><description>DocumentModel.Drawings.DefaultRunProperties</description></item>
/// <item><description>DocumentModel.Drawings.ExtensionList</description></item>
/// <item><description>DocumentModel.Drawings.LineSpacing</description></item>
/// <item><description>DocumentModel.Drawings.PictureBullet</description></item>
/// <item><description>DocumentModel.Drawings.SpaceAfter</description></item>
/// <item><description>DocumentModel.Drawings.SpaceBefore</description></item>
/// <item><description>DocumentModel.Drawings.TabStopList</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.ParagraphProperties))]
[DataContract]
[XmlRoot("ParagraphProperties", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(Field))]
[ChildOf(typeof(Paragraph))]
public partial class ParagraphProperties: ModelElement<DXD.ParagraphProperties>
{
  /// <summary>
  ///   Left margin of the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ParagraphProperties.LeftMargin))]
  public Int32? LeftMargin
  {
    get => GetProperty<int>(ref _LeftMargin, GetBackstageObject()?.LeftMargin);
    set => SetProperty(ref _LeftMargin, value);
  }
  private Int32? _LeftMargin;

  /// <summary>
  ///   Right margin of the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ParagraphProperties.RightMargin))]
  public Int32? RightMargin
  {
    get => GetProperty<int>(ref _RightMargin, GetBackstageObject()?.RightMargin);
    set => SetProperty(ref _RightMargin, value);
  }
  private Int32? _RightMargin;

  /// <summary>
  ///   Outline level of the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ParagraphProperties.Level))]
  public Int32? Level
  {
    get => GetProperty<int>(ref _Level, GetBackstageObject()?.Level);
    set => SetProperty(ref _Level, value);
  }
  private Int32? _Level;

  /// <summary>
  ///   Indentation value for the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ParagraphProperties.Indent))]
  public Int32? Indent
  {
    get => GetProperty<int>(ref _Indent, GetBackstageObject()?.Indent);
    set => SetProperty(ref _Indent, value);
  }
  private Int32? _Indent;

  /// <summary>
  ///   Alignment of the paragraph text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ParagraphProperties.Alignment))]
  public TextAlignment? Alignment
  {
    get => GetProperty<TextAlignment>(ref _Alignment, GetBackstageObject()?.Alignment);
    set => SetProperty(ref _Alignment, value);
  }
  private TextAlignment? _Alignment;

  /// <summary>
  ///   Default tab size for the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ParagraphProperties.DefaultTabSize))]
  public Int32? DefaultTabSize
  {
    get => GetProperty<int>(ref _DefaultTabSize, GetBackstageObject()?.DefaultTabSize);
    set => SetProperty(ref _DefaultTabSize, value);
  }
  private Int32? _DefaultTabSize;

  /// <summary>
  ///   Indicates right-to-left text direction.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ParagraphProperties.RightToLeft))]
  public bool? RightToLeft
  {
    get => GetProperty<bool>(ref _RightToLeft, GetBackstageObject()?.RightToLeft);
    set => SetProperty(ref _RightToLeft, value);
  }
  private bool? _RightToLeft;

  /// <summary>
  ///   Enables East Asian line break rules.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ParagraphProperties.EastAsianLineBreak))]
  public bool? EastAsianLineBreak
  {
    get => GetProperty<bool>(ref _EastAsianLineBreak, GetBackstageObject()?.EastAsianLineBreak);
    set => SetProperty(ref _EastAsianLineBreak, value);
  }
  private bool? _EastAsianLineBreak;

  /// <summary>
  ///   TextFormat alignment within the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ParagraphProperties.FontAlignment))]
  public TextFontAlignment? FontAlignment
  {
    get => GetProperty<TextFontAlignment>(ref _FontAlignment, GetBackstageObject()?.FontAlignment);
    set => SetProperty(ref _FontAlignment, value);
  }
  private TextFontAlignment? _FontAlignment;

  /// <summary>
  ///   Enables Latin line break rules.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ParagraphProperties.LatinLineBreak))]
  public bool? LatinLineBreak
  {
    get => GetProperty<bool>(ref _LatinLineBreak, GetBackstageObject()?.LatinLineBreak);
    set => SetProperty(ref _LatinLineBreak, value);
  }
  private bool? _LatinLineBreak;

  /// <summary>
  ///   Enables hanging punctuation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ParagraphProperties.Height))]
  public bool? Height
  {
    get => GetProperty<bool>(ref _Height, GetBackstageObject()?.Height);
    set => SetProperty(ref _Height, value);
  }
  private bool? _Height;

  /// <summary>
  ///   Distance spacing for the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ParagraphProperties.LineSpacing))]
  public LineSpacing? LineSpacing
  {
    get => GetProperty<LineSpacing>(ref _LineSpacing, GetBackstageObject()?.LineSpacing);
    set => SetProperty(ref _LineSpacing, value);
  }
  private LineSpacing? _LineSpacing;

  /// <summary>
  ///   Space before the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ParagraphProperties.SpaceBefore))]
  public SpaceBefore? SpaceBefore
  {
    get => GetProperty<SpaceBefore>(ref _SpaceBefore, GetBackstageObject()?.SpaceBefore);
    set => SetProperty(ref _SpaceBefore, value);
  }
  private SpaceBefore? _SpaceBefore;

  /// <summary>
  ///   Space after the paragraph.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ParagraphProperties.SpaceAfter))]
  public SpaceAfter? SpaceAfter
  {
    get => GetProperty<SpaceAfter>(ref _SpaceAfter, GetBackstageObject()?.SpaceAfter);
    set => SetProperty(ref _SpaceAfter, value);
  }
  private SpaceAfter? _SpaceAfter;

  /// <summary>
  ///  Specifies the paragraph has an auto-numbered bullet applied to it.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.AutoNumberedBullet))]
  public Boolean? AutoNumberedBullet
  {
    get => GetElement<Boolean?, DXD.AutoNumberedBullet>(ref _AutoNumberedBullet, GetBackstageObject());
    set => SetProperty(ref _AutoNumberedBullet, value);
  }
  private Boolean? _AutoNumberedBullet;

  /// <summary>
  ///  Specifies the color to be used on bullet characters.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.BulletColor))]
  public ColorType? BulletColor
  {
    get => GetElement<ColorType, DXD.BulletColor>(ref _BulletColor, GetBackstageObject());
    set => SetProperty(ref _BulletColor, value);
  }
  private ColorType? _BulletColor;

  /// <summary>
  ///  Specifies the color of the bullets should be the same as of the text run.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.BulletColorText))]
  public Boolean? BulletColorText
  {
    get => GetElement<Boolean?, DXD.BulletColorText>(ref _BulletColorText, GetBackstageObject());
    set => SetProperty(ref _BulletColorText, value);
  }
  private Boolean? _BulletColorText;

  /// <summary>
  ///  Specifies the typeface name of the font of bullet characters.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.BulletFont))]
  public string? BulletFont
  {
    get => GetElement<string, DXD.BulletFont>(ref _BulletFont, GetBackstageObject());
    set => SetProperty(ref _BulletFont, value);
  }
  private string? _BulletFont;

  /// <summary>
  ///  Specifies the font of the bullets should be the same as of the text run.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.BulletFontText))]
  public Boolean? BulletFontText
  {
    get => GetElement<Boolean?, DXD.BulletFontText>(ref _BulletFontText, GetBackstageObject());
    set => SetProperty(ref _BulletFontText, value);
  }
  private Boolean? _BulletFontText;

  /// <summary>
  ///  Specifies the percentage of the text size of the bullets. This attribute should not be lower than 25% and not be higher than 400%..
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.BulletSizePercentage))]
  public Percentage? BulletSizePercentage
  {
    get => GetElement<Percentage?, DXD.BulletSizePercentage>(ref _BulletSizePercentage, GetBackstageObject());
    set => SetProperty(ref _BulletSizePercentage, value);
  }
  private Percentage? _BulletSizePercentage;

  /// <summary>
  ///  Specifies text size of the bullets in hundredths of a point. 
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.BulletSizePoints))]
  public CPS? BulletSizePoints
  {
    get => GetElement<CPS, DXD.BulletSizePoints>(ref _BulletSizePoints, GetBackstageObject());
    set => SetProperty(ref _BulletSizePoints, value);
  }
  private CPS? _BulletSizePoints;
}
