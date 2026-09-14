// ReSharper disable SpecifyACultureInStringConversionExplicitly

namespace DocumentModel.Wordprocessing;

/// <summary>
/// Specifies the properties for a font used in a WordprocessingML document.
/// A font element is written for each font face used in the document and includes the font name, optional font metrics for substitution, and optional embedded font forms.
/// </summary>
[OpenXmlType(typeof(DXW.Font))]
[DataContract]
[XmlRoot("FontDef", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(FontTable))]
public partial class Font: ModelElement<DXW.Font>
{
  /// <summary>
  /// Primary name of the font, used to link font information with uses in the rFonts element in document content.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Font.Name))]
  public string? Typeface
  {
    get => GetProperty(ref _typeface, GetBackstageObject()?.Name);
    set => SetProperty(ref _typeface, value);
  }
  private string? _typeface;

  /// <summary>
  /// Set of alternative names for the font, stored as a comma-delimited list, used to locate the font if the primary name is unavailable.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Font.AltName))]
  public StringList? Aliases
  {
    get => GetProperty<StringList>(ref _Aliases, GetBackstageObject()?.AltName);
    set => SetProperty(ref _Aliases, value);
  }
  private StringList? _Aliases;

  /// <summary>
  /// Panose-1 classification number, used for font substitution logic to locate appropriate substitute fonts.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Font.Panose1Number))]
  public HexBinary? Panose
  {
    get => GetProperty<HexBinary>(ref _panose, GetBackstageObject()?.Panose1Number);
    set => SetProperty(ref _panose, value);
  }
  private HexBinary? _panose;

  /// <summary>
  /// Character set supported by the font, used for font substitution logic.
  /// </summary>
  [DataMember]
  [OpenXmlLoadData(nameof(LoadCharset))]
  [OpenXmlUpdateData(nameof(UpdateCharset))]
  public HexByte? Charset
  {
    get => GetProperty<HexByte>(ref _charset, GetBackstageObject()?.FontCharSet);
    set => SetProperty(ref _charset, value);
  }
  private HexByte? _charset;

  /// <summary>
  /// TextFormat family classification (e.g., Roman, Swiss, Modern).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Font.FontFamily))]
  public FontFamily? FontFamily
  {
    get => GetProperty<FontFamily>(ref _fontFamily, GetBackstageObject()?.FontFamily);
    set => SetProperty(ref _fontFamily, value);
  }
  private FontFamily? _fontFamily;

  /// <summary>
  /// Pitch of the font (e.g., fixed, variable).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Font.Pitch))]
  public FontPitch? Pitch
  {
    get => GetProperty<FontPitch>(ref _Pitch, GetBackstageObject()?.Pitch);
    set => SetProperty(ref _Pitch, value);
  }
  private FontPitch? _Pitch;

  /// <summary>
  /// TextFormat signature information, including Unicode subset and code page bitfields.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Font.FontSignature))]
  public HexBinary? FontSignature
  {
    get => GetProperty<HexBinary>(ref _FontSignature, GetBackstageObject()?.FontSignature);
    set => SetProperty(ref _FontSignature, value);
  }
  private HexBinary? _FontSignature;

  /// <summary>
  /// Indicates whether the font is not a TrueType font.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Font.NotTrueType))]
  public bool? NotTrueType
  {
    get => GetProperty<bool>(ref _NotTrueType, GetBackstageObject()?.NotTrueType);
    set => SetProperty(ref _NotTrueType, value);
  }
  private bool? _NotTrueType;

  /// <summary>
  /// Reference to an embedded font part containing the regular (non-bold, non-italic) form of the font,
  /// used for embedding font data within the document package.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Font.EmbedRegularFont))]
  public EmbedFont? EmbedRegularFont
  {
    get => GetProperty<EmbedFont>(ref _EmbedRegularFont, GetBackstageObject()?.EmbedRegularFont);
    set => SetProperty(ref _EmbedRegularFont, value);
  }
  private EmbedFont? _EmbedRegularFont;

  /// <summary>
  /// Reference to an embedded font part containing the bold form of the font,
  /// used for embedding font data within the document package.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Font.EmbedBoldFont))]
  public EmbedFont? EmbedBoldFont
  {
    get => GetProperty<EmbedFont>(ref _EmbedBoldFont, GetBackstageObject()?.EmbedBoldFont);
    set => SetProperty(ref _EmbedBoldFont, value);
  }
  private EmbedFont? _EmbedBoldFont;

  /// <summary>
  /// Reference to an embedded font part containing the italic form of the font,
  /// used for embedding font data within the document package.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Font.EmbedItalicFont))]
  public EmbedFont? EmbedItalicFont
  {
    get => GetProperty<EmbedFont>(ref _EmbedItalicFont, GetBackstageObject()?.EmbedItalicFont);
    set => SetProperty(ref _EmbedItalicFont, value);
  }
  private EmbedFont? _EmbedItalicFont;

  /// <summary>
  /// Reference to an embedded font part containing the bold italic form of the font,
  /// used for embedding font data within the document package.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Font.EmbedBoldItalicFont))]
  public EmbedFont? EmbedBoldItalicFont
  {
    get => GetProperty<EmbedFont>(ref _EmbedBoldItalicFont, GetBackstageObject()?.EmbedBoldItalicFont);
    set => SetProperty(ref _EmbedBoldItalicFont, value);
  }
  private EmbedFont? _EmbedBoldItalicFont;

  /// <summary>
  /// Loads the character set from the specified font source and updates the Charset property accordingly.
  /// </summary>
  /// <remarks>If the source provides a StrictCharacterSet, it is used to update the Charset property.
  /// Otherwise, the Distance property is used. If neither is available, the Charset property remains unchanged.</remarks>
  /// <param name = "fontElement">The font source from which to load the character set. Cannot be null; if the FontCharSet property of the source is
  /// null, no action is taken.</param>
  public void LoadCharset(DXW.Font fontElement)
  {
    if (fontElement.FontCharSet == null)
      Charset = null;
    else if (fontElement.FontCharSet?.Val?.Value != null)
      Charset = new HexByte(fontElement.FontCharSet.Val!.Value!);
    else if (fontElement.FontCharSet?.StrictCharacterSet != null)
      Charset = strictCharacterSets.GetValue2(fontElement.FontCharSet.StrictCharacterSet);
    else
      Charset = null;
  }

  /// <summary>
  /// Updates the character set information of the specified font element to reflect the current charset value.
  /// </summary>
  /// <remarks>If the current charset is null, the font element's character set is cleared. If a strict
  /// character set mapping exists for the current charset, it is applied; otherwise, the charset value is assigned
  /// directly.</remarks>
  /// <param name = "fontElement">The font element whose character set will be updated. This parameter must not be null.</param>
  public void UpdateCharset(DXW.Font fontElement)
  {
    if (Charset is null)
      fontElement.FontCharSet = null;
    else
    {
      fontElement.FontCharSet = new DXW.FontCharSet()
      {
        Val = Charset.ToString(),
      };
    }
  }
  private static readonly BiDiDictionary<DXW.StrictCharacterSet, string> strictCharacterSets =
    new BiDiDictionary<DXW.StrictCharacterSet, string>()
    {
      {
        DXW.StrictCharacterSet.chsAnsi,
        "ansi"
      },
      {
        DXW.StrictCharacterSet.chsMacFfn,
        "macintosh"
      },
      {
        DXW.StrictCharacterSet.chsShiftJIS,
        "shift_jis"
      },
      {
        DXW.StrictCharacterSet.chsHangeul,
        "ks_c-5601-1987"
      },
      {
        DXW.StrictCharacterSet.chsJohab,
        "ks_c-5601-1992"
      },
      {
        DXW.StrictCharacterSet.chsGB2312,
        "gbk"
      },
      {
        DXW.StrictCharacterSet.chsChinese5,
        "big5"
      },
      {
        DXW.StrictCharacterSet.chsGreek,
        "windows-1253"
      },
      {
        DXW.StrictCharacterSet.chsTurkish,
        "iso-8859-9"
      },
      {
        DXW.StrictCharacterSet.chsVietnamese,
        "windows-1258"
      },
      {
        DXW.StrictCharacterSet.chsHebrew,
        "windows-1255"
      },
      {
        DXW.StrictCharacterSet.chsArabic,
        "windows-1256"
      },
      {
        DXW.StrictCharacterSet.chsBaltic,
        "windows-1257"
      },
      {
        DXW.StrictCharacterSet.chsRussian,
        "windows-1251"
      },
      {
        DXW.StrictCharacterSet.chsThai,
        "windows-874"
      },
      {
        DXW.StrictCharacterSet.chsEastEurope,
        "windows-1250"
      },
    };

  private static readonly BiDiDictionary<DXW.StrictCharacterSet, byte> characterSetsCode =
    new BiDiDictionary<DXW.StrictCharacterSet, byte>()
    {
      {
        DXW.StrictCharacterSet.chsAnsi,
        0x00
      },
      {
        DXW.StrictCharacterSet.chsMacFfn,
        0x4D
      },
      {
        DXW.StrictCharacterSet.chsShiftJIS,
        0x80
      },
      {
        DXW.StrictCharacterSet.chsHangeul,
        0x81
      },
      {
        DXW.StrictCharacterSet.chsJohab,
        0x82
      },
      {
        DXW.StrictCharacterSet.chsGB2312,
        0x86
      },
      {
        DXW.StrictCharacterSet.chsChinese5,
        0x05
      },
      {
        DXW.StrictCharacterSet.chsGreek,
        0xA1
      },
      {
        DXW.StrictCharacterSet.chsTurkish,
        0xA2
      },
      {
        DXW.StrictCharacterSet.chsVietnamese,
        0xA3
      },
      {
        DXW.StrictCharacterSet.chsHebrew,
        0xB1
      },
      {
        DXW.StrictCharacterSet.chsArabic,
        0xB2
      },
      {
        DXW.StrictCharacterSet.chsBaltic,
        0xBA
      },
      {
        DXW.StrictCharacterSet.chsRussian,
        0xCC
      },
      {
        DXW.StrictCharacterSet.chsThai,
        0xDE
      },
      {
        DXW.StrictCharacterSet.chsEastEurope,
        0xEE
      },
    };
}