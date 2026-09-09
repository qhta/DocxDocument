namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   GroupStyle Label.
/// </summary>
[OpenXmlType(typeof(DXDD.ColorTransformStyleLabel))]
[DataContract]
[XmlRoot("ColorTransformStyleLabel", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class ColorTransformStyleLabel: ModelElement<DXDD.ColorTransformStyleLabel>
{
  /// <summary>
  ///   Name
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.ColorTransformStyleLabel.Name))]
  public string? Name
  {
    get => GetProperty(ref _Name, GetBackstageElement()?.Name);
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
    get => GetProperty<FillColor>(ref _FillColorList, GetBackstageElement()?.FillColorList);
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
    get => GetProperty<LineColorList>(ref _LineColorList, GetBackstageElement()?.LineColorList);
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
    get => GetProperty<EffectColorList>(ref _EffectColorList, GetBackstageElement()?.EffectColorList);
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
    get => GetProperty<TextLineColorList>(ref _TextLineColorList, GetBackstageElement()?.TextLineColorList);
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
    get => GetProperty<TextFillColorList>(ref _TextFillColorList, GetBackstageElement()?.TextFillColorList);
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
    get => GetProperty<TextEffectColorList>(ref _TextEffectColorList, GetBackstageElement()?.TextEffectColorList);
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
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageElement()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}