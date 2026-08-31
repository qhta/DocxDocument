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
    get => _typeface ??= GetObjectProperty<string>(GetBackstageElement()?.Typeface);
    set => UpdateField(ref _typeface, value, nameof(Typeface));
  }

  private string? _typeface;

  /// <summary>
  ///   Panose classification for the font.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextFontType.Panose))]
  public HexBinary? Panose
  {
    get => _Panose ??= GetObjectProperty<HexBinary>(GetBackstageElement()?.Panose);
    set => UpdateField(ref _Panose, value, nameof(Panose));
  }

  private HexBinary? _Panose;

  /// <summary>
  ///   Pitch family value indicating similar font family.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextFontType.PitchFamily))]
  public HexByte? Pitch
  {
    get => _pitch ??= GetObjectProperty<HexByte>(GetBackstageElement()?.PitchFamily);
    set => UpdateField(ref _pitch, value, nameof(Pitch));
  }

  private HexByte? _pitch;

  /// <summary>
  ///   Character set value indicating similar character set.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TextFontType.CharacterSet))]
  public HexByte? Charset
  {
    get => _charset ??= GetObjectProperty<HexByte>(GetBackstageElement()?.CharacterSet);
    set => UpdateField(ref _charset, value, nameof(Charset));
  }

  private HexByte? _charset;
}