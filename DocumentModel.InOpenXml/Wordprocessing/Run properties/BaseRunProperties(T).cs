using System.CodeDom;

using DocumentModel.Drawings;

namespace DocumentModel.Wordprocessing;
/// <summary>
/// Base interface for all RunProperties classes, containing common character-level formatting properties for text runs in WordprocessingML documents.
/// Provides control over fonts, bold, italic, size, caps, underline, color, spacing, alignment, and other essential run formatting features.
/// </summary>
[DirectAccess(true)]
public abstract partial class BaseRunProperties<OpenXmlElementType> : ModelElement<OpenXmlElementType> where OpenXmlElementType : DX.OpenXmlCompositeElement
{
  /// <summary>
  /// Default constructor for the BaseRunProperties class, initializing a new instance of the BaseRunProperties class.
  /// </summary>
  protected BaseRunProperties() : base() { }

  /// <summary>
  /// Initializes a new instance of the BaseRunProperties class with the specified parent element and OpenXmlElementType.
  /// </summary>
  /// <param name="parent">The parent ModelElement that contains this element. Can be null if this is a root element.</param>
  /// <param name="element">The OpenXmlElementType that provides the underlying element for the run properties.</param>
  protected BaseRunProperties(ModelElement parent, OpenXmlElementType? element) : base(parent, element) { }

  #region Common run properties

  /// <summary>
  /// Fonts used to display the text contents of this run, supporting ASCII, High ANSI, Complex Script, and East Asian character ranges.
  /// </summary>
  [OpenXmlElement(typeof(DXW.RunFonts))]
  [XmlIgnore]
  [JsonIgnore]
  public RunFonts? RunFonts
  {
    get => GetElement<DMW.RunFonts, DXW.RunFonts>(ref _RunFonts, GetBackstageObject()); 
    set => SetProperty(ref _RunFonts, value);
  }
  private RunFonts? _RunFonts;

  /// <summary>
  /// Font name for the run characters in High ANSI code.
  /// </summary>
  [DataMember]
  [MultiCategory("Fonts and attributes")]
  public string? Font
  {
    get => RunFonts?.HighAnsi;
    set
    {
      if (RunFonts == null) RunFonts = new RunFonts();
      RunFonts.HighAnsi = value;
      SetProperty(ref _RunFonts, RunFonts, nameof(RunFonts));
    }
  }

  /// <summary>
  /// Font name for the run characters in Ascii code.
  /// </summary>
  [DataMember]
  [MultiCategory("Fonts and attributes")]
  public string? FontA
  {
    get => RunFonts?.Ascii;
    set
    {
      if (RunFonts == null) RunFonts = new RunFonts();
      RunFonts.Ascii = value;
      SetProperty(ref _RunFonts, RunFonts, nameof(RunFonts));
    }
  }

  /// <summary>
  /// Font name for the run characters in East Asian scripts.
  /// </summary>
  [DataMember]
  [MultiCategory("Fonts and attributes")]
  public string? FontEA
  {
    get => RunFonts?.EastAsia;
    set
    {
      if (RunFonts == null) RunFonts = new RunFonts();
      RunFonts.EastAsia = value;
      SetProperty(ref _RunFonts, RunFonts, nameof(RunFonts));
    }
  }

  /// <summary>
  /// Font name for the run characters in Complex Script.
  /// </summary>
  [DataMember]
  [MultiCategory("Fonts and attributes")]
  public string? FontCS
  {
    get => RunFonts?.ComplexScript;
    set
    {
      if (RunFonts == null) RunFonts = new RunFonts();
      RunFonts.ComplexScript = value;
      SetProperty(ref _RunFonts, RunFonts, nameof(RunFonts));
    }
  }

  /// <summary>
  /// Font theme for the run characters in High ANSI code.
  /// </summary>
  [DataMember]
  [MultiCategory("Fonts and attributes")]
  public ThemeFont? FontTheme
  {
    get => RunFonts?.HighAnsiTheme;
    set
    {
      if (RunFonts == null) RunFonts = new RunFonts();
      RunFonts.HighAnsiTheme = value;
      SetProperty(ref _RunFonts, RunFonts, nameof(RunFonts));
    }
  }

  /// <summary>
  /// Font theme for the run characters in Ascii code.
  /// </summary>
  [DataMember]
  [MultiCategory("Fonts and attributes")]
  public ThemeFont? FontThemeA
  {
    get => RunFonts?.AsciiTheme;
    set
    {
      if (RunFonts == null) RunFonts = new RunFonts();
      RunFonts.AsciiTheme = value;
      SetProperty(ref _RunFonts, RunFonts, nameof(RunFonts));
    }
  }

  /// <summary>
  /// Font theme for the run characters in East Asian scripts.
  /// </summary>
  [DataMember]
  [MultiCategory("Fonts and attributes")]
  public ThemeFont? FontThemeEA
  {
    get => RunFonts?.EastAsiaTheme;
    set
    {
      if (RunFonts == null) RunFonts = new RunFonts();
      RunFonts.EastAsiaTheme = value;
      SetProperty(ref _RunFonts, RunFonts, nameof(RunFonts));
    }
  }

  /// <summary>
  /// Font theme for the run characters in Complex Script.
  /// </summary>
  [DataMember]
  [MultiCategory("Fonts and attributes")]
  public ThemeFont? FontThemeCS
  {
    get => RunFonts?.ComplexScriptTheme;
    set
    {
      if (RunFonts == null) RunFonts = new RunFonts();
      RunFonts.ComplexScriptTheme = value;
      SetProperty(ref _RunFonts, RunFonts, nameof(RunFonts));
    }
  }

  /// <summary>
  /// Font hint for the run, which helps to resolve ambiguous script characters.
  /// </summary>
  [DataMember]
  [MultiCategory("Fonts and attributes")]
  public FontTypeHint? FontTypeHint
  {
    get => RunFonts?.Hint;
    set
    {
      if (RunFonts == null) RunFonts = new RunFonts();
      RunFonts.Hint = value;
      SetProperty(ref _RunFonts, RunFonts, nameof(RunFonts));
    }
  }

  /// <summary>
  /// Bold property for characters in the run.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Bold))]
  [MultiCategory("Fonts and attributes")]
  public Boolean? Bold
  {
    get => GetElement<bool?, DXW.Bold>(ref _Bold, GetBackstageObject());
    set => SetProperty(ref _Bold, value);
  }
  private Boolean? _Bold;

  /// <summary>
  /// Separate bold property for characters in the complex script.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.BoldComplexScript))]
  [MultiCategory("Fonts and attributes")]
  public Boolean? BoldCS
  {
    get => GetElement<bool?, DXW.BoldComplexScript>(ref _BoldCS, GetBackstageObject());
    set => SetProperty(ref _BoldCS, value);
  }
  private Boolean? _BoldCS;

  /// <summary>
  /// Italic property for characters in the run.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Italic))]
  [MultiCategory("Fonts and attributes")]
  public Boolean? Italic
  {
    get => GetElement<bool?, DXW.Italic>(ref _Italic, GetBackstageObject());
    set => SetProperty(ref _Italic, value);
  }
  private Boolean? _Italic;

  /// <summary>
  /// Separate italic property for characters in the complex script.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.ItalicComplexScript))]
  [MultiCategory("Fonts and attributes")]
  public Boolean? ItalicCS
  {
    get => GetElement<bool?, DXW.ItalicComplexScript>(ref _ItalicCS, GetBackstageObject());
    set => SetProperty(ref _ItalicCS, value);
  }
  private Boolean? _ItalicCS;

  /// <summary>
  /// TextFormat size for the run, measured in half points.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.FontSize))]
  [MultiCategory("Fonts and attributes")]
  public HPS? FontSize
  {
    get => GetElement<HPS?, DXW.FontSize>(ref _FontSize, GetBackstageObject());
    set => SetProperty(ref _FontSize, value);
  }
  private HPS? _FontSize;

  /// <summary>
  /// Separate font size for characters in complex script, measured in half points.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.FontSizeComplexScript))]
  [MultiCategory("Fonts and attributes")]
  public HPS? FontSizeCS
  {
    get => GetElement<HPS?, DXW.FontSizeComplexScript>(ref _FontSizeCS, GetBackstageObject());
    set => SetProperty(ref _FontSizeCS, value);
  }
  private HPS? _FontSizeCS;

  /// <summary>
  /// Formats lowercase characters as capital letters for display only.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Caps))]
  [MultiCategory("Fonts and attributes")]
  public bool? AllCaps
  {
    get => GetElement<bool?, DXW.Caps>(ref _AllCaps, GetBackstageObject());
    set => SetProperty(ref _AllCaps, value);
  }
  private bool? _AllCaps;

  /// <summary>
  /// Formats small letter characters as capital letters in a smaller font size for display only.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SmallCaps))]
  [MultiCategory("Fonts and attributes")]
  public bool? SmallCaps
  {
    get => GetElement<bool?, DXW.SmallCaps>(ref _SmallCaps, GetBackstageObject());
    set => SetProperty(ref _SmallCaps, value);
  }
  private bool? _SmallCaps;

  /// <summary>
  /// Underline style for the run contents.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Underline))]
  [MultiCategory("Fonts and attributes")]
  public Underline? Underline
  {
    get => GetElement<Underline?, DXW.Underline>(ref _Underline, GetBackstageObject());
    set => SetProperty(ref _Underline, value);
  }
  private Underline? _Underline;

  /// <summary>
  /// Displays a single horizontal line through the center of the run.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Strike))]
  [MultiCategory("Fonts and attributes")]
  public bool? Strike
  {
    get => GetElement<bool?, DXW.Strike>(ref _Strike, GetBackstageObject());
    set => SetProperty(ref _Strike, value);
  }
  private bool? _Strike;

  /// <summary>
  /// Displays two horizontal lines through each character in the run.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.DoubleStrike))]
  [MultiCategory("Fonts and attributes")]
  public bool? DoubleStrike
  {
    get => GetElement<bool?, DXW.DoubleStrike>(ref _DoubleStrike, GetBackstageObject());
    set => SetProperty(ref _DoubleStrike, value);
  }
  private bool? _DoubleStrike;

  /// <summary>
  /// Color used to display the run contents, can be explicit or automatic.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Color))]
  [MultiCategory("Fonts and attributes")]
  public DMW.WordColor? Color
  {
    get => GetElement<DMW.WordColor?, DXW.Color>(ref _Color, GetBackstageObject());
    set => SetProperty(ref _Color, value);
  }
  private DMW.WordColor? _Color;

  /// <summary>
  /// Character pitch added or removed after each character in the run.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Spacing))]
  [MultiCategory("Scaling and spacing")]
  public Twips? Spacing
  {
    get => GetElement<Twips?, DXW.Spacing>(ref _Spacing, GetBackstageObject());
    set => SetProperty(ref _Spacing, value);
  }
  private Twips? _Spacing;

  /// <summary>
  /// Amount by which each character is expanded or compressed when rendered.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.CharacterScale))]
  [MultiCategory("Scaling and spacing")]
  public BytePercent? CharacterScale
  {
    get => GetElement<BytePercent?, DXW.CharacterScale>(ref _CharacterScale, GetBackstageObject());
    set => SetProperty(ref _CharacterScale, value);
  }
  private BytePercent? _CharacterScale;

  /// <summary>
  /// Minimum font size for automatic kerning in the run.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Kern))]
  [MultiCategory("Positioning and alignment")]
  public HPS? Kern
  {
    get => GetElement<HPS?, DXW.Kern>(ref _Kern, GetBackstageObject());
    set => SetProperty(ref _Kern, value);
  }
  private HPS? _Kern;

  /// <summary>
  /// Determines if the run uses the document grid characters per line settings.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SnapToGrid))]
  [MultiCategory("Positioning and alignment")]
  public bool? SnapToGrid
  {
    get => GetElement<bool?, DXW.SnapToGrid>(ref _SnapToGrid, GetBackstageObject());
    set => SetProperty(ref _SnapToGrid, value);
  }
  private bool? _SnapToGrid;

  /// <summary>
  /// Alignment for the run contents, supporting subscript and superscript.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.VerticalTextAlignment))]
  [MultiCategory("Positioning and alignment")]
  public VerticalPosition? VerticalTextAlignment
  {
    get => GetElement<VerticalPosition?, DXW.VerticalTextAlignment>(ref _VerticalTextAlignment, GetBackstageObject());
    set => SetProperty(ref _VerticalTextAlignment, value);
  }
  private VerticalPosition? _VerticalTextAlignment;

  /// <summary>
  /// Subscript formatting for the run, which lowers text below the baseline. Setting this to true will set VerticalTextAlignment to Subscript, while setting it to false will clear the subscript formatting if it is currently applied.
  /// </summary>
  [XmlIgnore]
  [JsonIgnore]
  [NotMapped]
  public bool? Subscript
  {
    get => VerticalTextAlignment == VerticalPosition.Subscript;
    set
    {
      if (value == true)
        VerticalTextAlignment = VerticalPosition.Subscript;
      else if (value == false && VerticalTextAlignment == VerticalPosition.Subscript)
        VerticalTextAlignment = VerticalPosition.Baseline;
      else if (value == null && VerticalTextAlignment == VerticalPosition.Subscript)
        VerticalTextAlignment = null;
    }
  }

  /// <summary>
  /// Superscript formatting for the run, which raises text above the baseline. Setting this to true will set VerticalTextAlignment to Superscript, while setting it to false will clear the superscript   formatting if it is currently applied.
  /// </summary>
  [XmlIgnore]
  [JsonIgnore]
  [NotMapped]
  public bool? Superscript
  {
    get => VerticalTextAlignment == VerticalPosition.Superscript;
    set
    {
      if (value == true)
        VerticalTextAlignment = VerticalPosition.Superscript;
      else if (value == false && VerticalTextAlignment == VerticalPosition.Superscript)
        VerticalTextAlignment = VerticalPosition.Baseline;
      else if (value == null && VerticalTextAlignment == VerticalPosition.Superscript)
        VerticalTextAlignment = null;
    }
  }

  /// <summary>
  /// Amount by which text is raised or lowered relative to the baseline, in half-points.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Position))]
  [MultiCategory("Positioning and alignment")]
  public Twips? Position
  {
    get => GetElement<Twips?, DXW.Position>(ref _Position, GetBackstageObject());
    set => SetProperty(ref _Position, value);
  }
  private Twips? _Position;

  /// <summary>
  /// Displays the run contents as an outline by drawing a border around each character glyph.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Outline))]
  [MultiCategory("Effects and Border")]
  public bool? Outline
  {
    get => GetElement<bool?, DXW.Outline>(ref _Outline, GetBackstageObject());
    set => SetProperty(ref _Outline, value);
  }
  private bool? _Outline;

  /// <summary>
  /// Displays the run contents as embossed, making text appear raised off the page.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Emboss))]
  [MultiCategory("Effects and Border")]
  public bool? Emboss
  {
    get => GetElement<bool?, DXW.Emboss>(ref _Emboss, GetBackstageObject());
    set => SetProperty(ref _Emboss, value);
  }
  private bool? _Emboss;

  /// <summary>
  /// Displays the run contents as imprinted (engraved), making text appear pressed into the page.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Imprint))]
  [MultiCategory("Effects and Border")]
  public bool? Imprint
  {
    get => GetElement<bool?, DXW.Imprint>(ref _Imprint, GetBackstageObject());
    set => SetProperty(ref _Imprint, value);
  }
  private bool? _Imprint;

  /// <summary>
  /// Displays the run contents with a shadow effect.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Shadow))]
  [MultiCategory("Effects and Border")]
  public bool? HasShadow
  {
    get => GetElement<bool?, DXW.Shadow>(ref _HasShadow, GetBackstageObject());
    set => SetProperty(ref _HasShadow, value);
  }
  private bool? _HasShadow;

  /// <summary>
  /// Languages used for spell checking and grammar, supporting regular, complex, and East Asian scripts.
  /// </summary>
  [XmlIgnore]
  [JsonIgnore]
  [OpenXmlElement(typeof(DXW.Languages))]
  public Languages? Languages
  {
    get => GetElement<Languages?, DXW.Languages>(ref _Languages, GetBackstageObject());
    set => SetProperty(ref _Languages, value);
  }
  private Languages? _Languages;

  /// <summary>
  /// Normal language ID for the run, used for spell checking and grammar. This property is a shortcut to the Val property of the Languages element.
  /// </summary>
  [DataMember]
  [MultiCategory("Languages and proofing")]
  public string? Language
  {
    get => Languages?.Val;
    set
    {
      if (Languages == null) Languages = new Languages();
      Languages.Val = value;
      SetProperty(ref _Languages, Languages, nameof(Languages));
    }
  }

  /// <summary>
  /// Language ID for East Asian scripts for the run, used for spell checking and grammar. This property is a shortcut to the EastAsia property of the Languages element.
  /// </summary>
  [DataMember]
  [MultiCategory("Languages and proofing")]
  public string? LanguageEA
  {
    get { var result = Languages?.EastAsia; return result; }
    set
    {
      if (Languages == null) Languages = new Languages();
      Languages.EastAsia = value;
      SetProperty(ref _Languages, Languages, nameof(Languages));
    }
  }

  /// <summary>
  /// Language ID for bidirectional scripts for the run, used for spell checking and grammar. This property is a shortcut to the Bidi property of the Languages element.
  /// </summary>
  [DataMember]
  [MultiCategory("Languages and proofing")]
  public string? LanguageBidi
  {
    get => Languages?.Bidi;
    set
    {
      if (Languages == null) Languages = new Languages();
      Languages.Bidi = value;
      SetProperty(ref _Languages, Languages, nameof(Languages));
    }
  }

  /// <summary>
  /// Prevents spelling and grammar errors from being reported for this run.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.NoProof))]
  [MultiCategory("Languages and proofing")]
  public bool? NoProof
  {
    get => GetElement<bool?, DXW.NoProof>(ref _NoProof, GetBackstageObject());
    set => SetProperty(ref _NoProof, value);
  }
  private bool? _NoProof;

  /// <summary>
  /// Shading applied to the run, including background color, pattern, and pattern color.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Shading))]
  [MultiCategory("Effects and Border")]
  public Shading? Shading
  {
    get => GetElement<Shading?, DXW.Shading>(ref _Shading, GetBackstageObject());
    set => SetProperty(ref _Shading, value);
  }
  private Shading? _Shading;

  /// <summary>
  /// Border information for the run, including grouping and rendering details.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Border))]
  [MultiCategory("Effects and Border")]
  public Border? Border
  {
    get => GetElement<Border?, DXW.Border>(ref _Border, GetBackstageObject());
    set => SetProperty(ref _Border, value);
  }
  private Border? _Border;

  /// <summary>
  /// Animated text effect for the run.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.TextEffect))]
  [MultiCategory("Effects and Border")]
  public TextEffect? TextEffect
  {
    get => GetElement<TextEffect?, DXW.TextEffect>(ref _TextEffect, GetBackstageObject());
    set => SetProperty(ref _TextEffect, value);
  }
  private TextEffect? _TextEffect;

  /// <summary>
  /// Resizes run contents to fit a specified width by adjusting character size.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.FitText))]
  [MultiCategory("Scaling and spacing")]
  public FitText? FitText
  {
    get => GetElement<FitText?, DXW.FitText>(ref _FitText, GetBackstageObject());
    set => SetProperty(ref _FitText, value);
  }
  private FitText? _FitText;

  /// <summary>
  /// Emphasis mark applied to each non-space character in the run.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Emphasis))]
  public EmphasisMark? Emphasis
  {
    get => GetElement<EmphasisMark?, DXW.Emphasis>(ref _Emphasis, GetBackstageObject());
    set => SetProperty(ref _Emphasis, value);
  }
  private EmphasisMark? _Emphasis;

  /// <summary>
  /// East Asian typography settings, including two lines in one and horizontal in vertical text options.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.EastAsianLayout))]
  public EastAsianLayout? EastAsianLayout
  {
    get => GetElement<EastAsianLayout?, DXW.EastAsianLayout>(ref _EastAsianLayout, GetBackstageObject());
    set => SetProperty(ref _EastAsianLayout, value);
  }
  private EastAsianLayout? _EastAsianLayout;

  /// <summary>
  /// Hides the run contents from display at display time in the document.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Vanish))]
  public bool? Hidden
  {
    get => GetElement<bool?, DXW.Vanish>(ref _hidden, GetBackstageObject());
    set => SetProperty(ref _hidden, value);
  }
  private bool? _hidden;

  /// <summary>
  /// Ensures the run always behaves as hidden, even when hidden text is displayed (for paragraph marks).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SpecVanish))]
  public bool? HiddenAlways
  {
    get => GetElement<bool?, DXW.SpecVanish>(ref _hiddenAlways, GetBackstageObject());
    set => SetProperty(ref _hiddenAlways, value);
  }
  private bool? _hiddenAlways;

  /// <summary>
  /// Hides the run contents from display in web page view.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.WebHidden))]
  public bool? HiddenInWeb
  {
    get => GetElement<bool?, DXW.WebHidden>(ref _hiddenInWeb, GetBackstageObject());
    set => SetProperty(ref _hiddenInWeb, value);
  }
  private bool? _hiddenInWeb;

  #endregion
  ///// <summary>
  ///// Drawing properties collected from run properties.
  ///// </summary>
  //public DrawingProperties? DrawingProperties
  //{
  //  get => _DrawingProperties;
  //  set => SetProperty(ref _DrawingProperties, value);
  //}
  //private DrawingProperties? _DrawingProperties;
}

/// <summary>
/// Concrete class for BaseRunProperties
/// </summary>
[DataContract]
[XmlRoot("BaseRunProperties", Namespace = "DocumentModel.Wordprocessing")]
public class BaseRunProperties : BaseRunProperties<DXW.RunPropertiesBaseStyle>
{
}