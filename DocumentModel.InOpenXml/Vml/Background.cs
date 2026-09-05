namespace DocumentModel.Vml;

/// <summary>
///   Document Background.
/// </summary>
[OpenXmlType(typeof(DXV.Background))]
[DataContract]
[XmlRoot("Background", Namespace = "DocumentModel.Vml")]
public partial class Background: ModelElement<DXV.Background>
{
  /// <summary>
  ///   Unique Identifier
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Background.Id))]
  public string? Id
  {
    get => GetStringProperty(ref _Id, GetBackstageElement()?.Id);
    set => UpdateStringField(ref _Id, value);
  }

  private string? _Id;

  /// <summary>
  ///   Shape Fill Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Background.Filled))]
  public bool? Filled
  {
    get => GetValueProperty<bool>(ref _Filled, GetBackstageElement()?.Filled);
    set => UpdateField(ref _Filled, value);
  }

  private bool? _Filled;

  /// <summary>
  ///   Fill Color
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Background.Fillcolor))]
  public VmlColor? FillColor
  {
    get => GetProperty<VmlColor>(ref _fillColor, GetBackstageElement()?.Fillcolor);
    set => UpdateField(ref _fillColor, value);
  }

  private VmlColor? _fillColor;

  /// <summary>
  ///   Black-and-White Mode
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Background.BlackWhiteMode))]
  public BlackAndWhiteMode? BlackWhiteMode
  {
    get => GetValueProperty<BlackAndWhiteMode>(ref _BlackWhiteMode, GetBackstageElement()?.BlackWhiteMode);
    set => UpdateField(ref _BlackWhiteMode, value);
  }

  private BlackAndWhiteMode? _BlackWhiteMode;

  /// <summary>
  ///   Pure Black-and-White Mode
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Background.PureBlackWhiteMode))]
  public BlackAndWhiteMode? PureBlackWhiteMode
  {
    get => GetValueProperty<BlackAndWhiteMode>(ref _PureBlackWhiteMode, GetBackstageElement()?.PureBlackWhiteMode);
    set => UpdateField(ref _PureBlackWhiteMode, value);
  }

  private BlackAndWhiteMode? _PureBlackWhiteMode;

  /// <summary>
  ///   Normal Black-and-White Mode
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Background.NormalBlackWhiteMode))]
  public BlackAndWhiteMode? NormalBlackWhiteMode
  {
    get => GetValueProperty<BlackAndWhiteMode>(ref _NormalBlackWhiteMode, GetBackstageElement()?.NormalBlackWhiteMode);
    set => UpdateField(ref _NormalBlackWhiteMode, value);
  }

  private BlackAndWhiteMode? _NormalBlackWhiteMode;

  /// <summary>
  ///   Target Screen Size
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Background.TargetScreenSize))]
  public ScreenSize? TargetScreenSize
  {
    get => GetValueProperty<ScreenSize>(ref _TargetScreenSize, GetBackstageElement()?.TargetScreenSize);
    set => UpdateField(ref _TargetScreenSize, value);
  }

  private ScreenSize? _TargetScreenSize;

  /// <summary>
  ///   Fill.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Background.Fill))]
  public Fill? Fill
  {
    get => GetProperty<Fill>(ref _Fill, GetBackstageElement()?.Fill);
    set => UpdateField(ref _Fill, value);
  }

  private Fill? _Fill;
}