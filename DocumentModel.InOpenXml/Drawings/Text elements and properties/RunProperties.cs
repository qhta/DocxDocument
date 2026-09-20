namespace DocumentModel.Drawings;

/// <summary>
///   Represents formatting properties for a text run, including outline, fill, effects, highlight, underline, font, hyperlink, text direction, and collected drawing properties.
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
[OpenXmlType(typeof(DXD.RunProperties))]
[DataContract]
[XmlRoot("RunProperties", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(Break))]
[ChildOf(typeof(Field))]
[ChildOf(typeof(Run))]
public partial class RunProperties: ModelElement<DXD.RunProperties>
{
  /// <summary>
  ///   Outline properties for the text run.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.RunProperties.Outline))]
  public Outline? Outline
  {
    get => GetProperty(ref _Outline, GetBackstageObject()?.Outline);
    set => SetProperty(ref _Outline, value);
  }
  private Outline? _Outline;

  /// <summary>
  ///   Fill properties for the text run.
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
    get => GetElement(ref _Fill, GetBackstageObject(), 
      typeof(DXD.BlipFill),
      typeof(DXD.GradientFill),
      typeof(DXD.GroupFill),
      typeof(DXD.NoFill),
      typeof(DXD.PatternFill),
      typeof(DXD.SolidFill));
    set => SetProperty(ref _Fill, value);
  }
  private Fill? _Fill;

  /// <summary>
  ///   List of effects applied to the text run.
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
  ///   Effect DAG (Directed Acyclic Graph) for advanced effect composition.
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
  ///   Highlight effect for the text run.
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
  ///   Indicates whether underline follows the text color.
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
  ///   Underline properties for the text run.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.RunProperties.Underline))]
  public Underline? Underline
  {
    get => GetProperty(ref _Underline, GetBackstageObject()?.Underline);
    set => SetProperty(ref _Underline, value);
  }
  private Underline? _Underline;

  /// <summary>
  ///   Indicates whether underline uses the text fill.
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
  ///   Fill properties for the underline.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.Fill))]
  public Fill? UnderlineFill
  {
    get => GetElement(ref _UnderlineFill, GetBackstageObject(), typeof(DXV.Fill));
    set => SetProperty(ref _UnderlineFill, value);
  }
  private Fill? _UnderlineFill;

  /// <summary>
  ///   TextFormat settings for Latin text.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.TextFontType))]
  public TextFontType? LatinFont
  {
    get => GetElement(ref _LatinFont, GetBackstageObject(), typeof(DXD.TextFontType));
    set => SetProperty(ref _LatinFont, value);
  }
  private TextFontType? _LatinFont;

  /// <summary>
  ///   TextFormat settings for East Asian text.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.TextFontType))]
  public TextFontType? EastAsianFont
  {
    get => GetElement(ref _EastAsianFont, GetBackstageObject(), typeof(DXD.TextFontType));
    set => SetProperty(ref _EastAsianFont, value);
  }
  private TextFontType? _EastAsianFont;

  /// <summary>
  ///   TextFormat settings for complex script text.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.TextFontType))]
  public TextFontType? ComplexScriptFont
  {
    get => GetElement(ref _ComplexScriptFont, GetBackstageObject(), typeof(DXD.TextFontType));
    set => SetProperty(ref _ComplexScriptFont, value);
  }
  private TextFontType? _ComplexScriptFont;

  /// <summary>
  ///   TextFormat settings for symbol text.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.TextFontType))]
  public TextFontType? SymbolFont
  {
    get => GetElement(ref _SymbolFont, GetBackstageObject(), typeof(DXD.TextFontType));
    set => SetProperty(ref _SymbolFont, value);
  }
  private TextFontType? _SymbolFont;

  /// <summary>
  ///   Hyperlink action triggered on click.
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
  ///   Hyperlink action triggered on mouse over.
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
  ///   Indicates whether the text direction is right-to-left.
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
  ///   Collected drawing properties for a text run.
  /// </summary>
  [OpenXmlNotMapped]
  public DrawingProperties? DrawingProperties
  {
    get => _DrawingProperties;
    set => SetProperty(ref _DrawingProperties, value);
  }
  private DrawingProperties? _DrawingProperties;

  /// <summary>
  /// List of extension properties for the run properties, used for extensibility scenarios.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetElement(ref _ExtensionList, GetBackstageObject(), typeof(DXD.ExtensionList));
    set => SetProperty(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}
