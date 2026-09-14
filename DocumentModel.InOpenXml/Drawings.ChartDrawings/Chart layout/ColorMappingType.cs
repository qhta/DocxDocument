namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Represents the mapping between logical color roles and theme color scheme indices for a chart.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ExtensionList</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.ColorMappingType))]
[DataContract]
[XmlRoot("ColorMappingType", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(ChartSpace))]
public partial class ColorMappingType: ModelElement<DXO16DCD.ColorMappingType>
{
  /// <summary>
  /// Specifies the background1.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ColorMappingType.Background1))]
  public ColorSchemeIndex? Background1
  {
    get => GetProperty<ColorSchemeIndex>(ref _Background1, GetBackstageObject()?.Background1);
    set => SetProperty(ref _Background1, value);
  }
  private ColorSchemeIndex? _Background1;

  /// <summary>
  /// Specifies the text1.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ColorMappingType.Text1))]
  public ColorSchemeIndex? Text1
  {
    get => GetProperty<ColorSchemeIndex>(ref _Text1, GetBackstageObject()?.Text1);
    set => SetProperty(ref _Text1, value);
  }
  private ColorSchemeIndex? _Text1;

  /// <summary>
  /// Specifies the background2.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ColorMappingType.Background2))]
  public ColorSchemeIndex? Background2
  {
    get => GetProperty<ColorSchemeIndex>(ref _Background2, GetBackstageObject()?.Background2);
    set => SetProperty(ref _Background2, value);
  }
  private ColorSchemeIndex? _Background2;

  /// <summary>
  /// Specifies the text2.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ColorMappingType.Text2))]
  public ColorSchemeIndex? Text2
  {
    get => GetProperty<ColorSchemeIndex>(ref _Text2, GetBackstageObject()?.Text2);
    set => SetProperty(ref _Text2, value);
  }
  private ColorSchemeIndex? _Text2;

  /// <summary>
  /// Specifies the accent1.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ColorMappingType.Accent1))]
  public ColorSchemeIndex? Accent1
  {
    get => GetProperty<ColorSchemeIndex>(ref _Accent1, GetBackstageObject()?.Accent1);
    set => SetProperty(ref _Accent1, value);
  }
  private ColorSchemeIndex? _Accent1;

  /// <summary>
  /// Specifies the accent2.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ColorMappingType.Accent2))]
  public ColorSchemeIndex? Accent2
  {
    get => GetProperty<ColorSchemeIndex>(ref _Accent2, GetBackstageObject()?.Accent2);
    set => SetProperty(ref _Accent2, value);
  }
  private ColorSchemeIndex? _Accent2;

  /// <summary>
  /// Specifies the accent3.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ColorMappingType.Accent3))]
  public ColorSchemeIndex? Accent3
  {
    get => GetProperty<ColorSchemeIndex>(ref _Accent3, GetBackstageObject()?.Accent3);
    set => SetProperty(ref _Accent3, value);
  }
  private ColorSchemeIndex? _Accent3;

  /// <summary>
  /// Specifies the accent4.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ColorMappingType.Accent4))]
  public ColorSchemeIndex? Accent4
  {
    get => GetProperty<ColorSchemeIndex>(ref _Accent4, GetBackstageObject()?.Accent4);
    set => SetProperty(ref _Accent4, value);
  }
  private ColorSchemeIndex? _Accent4;

  /// <summary>
  /// Specifies the accent5.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ColorMappingType.Accent5))]
  public ColorSchemeIndex? Accent5
  {
    get => GetProperty<ColorSchemeIndex>(ref _Accent5, GetBackstageObject()?.Accent5);
    set => SetProperty(ref _Accent5, value);
  }
  private ColorSchemeIndex? _Accent5;

  /// <summary>
  /// Specifies the accent6.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ColorMappingType.Accent6))]
  public ColorSchemeIndex? Accent6
  {
    get => GetProperty<ColorSchemeIndex>(ref _Accent6, GetBackstageObject()?.Accent6);
    set => SetProperty(ref _Accent6, value);
  }
  private ColorSchemeIndex? _Accent6;

  /// <summary>
  /// Specifies the hyperlink.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ColorMappingType.Hyperlink))]
  public ColorSchemeIndex? Hyperlink
  {
    get => GetProperty<ColorSchemeIndex>(ref _Hyperlink, GetBackstageObject()?.Hyperlink);
    set => SetProperty(ref _Hyperlink, value);
  }
  private ColorSchemeIndex? _Hyperlink;

  /// <summary>
  /// Specifies the followed hyperlink.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ColorMappingType.FollowedHyperlink))]
  public ColorSchemeIndex? FollowedHyperlink
  {
    get => GetProperty<ColorSchemeIndex>(ref _FollowedHyperlink, GetBackstageObject()?.FollowedHyperlink);
    set => SetProperty(ref _FollowedHyperlink, value);
  }
  private ColorSchemeIndex? _FollowedHyperlink;

  /// <summary>
  /// Specifies the extension list.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ColorMappingType.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}
