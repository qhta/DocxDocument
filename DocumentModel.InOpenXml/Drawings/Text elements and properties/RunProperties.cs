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
  public LineProperties? Outline
  {
    get => GetProperty<LineProperties>(ref _Outline, GetBackstageObject()?.Outline);
    set => SetProperty(ref _Outline, value);
  }
  private LineProperties? _Outline;

  /// <summary>
  ///   Fill properties for the text run.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.Fill))]
  public Fill? Fill
  {
    get => GetElement<Fill?, DXV.Fill>(ref _Fill, GetBackstageObject());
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
    get => GetElement<EffectList?, DXD.EffectList>(ref _EffectList, GetBackstageObject());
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
    get => GetElement<EffectDag?, DXD.EffectDag>(ref _EffectDag, GetBackstageObject());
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
    get => GetElement<Highlight?, DXD.Highlight>(ref _Highlight, GetBackstageObject());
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
    get => GetElement<bool?, DXD.UnderlineFollowsText>(ref _UnderlineFollowsText, GetBackstageObject());
    set => SetProperty(ref _UnderlineFollowsText, value);
  }
  private bool? _UnderlineFollowsText;

  /// <summary>
  ///   Underline properties for the text run.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.RunProperties.Underline))]
  public LineProperties? Underline
  {
    get => GetProperty<LineProperties>(ref _Underline, GetBackstageObject()?.Underline);
    set => SetProperty(ref _Underline, value);
  }
  private LineProperties? _Underline;

  /// <summary>
  ///   Indicates whether underline uses the text fill.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.UnderlineFillText))]
  public bool? UnderlineFillText
  {
    get => GetElement<bool?, DXD.UnderlineFillText>(ref _UnderlineFillText, GetBackstageObject());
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
    get => GetElement<Fill?, DXV.Fill>(ref _UnderlineFill, GetBackstageObject());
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
    get => GetElement<TextFontType?, DXD.TextFontType>(ref _LatinFont, GetBackstageObject());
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
    get => GetElement<TextFontType?, DXD.TextFontType>(ref _EastAsianFont, GetBackstageObject());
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
    get => GetElement<TextFontType?, DXD.TextFontType>(ref _ComplexScriptFont, GetBackstageObject());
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
    get => GetElement<TextFontType?, DXD.TextFontType>(ref _SymbolFont, GetBackstageObject());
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
    get => GetElement<HyperlinkOnClick?, DXD.HyperlinkOnClick>(ref _HyperlinkOnClick, GetBackstageObject());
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
    get => GetElement<HyperlinkOnMouseOver?, DXD.HyperlinkOnMouseOver>(ref _HyperlinkOnMouseOver, GetBackstageObject());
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
    get => GetElement<bool?, DXD.RightToLeft>(ref _RightToLeft, GetBackstageObject());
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
    get => GetElement<ExtensionList?, DXD.ExtensionList>(ref _ExtensionList, GetBackstageObject());
    set => SetProperty(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}
