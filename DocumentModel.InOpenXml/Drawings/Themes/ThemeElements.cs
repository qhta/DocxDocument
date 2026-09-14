namespace DocumentModel.Drawings;

/// <summary>
///   Represents the main elements of a theme, including color scheme, font scheme, and format scheme.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ColorScheme</description></item>
/// <item><description>DocumentModel.Drawings.ExtensionList</description></item>
/// <item><description>DocumentModel.Drawings.FontScheme</description></item>
/// <item><description>DocumentModel.Drawings.FormatScheme</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.ThemeElements))]
[DataContract]
[XmlRoot("ThemeElements", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(Theme))]
public partial class ThemeElements: ModelElement<DXD.ThemeElements>
{
  ///// <summary>
  ///// Default constructor needed for XmlSerializer.
  ///// </summary>
  //public ThemeElements() { }

  ///// <summary>
  ///// Parent initializing constructor needed for CopyFrom operation.
  ///// </summary>
  ///// <param name="parent">The parent model element.</param>
  //public ThemeElements(ModelElement parent): base(parent) { }

  /// <summary>
  ///   Color scheme for the theme.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ThemeElements.ColorScheme))]
  public ColorScheme? ColorScheme
  {
    get => GetProperty<ColorScheme>(ref _ColorScheme, GetBackstageObject()?.ColorScheme);
    set => SetProperty(ref _ColorScheme, value);
  }
  private ColorScheme? _ColorScheme;

  /// <summary>
  ///   TextFormat scheme for the theme.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ThemeElements.FontScheme))]
  public FontScheme? FontScheme
  {
    get => GetProperty<FontScheme>(ref _FontScheme, GetBackstageObject()?.FontScheme);
    set => SetProperty(ref _FontScheme, value);
  }
  private FontScheme? _FontScheme;

  /// <summary>
  ///   Format scheme for the theme.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ThemeElements.FormatScheme))]
  public FormatScheme? FormatScheme
  {
    get => GetProperty<FormatScheme>(ref _FormatScheme, GetBackstageObject()?.FormatScheme);
    set => SetProperty(ref _FormatScheme, value);
  }
  private FormatScheme? _FormatScheme;

  /// <summary>
  /// List of extensions for the theme elements.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ThemeElements.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetProperty<ExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}
