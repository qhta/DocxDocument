namespace DocumentModel.Drawings;

/// <summary>
///   Represents a font scheme, including its name and definitions for major and minor fonts.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ExtensionList</description></item>
/// <item><description>DocumentModel.Drawings.MajorFont</description></item>
/// <item><description>DocumentModel.Drawings.MinorFont</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.FontScheme))]
[DataContract]
[XmlRoot("FontScheme", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(ThemeElements))]
[ChildOf(typeof(ThemeOverride))]
public partial class FontScheme: ModelElement<DXD.FontScheme>
{
  /// <summary>
  ///   Name of the font scheme.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.FontScheme.Name))]
  [XmlAttribute("name")]
  public string? Name
  {
    get => GetProperty(ref _Name, GetBackstageObject()?.Name);
    set => SetProperty(ref _Name, value);
  }
  private string? _Name;

  /// <summary>
  ///   Major font definition.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.FontScheme.MajorFont))]
  public MajorFont? MajorFont
  {
    get => GetProperty<MajorFont>(ref _MajorFont, GetBackstageObject()?.MajorFont);
    set => SetProperty(ref _MajorFont, value);
  }
  private MajorFont? _MajorFont;

  /// <summary>
  ///   Minor font definition.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.FontScheme.MinorFont))]
  public MinorFont? MinorFont
  {
    get => GetProperty<MinorFont>(ref _MinorFont, GetBackstageObject()?.MinorFont);
    set => SetProperty(ref _MinorFont, value);
  }
  private MinorFont? _MinorFont;

  /// <summary>
  /// List of extension properties for the font scheme, used for extensibility scenarios.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.FontScheme.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetProperty<ExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}
