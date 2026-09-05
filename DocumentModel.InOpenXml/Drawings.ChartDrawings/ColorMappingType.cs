namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Represents the mapping between logical color roles and theme color scheme indices for a chart.
/// </summary>
/// <remarks>
///   This class defines how chart colors are mapped to the
///   document's theme color scheme, ensuring visual consistency between the chart and the overall document design.
///   The color mapping establishes relationships between semantic color roles (such as backgrounds, text colors,
///   accent colors, and hyperlinks) and specific positions in the theme's color scheme. This enables charts to
///   automatically adapt their color palette when the document theme changes, maintaining design coherence without
///   manual color adjustments. The mapping includes primary and secondary background and text colors, six accent
///   colors for data series differentiation, and hyperlink colors for interactive elements. Each mapping property
///   references a <see cref = "ColorSchemeIndexKind"/> value that identifies a position in the theme color scheme.
///   This theme-based approach promotes consistent branding and design across documents while allowing flexibility
///   through theme customization. The color mapping is referenced by the <see cref = "ChartSpace"/> to apply
///   theme colors throughout the chart's visual elements.
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.ColorMappingType))]
[DataContract]
[XmlRoot("ColorMappingType", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class ColorMappingType: ModelElement<DXO16DCD.ColorMappingType>
{
  /// <summary>
  /// Specifies the background1.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ColorMappingType.Background1))]
  public ColorSchemeIndex? Background1
  {
    get => GetValueProperty<ColorSchemeIndex>(ref _Background1, GetBackstageElement()?.Background1);
    set => UpdateField(ref _Background1, value);
  }

  private ColorSchemeIndex? _Background1;

  /// <summary>
  /// Specifies the text1.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ColorMappingType.Text1))]
  public ColorSchemeIndex? Text1
  {
    get => GetValueProperty<ColorSchemeIndex>(ref _Text1, GetBackstageElement()?.Text1);
    set => UpdateField(ref _Text1, value);
  }

  private ColorSchemeIndex? _Text1;

  /// <summary>
  /// Specifies the background2.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ColorMappingType.Background2))]
  public ColorSchemeIndex? Background2
  {
    get => GetValueProperty<ColorSchemeIndex>(ref _Background2, GetBackstageElement()?.Background2);
    set => UpdateField(ref _Background2, value);
  }

  private ColorSchemeIndex? _Background2;

  /// <summary>
  /// Specifies the text2.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ColorMappingType.Text2))]
  public ColorSchemeIndex? Text2
  {
    get => GetValueProperty<ColorSchemeIndex>(ref _Text2, GetBackstageElement()?.Text2);
    set => UpdateField(ref _Text2, value);
  }

  private ColorSchemeIndex? _Text2;

  /// <summary>
  /// Specifies the accent1.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ColorMappingType.Accent1))]
  public ColorSchemeIndex? Accent1
  {
    get => GetValueProperty<ColorSchemeIndex>(ref _Accent1, GetBackstageElement()?.Accent1);
    set => UpdateField(ref _Accent1, value);
  }

  private ColorSchemeIndex? _Accent1;

  /// <summary>
  /// Specifies the accent2.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ColorMappingType.Accent2))]
  public ColorSchemeIndex? Accent2
  {
    get => GetValueProperty<ColorSchemeIndex>(ref _Accent2, GetBackstageElement()?.Accent2);
    set => UpdateField(ref _Accent2, value);
  }

  private ColorSchemeIndex? _Accent2;

  /// <summary>
  /// Specifies the accent3.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ColorMappingType.Accent3))]
  public ColorSchemeIndex? Accent3
  {
    get => GetValueProperty<ColorSchemeIndex>(ref _Accent3, GetBackstageElement()?.Accent3);
    set => UpdateField(ref _Accent3, value);
  }

  private ColorSchemeIndex? _Accent3;

  /// <summary>
  /// Specifies the accent4.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ColorMappingType.Accent4))]
  public ColorSchemeIndex? Accent4
  {
    get => GetValueProperty<ColorSchemeIndex>(ref _Accent4, GetBackstageElement()?.Accent4);
    set => UpdateField(ref _Accent4, value);
  }

  private ColorSchemeIndex? _Accent4;

  /// <summary>
  /// Specifies the accent5.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ColorMappingType.Accent5))]
  public ColorSchemeIndex? Accent5
  {
    get => GetValueProperty<ColorSchemeIndex>(ref _Accent5, GetBackstageElement()?.Accent5);
    set => UpdateField(ref _Accent5, value);
  }

  private ColorSchemeIndex? _Accent5;

  /// <summary>
  /// Specifies the accent6.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ColorMappingType.Accent6))]
  public ColorSchemeIndex? Accent6
  {
    get => GetValueProperty<ColorSchemeIndex>(ref _Accent6, GetBackstageElement()?.Accent6);
    set => UpdateField(ref _Accent6, value);
  }

  private ColorSchemeIndex? _Accent6;

  /// <summary>
  /// Specifies the hyperlink.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ColorMappingType.Hyperlink))]
  public ColorSchemeIndex? Hyperlink
  {
    get => GetValueProperty<ColorSchemeIndex>(ref _Hyperlink, GetBackstageElement()?.Hyperlink);
    set => UpdateField(ref _Hyperlink, value);
  }

  private ColorSchemeIndex? _Hyperlink;

  /// <summary>
  /// Specifies the followed hyperlink.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ColorMappingType.FollowedHyperlink))]
  public ColorSchemeIndex? FollowedHyperlink
  {
    get => GetValueProperty<ColorSchemeIndex>(ref _FollowedHyperlink, GetBackstageElement()?.FollowedHyperlink);
    set => UpdateField(ref _FollowedHyperlink, value);
  }

  private ColorSchemeIndex? _FollowedHyperlink;

  /// <summary>
  /// Specifies the extension list.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ColorMappingType.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageElement()?.ExtensionList);
    set => UpdateField(ref _ExtensionList, value);
  }

  private IExtensionList? _ExtensionList;
}