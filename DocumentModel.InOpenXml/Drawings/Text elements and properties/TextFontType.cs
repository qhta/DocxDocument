namespace DocumentModel.Drawings;

/// <summary>
///   Represents font settings for text, including typeface, Panose classification, pitch family, and character set.
/// </summary>
[OpenXmlType(typeof(DXD.TextFontType))]
[DataContract]
[XmlRoot("TextFontType", Namespace = "DocumentModel.Drawings")]
public partial class TextFontType: ModelElement<DXD.TextFontType>
{
  /// <summary>
  ///   Name name for the font.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextFontType.Typeface))]
  [XmlAttribute("typeface")]
  public string? Typeface
  {
    get => GetStringProperty(ref _typeface, GetBackstageElement()?.Typeface);
    set => UpdateStringField(ref _typeface, value);
  }

  private string? _typeface;

  /// <summary>
  ///   Panose classification for the font.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextFontType.Panose))]
  public HexBinary? Panose
  {
    get => GetProperty<HexBinary>(ref _Panose, GetBackstageElement()?.Panose);
    set => UpdateField(ref _Panose, value);
  }

  private HexBinary? _Panose;

  /// <summary>
  ///   Pitch family value indicating similar font family.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextFontType.PitchFamily))]
  public HexByte? Pitch
  {
    get => GetValueProperty<HexByte>(ref _pitch, GetBackstageElement()?.PitchFamily);
    set => UpdateField(ref _pitch, value);
  }

  private HexByte? _pitch;

  /// <summary>
  ///   Character set value indicating similar character set.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextFontType.CharacterSet))]
  public HexByte? Charset
  {
    get => GetValueProperty<HexByte>(ref _charset, GetBackstageElement()?.CharacterSet);
    set => UpdateField(ref _charset, value);
  }

  private HexByte? _charset;
}