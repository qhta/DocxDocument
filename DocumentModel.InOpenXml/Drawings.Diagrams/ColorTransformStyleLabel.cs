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
    get => _Name ??= GetStringProperty(GetBackstageElement()?.Name);
    set => UpdateStringField(ref _Name, value, nameof(Name));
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
    set => UpdateField(ref _FillColorList, value, nameof(FillColorList));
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
    set => UpdateField(ref _LineColorList, value, nameof(LineColorList));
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
    set => UpdateField(ref _EffectColorList, value, nameof(EffectColorList));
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
    set => UpdateField(ref _TextLineColorList, value, nameof(TextLineColorList));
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
    set => UpdateField(ref _TextFillColorList, value, nameof(TextFillColorList));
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
    set => UpdateField(ref _TextEffectColorList, value, nameof(TextEffectColorList));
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
    set => UpdateField(ref _ExtensionList, value, nameof(ExtensionList));
  }

  private IExtensionList? _ExtensionList;
}