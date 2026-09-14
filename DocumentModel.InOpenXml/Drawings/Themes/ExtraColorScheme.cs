namespace DocumentModel.Drawings;

/// <summary>
///   Represents an extra color scheme, including a color scheme definition and an associated color map.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ColorMap</description></item>
/// <item><description>DocumentModel.Drawings.ColorScheme</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.ExtraColorScheme))]
[DataContract]
[XmlRoot("ExtraColorScheme", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(ExtraColorSchemeList))]
public partial class ExtraColorScheme: ModelElement<DXD.ExtraColorScheme>
{
  /// <summary>
  ///   Color scheme definition for the extra color scheme.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ExtraColorScheme.ColorScheme))]
  public ColorScheme? ColorScheme
  {
    get => GetProperty<ColorScheme>(ref _ColorScheme, GetBackstageObject()?.ColorScheme);
    set => SetProperty(ref _ColorScheme, value);
  }
  private ColorScheme? _ColorScheme;

  /// <summary>
  ///   Color map associated with the extra color scheme.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ExtraColorScheme.ColorMap))]
  public ColorMap? ColorMap
  {
    get => GetProperty<ColorMap>(ref _ColorMap, GetBackstageObject()?.ColorMap);
    set => SetProperty(ref _ColorMap, value);
  }
  private ColorMap? _ColorMap;
}
