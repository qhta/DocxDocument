namespace DocumentModel.Wordprocessing;
/// <summary>
/// Base interface for all RunProperties classes, containing common character-level formatting properties for text runs in WordprocessingML documents.
/// Provides control over fonts, bold, italic, size, caps, underline, color, spacing, alignment, and other essential run formatting features.
/// </summary>
public abstract partial class BaseRunProperties<OpenXmlElementType> : ModelElement<OpenXmlElementType> where OpenXmlElementType : DX.OpenXmlCompositeElement
{
  /// <summary>
  /// Default constructor for the BaseRunProperties class, initializing a new instance of the BaseRunProperties class.
  /// </summary>
  protected BaseRunProperties() : base() { }

  /// <summary>
  /// Initializes a new instance of the BaseRunProperties class with the specified parent element.
  /// </summary>
  /// <param name="parent"></param>
  protected BaseRunProperties(ModelElement parent) : base(parent) { }

  /// <summary>
  /// Initializes a new instance of the BaseRunProperties class with the specified parent element and OpenXmlElementTypes.
  /// </summary>
  /// <param name="parent">The parent ModelElement that contains this element. Can be null if this is a root element.</param>
  /// <param name="element">The OpenXmlElementTypes that provides the underlying element for the run properties.</param>
  protected BaseRunProperties(ModelElement parent, OpenXmlElementType? element) : base(parent, element) { }

  /// <summary>
  /// Initializes a new instance of the BaseRunProperties class with the specified OpenXmlElementTypes.
  /// </summary>
  /// <param name="element">The OpenXmlElementTypes that provides the underlying element for the run properties.</param>
  protected BaseRunProperties(OpenXmlElementType element): base (element) { }

  #region Common run properties

  /// <summary>
  /// Fonts used to display the text contents of this run, supporting ASCII, High ANSI, Complex Script, and East Asian character ranges.
  /// </summary>
  [OpenXmlElement(typeof(DXW.RunFonts))]
  [XmlIgnore]
  [JsonIgnore]
  public RunFonts? RunFonts
  {
    get => GetProperty(ref _RunFonts); 
    set => SetProperty(ref _RunFonts, value);
  }
  private RunFonts? _RunFonts;

  /// <summary>
  /// Font name for the run characters in High ANSI code.
  /// </summary>
  [DataMember]
  [OpenXmlNotMapped]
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
  [OpenXmlNotMapped]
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
  [OpenXmlNotMapped]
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
  [OpenXmlNotMapped]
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
  [OpenXmlNotMapped]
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
  [OpenXmlNotMapped]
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
  [OpenXmlNotMapped]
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
  [OpenXmlNotMapped]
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
  [OpenXmlNotMapped]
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
  public bool? Bold
  {
    get => GetProperty(ref _Bold);
    set => SetProperty(ref _Bold, value);
  }
  private bool? _Bold;

  /// <summary>
  /// Separate bold property for characters in the complex script.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.BoldComplexScript))]
  [MultiCategory("Fonts and attributes")]
  public bool? BoldCS
  {
    get => GetProperty(ref _BoldCS);
    set => SetProperty(ref _BoldCS, value);
  }
  private bool? _BoldCS;

  /// <summary>
  /// Italic property for characters in the run.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Italic))]
  [MultiCategory("Fonts and attributes")]
  public bool? Italic
  {
    get => GetProperty(ref _Italic);
    set => SetProperty(ref _Italic, value);
  }
  private bool? _Italic;

  /// <summary>
  /// Separate italic property for characters in the complex script.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.ItalicComplexScript))]
  [MultiCategory("Fonts and attributes")]
  public bool? ItalicCS
  {
    get => GetProperty(ref _ItalicCS);
    set => SetProperty(ref _ItalicCS, value);
  }
  private bool? _ItalicCS;

  /// <summary>
  /// TextFormat size for the run, measured in half points.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.FontSize))]
  [MultiCategory("Fonts and attributes")]
  public HalfPoints? FontSize
  {
    get => GetProperty(ref _FontSize);
    set => SetProperty(ref _FontSize, value);
  }
  private HalfPoints? _FontSize;

  /// <summary>
  /// Separate font size for characters in complex script, measured in half points.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.FontSizeComplexScript))]
  [MultiCategory("Fonts and attributes")]
  public HalfPoints? FontSizeCS
  {
    get => GetProperty(ref _FontSizeCS);
    set => SetProperty(ref _FontSizeCS, value);
  }
  private HalfPoints? _FontSizeCS;

  /// <summary>
  /// Formats lowercase characters as capital letters for display only.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Caps))]
  [MultiCategory("Fonts and attributes")]
  public bool? AllCaps
  {
    get => GetProperty(ref _AllCaps);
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
    get => GetProperty(ref _SmallCaps);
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
    get => GetProperty(ref _Underline);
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
    get => GetProperty(ref _Strike);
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
    get => GetProperty(ref _DoubleStrike);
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
    get => GetProperty(ref _Color);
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
    get => GetProperty(ref _Spacing);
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
    get => GetProperty(ref _CharacterScale);
    set => SetProperty(ref _CharacterScale, value);
  }
  private BytePercent? _CharacterScale;

  /// <summary>
  /// Minimum font size for automatic kerning in the run.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Kern))]
  [MultiCategory("Positioning and alignment")]
  public HalfPoints? Kern
  {
    get => GetProperty(ref _Kern);
    set => SetProperty(ref _Kern, value);
  }
  private HalfPoints? _Kern;

  /// <summary>
  /// Determines if the run uses the document grid characters per line settings.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.SnapToGrid))]
  [MultiCategory("Positioning and alignment")]
  public bool? SnapToGrid
  {
    get => GetProperty(ref _SnapToGrid);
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
    get => GetProperty(ref _VerticalTextAlignment);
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
    get => GetProperty(ref _Position);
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
    get => GetProperty(ref _Outline);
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
    get => GetProperty(ref _Emboss);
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
    get => GetProperty(ref _Imprint);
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
    get => GetProperty(ref _HasShadow);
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
    get => GetProperty(ref _Languages);
    set => SetProperty(ref _Languages, value);
  }
  private Languages? _Languages;

  /// <summary>
  /// Normal language ID for the run, used for spell checking and grammar. This property is a shortcut to the Val property of the Languages element.
  /// </summary>
  [DataMember]
  [OpenXmlNotMapped]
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
  [OpenXmlNotMapped]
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
  [OpenXmlNotMapped]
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
    get => GetProperty(ref _NoProof);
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
    get => GetProperty(ref _Shading);
    set => SetProperty(ref _Shading, value);
  }
  private Shading? _Shading;

  /// <summary>
  /// Border information for the run, including grouping and rendering details.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Border))]
  [MultiCategory("Effects and Border")]
  public Border<DXW.Border>? Border
  {
    get => GetProperty(ref _Border);
    set => SetProperty(ref _Border, value);
  }
  private Border<DXW.Border>? _Border;

  /// <summary>
  /// Animated text effect for the run.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.TextEffect))]
  [MultiCategory("Effects and Border")]
  public TextEffect? TextEffect
  {
    get => GetProperty(ref _TextEffect);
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
    get => GetProperty(ref _FitText);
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
    get => GetProperty(ref _Emphasis);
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
    get => GetProperty(ref _EastAsianLayout);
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
    get => GetProperty(ref _hidden);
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
    get => GetProperty(ref _hiddenAlways);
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
    get => GetProperty(ref _hiddenInWeb);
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
public partial class BaseRunProperties : BaseRunProperties<DXW.RunPropertiesBaseStyle>
{
}