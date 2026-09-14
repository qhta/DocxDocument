namespace DocumentModel.Drawings;

/// <summary>
///   Represents a theme override, allowing customization of color, font, and format schemes for a document theme.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ColorScheme</description></item>
/// <item><description>DocumentModel.Drawings.FontScheme</description></item>
/// <item><description>DocumentModel.Drawings.FormatScheme</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.ThemeOverride))]
[DataContract]
[XmlRoot("ThemeOverride", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(GraphicData))]
public partial class ThemeOverride: ModelElement<DXD.ThemeOverride>
{
  /// <summary>
  ///   Color scheme used for the theme override.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ThemeOverride.ColorScheme))]
  public ColorScheme? ColorScheme
  {
    get => GetProperty<ColorScheme>(ref _ColorScheme, GetBackstageObject()?.ColorScheme);
    set => SetProperty(ref _ColorScheme, value);
  }
  private ColorScheme? _ColorScheme;

  /// <summary>
  ///   TextFormat scheme used for the theme override.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ThemeOverride.FontScheme))]
  public FontScheme? FontScheme
  {
    get => GetProperty<FontScheme>(ref _FontScheme, GetBackstageObject()?.FontScheme);
    set => SetProperty(ref _FontScheme, value);
  }
  private FontScheme? _FontScheme;

  /// <summary>
  ///   Format scheme used for the theme override.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ThemeOverride.FormatScheme))]
  public FormatScheme? FormatScheme
  {
    get => GetProperty<FormatScheme>(ref _FormatScheme, GetBackstageObject()?.FormatScheme);
    set => SetProperty(ref _FormatScheme, value);
  }
  private FormatScheme? _FormatScheme;
}
