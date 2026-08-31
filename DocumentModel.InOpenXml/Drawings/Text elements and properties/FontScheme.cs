namespace DocumentModel.Drawings;

/// <summary>
///   Represents a font scheme, including its name and definitions for major and minor fonts.
/// </summary>
[OpenXmlType(typeof(DXD.FontScheme))]
[DataContract]
[XmlRoot("FontScheme", Namespace = "DocumentModel.Drawings")]
public partial class FontScheme: ModelElement<DXD.FontScheme>, IExtendableElement
{
  /// <summary>
  ///   Name of the font scheme.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.FontScheme.Name))]
  [XmlAttribute("name")]
  public string? Name
  {
    get => _Name ??= (string?)GetProperty<string?>(GetBackstageElement()?.Name);
    set => UpdateField(ref _Name, value, nameof(Name));
  }

  private string? _Name;

  /// <summary>
  ///   Major font definition.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.FontScheme.MajorFont))]
  public MajorFont? MajorFont
  {
    get => _MajorFont ??= (MajorFont?)GetProperty<MajorFont?>(GetBackstageElement()?.MajorFont);
    set => UpdateField(ref _MajorFont, value, nameof(MajorFont));
  }

  private MajorFont? _MajorFont;

  /// <summary>
  ///   Minor font definition.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.FontScheme.MinorFont))]
  public MinorFont? MinorFont
  {
    get => _MinorFont ??= (MinorFont?)GetProperty<MinorFont?>(GetBackstageElement()?.MinorFont);
    set => UpdateField(ref _MinorFont, value, nameof(MinorFont));
  }

  private MinorFont? _MinorFont;

  /// <summary>
  /// List of extension properties for the font scheme, used for extensibility scenarios.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.FontScheme.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => _ExtensionList ??= (ExtensionList?)GetProperty<ExtensionList?>(GetBackstageElement()?.ExtensionList);
    set => UpdateField(ref _ExtensionList, value, nameof(ExtensionList));
  }

  private ExtensionList? _ExtensionList;
}