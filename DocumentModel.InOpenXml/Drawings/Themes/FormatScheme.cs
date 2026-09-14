namespace DocumentModel.Drawings;

/// <summary>
///   Represents a format scheme, including name and style lists for fills, lines, effects, and background fills.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.EffectStyleList</description></item>
/// <item><description>DocumentModel.Drawings.FillStyleList</description></item>
/// <item><description>DocumentModel.Drawings.LineStyleList</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.FormatScheme))]
[DataContract]
[XmlRoot("FormatScheme", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(ThemeElements))]
[ChildOf(typeof(ThemeOverride))]
public partial class FormatScheme: ModelElement<DXD.FormatScheme>
{
  /// <summary>
  ///   Name of the format scheme.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.FormatScheme.Name))]
  public string? Name
  {
    get => GetProperty(ref _Name, GetBackstageObject()?.Name);
    set => SetProperty(ref _Name, value);
  }
  private string? _Name;

  /// <summary>
  ///   List of fill styles used in the format scheme.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.FormatScheme.FillStyleList))]
  public FillStyleList? FillStyleList
  {
    get => GetProperty<FillStyleList>(ref _FillStyleList, GetBackstageObject()?.FillStyleList);
    set => SetProperty(ref _FillStyleList, value);
  }
  private FillStyleList? _FillStyleList;

  /// <summary>
  ///   List of line styles used in the format scheme.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.FormatScheme.LineStyleList))]
  public LineStyleList? LineStyleList
  {
    get => GetProperty<LineStyleList>(ref _LineStyleList, GetBackstageObject()?.LineStyleList);
    set => SetProperty(ref _LineStyleList, value);
  }
  private LineStyleList? _LineStyleList;

  /// <summary>
  ///   List of effect styles used in the format scheme.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.FormatScheme.EffectStyleList))]
  public EffectStyleList? EffectStyleList
  {
    get => GetProperty<EffectStyleList>(ref _EffectStyleList, GetBackstageObject()?.EffectStyleList);
    set => SetProperty(ref _EffectStyleList, value);
  }
  private EffectStyleList? _EffectStyleList;

  /// <summary>
  ///   List of background fill styles used in the format scheme.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.FormatScheme.BackgroundFillStyleList))]
  public FillStyleList? BackgroundFillStyleList
  {
    get => GetProperty<FillStyleList>(ref _BackgroundFillStyleList, GetBackstageObject()?.BackgroundFillStyleList);
    set => SetProperty(ref _BackgroundFillStyleList, value);
  }
  private FillStyleList? _BackgroundFillStyleList;
}
