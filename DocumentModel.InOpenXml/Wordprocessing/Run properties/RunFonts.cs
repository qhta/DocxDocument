namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents font selection and theme font mapping for a text run in WordprocessingML documents.
/// This class enables specification of font names and theme fonts for ASCII, High ANSI, East Asian, and complex script character ranges, as well as font type hints for advanced font selection and rendering.
/// </summary>
[DataContract]
[OpenXmlType(typeof(DXW.RunFonts))]
[XmlRoot("RunFonts", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(NumberingSymbolRunProperties))]
[ChildOf(typeof(ParagraphMarkRunProperties))]
[ChildOf(typeof(PreviousParagraphMarkRunProperties))]
[ChildOf(typeof(PreviousRunProperties))]
[ChildOf(typeof(RunProperties))]
[ChildOf(typeof(StyleRunProperties))]
[ChildOf(typeof(TableStyleRunProperties))]
public partial class RunFonts: ModelElement<DXW.RunFonts>
{
  /// <summary>
  /// TextFormat content type hint, specifying the intended use or type of the font (e.g., default, East Asian, complex script).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RunFonts.Hint))]
  public FontTypeHint? Hint
  {
    get => GetProperty<FontTypeHint>(ref _Hint, GetBackstageObject()?.Hint);
    set => SetProperty(ref _Hint, value);
  }
  private FontTypeHint? _Hint;

  /// <summary>
  /// TextFormat information for ASCII characters (first 128 Unicode code points).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RunFonts.Ascii))]
  public String? Ascii
  {
    get => GetProperty(ref _Ascii, GetBackstageObject()?.Ascii);
    set => SetProperty(ref _Ascii, value);
  }
  private String? _Ascii;

  /// <summary>
  /// TextFormat information for High ANSI characters (extended Latin and other Western scripts).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RunFonts.HighAnsi))]
  public String? HighAnsi
  {
    get => GetProperty(ref _highAnsi, GetBackstageObject()?.HighAnsi);
    set => SetProperty(ref _highAnsi, value);
  }
  private String? _highAnsi;

  /// <summary>
  /// TextFormat information for East Asian characters (Chinese, Japanese, Korean, etc.).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RunFonts.EastAsia))]
  public String? EastAsia
  {
    get => GetProperty(ref _EastAsia, GetBackstageObject()?.EastAsia);
    set => SetProperty(ref _EastAsia, value);
  }
  private String? _EastAsia;

  /// <summary>
  /// TextFormat information for complex script characters (Arabic, Hebrew, Thai, etc.).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RunFonts.ComplexScript))]
  public String? ComplexScript
  {
    get => GetProperty(ref _ComplexScript, GetBackstageObject()?.ComplexScript);
    set => SetProperty(ref _ComplexScript, value);
  }
  private String? _ComplexScript;

  /// <summary>
  /// Theme font for ASCII characters, enabling theme-based font selection for ASCII text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RunFonts.AsciiTheme))]
  public ThemeFont? AsciiTheme
  {
    get => GetProperty<ThemeFont>(ref _AsciiTheme, GetBackstageObject()?.AsciiTheme);
    set => SetProperty(ref _AsciiTheme, value);
  }
  private ThemeFont? _AsciiTheme;

  /// <summary>
  /// Theme font for High ANSI characters, enabling theme-based font selection for extended Latin and Western scripts.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RunFonts.HighAnsiTheme))]
  public ThemeFont? HighAnsiTheme
  {
    get => GetProperty<ThemeFont>(ref _HighAnsiTheme, GetBackstageObject()?.HighAnsiTheme);
    set => SetProperty(ref _HighAnsiTheme, value);
  }
  private ThemeFont? _HighAnsiTheme;

  /// <summary>
  /// Theme font for East Asian characters, enabling theme-based font selection for CJK scripts.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RunFonts.EastAsiaTheme))]
  public ThemeFont? EastAsiaTheme
  {
    get => GetProperty<ThemeFont>(ref _EastAsiaTheme, GetBackstageObject()?.EastAsiaTheme);
    set => SetProperty(ref _EastAsiaTheme, value);
  }
  private ThemeFont? _EastAsiaTheme;

  /// <summary>
  /// Theme font for complex script characters, enabling theme-based font selection for bidirectional and complex scripts.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.RunFonts.ComplexScriptTheme))]
  public ThemeFont? ComplexScriptTheme
  {
    get => GetProperty<ThemeFont>(ref _ComplexScriptTheme, GetBackstageObject()?.ComplexScriptTheme);
    set => SetProperty(ref _ComplexScriptTheme, value);
  }
  private ThemeFont? _ComplexScriptTheme;
}