namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents a mechanism to override color assignments in a chart.
///   This class allows mapping specific theme colors (like Background1, Text1, Accents) to new color scheme indices.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ExtensionList</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.ColorMapOverride))]
[DataContract]
[XmlRoot("ColorMapOverride", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(ChartSpace))]
public partial class ColorMapOverride : ModelElement<DXDC.ColorMapOverride>
{
  /// <summary>
  ///   Override value for Background 1 color.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ColorMapOverride.Background1))]
  public ColorSchemeIndex? Background1
  {
    get => GetProperty(ref _Background1);
    set => SetProperty(ref _Background1, value);
  }
  private ColorSchemeIndex? _Background1;

  /// <summary>
  ///   Override value for Text 1 color.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ColorMapOverride.Text1))]
  public ColorSchemeIndex? Text1
  {
    get => GetProperty(ref _Text1);
    set => SetProperty(ref _Text1, value);
  }
  private ColorSchemeIndex? _Text1;

  /// <summary>
  ///   Override value for Background 2 color.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ColorMapOverride.Background2))]
  public ColorSchemeIndex? Background2
  {
    get => GetProperty(ref _Background2);
    set => SetProperty(ref _Background2, value);
  }
  private ColorSchemeIndex? _Background2;

  /// <summary>
  ///   Override value for Text 2 color.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ColorMapOverride.Text2))]
  public ColorSchemeIndex? Text2
  {
    get => GetProperty(ref _Text2);
    set => SetProperty(ref _Text2, value);
  }
  private ColorSchemeIndex? _Text2;

  /// <summary>
  ///   Override value for Accent 1 color.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ColorMapOverride.Accent1))]
  public ColorSchemeIndex? Accent1
  {
    get => GetProperty(ref _Accent1);
    set => SetProperty(ref _Accent1, value);
  }
  private ColorSchemeIndex? _Accent1;

  /// <summary>
  ///   Override value for Accent 2 color.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ColorMapOverride.Accent2))]
  public ColorSchemeIndex? Accent2
  {
    get => GetProperty(ref _Accent2);
    set => SetProperty(ref _Accent2, value);
  }
  private ColorSchemeIndex? _Accent2;

  /// <summary>
  ///   Override value for Accent 3 color.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ColorMapOverride.Accent3))]
  public ColorSchemeIndex? Accent3
  {
    get => GetProperty(ref _Accent3);
    set => SetProperty(ref _Accent3, value);
  }
  private ColorSchemeIndex? _Accent3;

  /// <summary>
  ///   Override value for Accent 4 color.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ColorMapOverride.Accent4))]
  public ColorSchemeIndex? Accent4
  {
    get => GetProperty(ref _Accent4);
    set => SetProperty(ref _Accent4, value);
  }
  private ColorSchemeIndex? _Accent4;

  /// <summary>
  ///   Override value for Accent 5 color.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ColorMapOverride.Accent5))]
  public ColorSchemeIndex? Accent5
  {
    get => GetProperty(ref _Accent5);
    set => SetProperty(ref _Accent5, value);
  }
  private ColorSchemeIndex? _Accent5;

  /// <summary>
  ///   Override value for Accent 6 color.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ColorMapOverride.Accent6))]
  public ColorSchemeIndex? Accent6
  {
    get => GetProperty(ref _Accent6);
    set => SetProperty(ref _Accent6, value);
  }
  private ColorSchemeIndex? _Accent6;

  /// <summary>
  ///   Override value for Hyperlink color.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ColorMapOverride.Hyperlink))]
  public ColorSchemeIndex? Hyperlink
  {
    get => GetProperty(ref _Hyperlink);
    set => SetProperty(ref _Hyperlink, value);
  }
  private ColorSchemeIndex? _Hyperlink;

  /// <summary>
  ///   Override value for Followed Hyperlink color.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ColorMapOverride.FollowedHyperlink))]
  public ColorSchemeIndex? FollowedHyperlink
  {
    get => GetProperty(ref _FollowedHyperlink);
    set => SetProperty(ref _FollowedHyperlink, value);
  }
  private ColorSchemeIndex? _FollowedHyperlink;

  /// <summary>
  ///   Collection of extension elements for additional color map customization.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ColorMapOverride.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty(ref _ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}
