namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   GroupStyle Label.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Diagrams.EffectColorList</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.FillColor</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.LineColorList</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.TextEffectColorList</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.TextFillColorList</description></item>
/// <item><description>DocumentModel.Drawings.Diagrams.TextLineColorList</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDD.ColorTransformStyleLabel))]
[DataContract]
[XmlRoot("ColorTransformStyleLabel", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(ColorDefinition))]
public partial class ColorTransformStyleLabel: ModelElement<DXDD.ColorTransformStyleLabel>
{
  /// <summary>
  ///   Name
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ColorTransformStyleLabel.Name))]
  public string? Name
  {
    get => GetProperty(ref _Name, GetBackstageObject()?.Name);
    set => SetProperty(ref _Name, value);
  }
  private string? _Name;

  /// <summary>
  ///   Fill Color List.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ColorTransformStyleLabel.FillColorList))]
  public FillColor? FillColorList
  {
    get => GetProperty<FillColor>(ref _FillColorList, GetBackstageObject()?.FillColorList);
    set => SetProperty(ref _FillColorList, value);
  }
  private FillColor? _FillColorList;

  /// <summary>
  ///   Distance Color List.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ColorTransformStyleLabel.LineColorList))]
  public LineColorList? LineColorList
  {
    get => GetProperty<LineColorList>(ref _LineColorList, GetBackstageObject()?.LineColorList);
    set => SetProperty(ref _LineColorList, value);
  }
  private LineColorList? _LineColorList;

  /// <summary>
  ///   Effect Color List.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ColorTransformStyleLabel.EffectColorList))]
  public EffectColorList? EffectColorList
  {
    get => GetProperty<EffectColorList>(ref _EffectColorList, GetBackstageObject()?.EffectColorList);
    set => SetProperty(ref _EffectColorList, value);
  }
  private EffectColorList? _EffectColorList;

  /// <summary>
  ///   Text Distance Color List.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ColorTransformStyleLabel.TextLineColorList))]
  public TextLineColorList? TextLineColorList
  {
    get => GetProperty<TextLineColorList>(ref _TextLineColorList, GetBackstageObject()?.TextLineColorList);
    set => SetProperty(ref _TextLineColorList, value);
  }
  private TextLineColorList? _TextLineColorList;

  /// <summary>
  ///   Text Fill Color List.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ColorTransformStyleLabel.TextFillColorList))]
  public TextFillColorList? TextFillColorList
  {
    get => GetProperty<TextFillColorList>(ref _TextFillColorList, GetBackstageObject()?.TextFillColorList);
    set => SetProperty(ref _TextFillColorList, value);
  }
  private TextFillColorList? _TextFillColorList;

  /// <summary>
  ///   Text Effect Color List.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ColorTransformStyleLabel.TextEffectColorList))]
  public TextEffectColorList? TextEffectColorList
  {
    get => GetProperty<TextEffectColorList>(ref _TextEffectColorList, GetBackstageObject()?.TextEffectColorList);
    set => SetProperty(ref _TextEffectColorList, value);
  }
  private TextEffectColorList? _TextEffectColorList;

  /// <summary>
  ///   ExtensionList.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ColorTransformStyleLabel.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}
