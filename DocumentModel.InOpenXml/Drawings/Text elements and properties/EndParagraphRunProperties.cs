using DocumentFormat.OpenXml.EMMA;

namespace DocumentModel.Drawings;

/// <summary>
///   Represents formatting properties applied to the last run in a paragraph, including outline, fill, effects, highlight, underline, font, hyperlink, and text direction settings.
/// </summary>
[OpenXmlType(typeof(DXD.EndParagraphRunProperties))]
[DataContract]
[XmlRoot("EndParagraphRunProperties", Namespace = "DocumentModel.Drawings")]
public partial class EndParagraphRunProperties: ModelElement<DXD.EndParagraphRunProperties>, IExtendableElement
{
  /// <summary>
  ///   Outline properties for the text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.EndParagraphRunProperties.Outline))]
  public LineProperties? Outline
  {
    get => GetProperty<LineProperties>(ref _Outline, GetBackstageElement()?.Outline);
    set => UpdateField(ref _Outline, value);
  }
  private LineProperties? _Outline;

  /// <summary>
  ///   Fill properties for the text.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.Fill))]
  public Fill? Fill
  {
    get => GetElement<Fill?, DXV.Fill>(ref _Fill, GetBackstageElement());
    set => UpdateField(ref _Fill, value);
  }
  private Fill? _Fill;

  /// <summary>
  ///   List of effects applied to the text.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.EffectList))]
  public EffectList? EffectList
  {
    get => GetElement<EffectList?, DXD.EffectList>(ref _EffectList, GetBackstageElement());
    set => UpdateField(ref _EffectList, value);
  }
  private EffectList? _EffectList;

  /// <summary>
  ///   Effect DAG (Directed Acyclic Graph) for advanced effect composition.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.EffectDag))]
  public EffectDag? EffectDag
  {
    get => GetElement<EffectDag?, DXD.EffectDag>(ref _EffectDag, GetBackstageElement());
    set => UpdateField(ref _EffectDag, value);
  }
  private EffectDag? _EffectDag;

  /// <summary>
  ///   Highlight effect for the text.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Highlight))]
  public Highlight? Highlight
  {
    get => GetElement<Highlight?, DXD.Highlight>(ref _Highlight, GetBackstageElement());
    set => UpdateField(ref _Highlight, value);
  }
  private Highlight? _Highlight;

  /// <summary>
  ///   Indicates whether underline follows the text color.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.UnderlineFollowsText))]
  public bool? UnderlineFollowsText
  {
    get => GetElement<bool?, DXD.UnderlineFollowsText>(ref _UnderlineFollowsText, GetBackstageElement());
    set => UpdateField(ref _UnderlineFollowsText, value);
  }
  private bool? _UnderlineFollowsText;

  /// <summary>
  ///   Underline properties for the text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.EndParagraphRunProperties.Underline))]
  public LineProperties? Underline
  {
    get => GetProperty<LineProperties>(ref _Underline, GetBackstageElement()?.Underline);
    set => UpdateField(ref _Underline, value);
  }
  private LineProperties? _Underline;

  /// <summary>
  ///   Indicates whether underline uses the text fill.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.UnderlineFillText))]
  public bool? UnderlineFillText
  {
    get => GetElement<bool?, DXD.UnderlineFillText>(ref _UnderlineFillText, GetBackstageElement());
    set => UpdateField(ref _UnderlineFillText, value);
  }
  private bool? _UnderlineFillText;

  /// <summary>
  ///   Fill properties for the underline.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXV.Fill))]
  public Fill? UnderlineFill
  {
    get => GetElement<Fill?, DXV.Fill>(ref _UnderlineFill, GetBackstageElement());
    set => UpdateField(ref _UnderlineFill, value);
  }
  private Fill? _UnderlineFill;

  /// <summary>
  ///   TextFormat settings for Latin text.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.TextFontType))]
  public TextFontType? LatinFont
  {
    get => GetElement<TextFontType?, DXD.TextFontType>(ref _LatinFont, GetBackstageElement());
    set => UpdateField(ref _LatinFont, value);
  }
  private TextFontType? _LatinFont;

  /// <summary>
  ///   TextFormat settings for East Asian text.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.TextFontType))]
  public TextFontType? EastAsianFont
  {
    get => GetElement<TextFontType?, DXD.TextFontType>(ref _EastAsianFont, GetBackstageElement());
    set => UpdateField(ref _EastAsianFont, value);
  }
  private TextFontType? _EastAsianFont;

  /// <summary>
  ///   TextFormat settings for complex script text.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.TextFontType))]
  public TextFontType? ComplexScriptFont
  {
    get => GetElement<TextFontType?, DXD.TextFontType>(ref _ComplexScriptFont, GetBackstageElement());
    set => UpdateField(ref _ComplexScriptFont, value);
  }
  private TextFontType? _ComplexScriptFont;

  /// <summary>
  ///   TextFormat settings for symbol text.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.TextFontType))]
  public TextFontType? SymbolFont
  {
    get => GetElement<TextFontType?, DXD.TextFontType>(ref _SymbolFont, GetBackstageElement());
    set => UpdateField(ref _SymbolFont, value);
  }
  private TextFontType? _SymbolFont;

  /// <summary>
  ///   Hyperlink action triggered on click.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.HyperlinkOnClick))]
  public HyperlinkOnClick? HyperlinkOnClick
  {
    get => GetElement<HyperlinkOnClick?, DXD.HyperlinkOnClick>(ref _HyperlinkOnClick, GetBackstageElement());
    set => UpdateField(ref _HyperlinkOnClick, value);
  }
  private HyperlinkOnClick? _HyperlinkOnClick;

  /// <summary>
  ///   Hyperlink action triggered on mouse over.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.HyperlinkOnMouseOver))]
  public HyperlinkOnMouseOver? HyperlinkOnMouseOver
  {
    get => GetElement<HyperlinkOnMouseOver?, DXD.HyperlinkOnMouseOver>(ref _HyperlinkOnMouseOver, GetBackstageElement());
    set => UpdateField(ref _HyperlinkOnMouseOver, value);
  }
  private HyperlinkOnMouseOver? _HyperlinkOnMouseOver;

  /// <summary>
  ///   Indicates whether the text direction is right-to-left.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.RightToLeft))]
  public bool? RightToLeft
  {
    get => GetElement<bool?, DXD.RightToLeft>(ref _RightToLeft, GetBackstageElement());
    set => UpdateField(ref _RightToLeft, value);
  }
  private bool? _RightToLeft;

  /// <summary>
  /// List of extension properties for additional or future extensibility.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetElement<ExtensionList?, DXD.ExtensionList>(ref _ExtensionList, GetBackstageElement());
    set => UpdateField(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}