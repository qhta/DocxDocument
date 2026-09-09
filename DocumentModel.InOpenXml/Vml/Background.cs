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
    get => GetProperty(ref _Id, GetBackstageElement()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private string? _Id;

  /// <summary>
  ///   Shape Fill Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Background.Filled))]
  public bool? Filled
  {
    get => GetProperty<bool>(ref _Filled, GetBackstageElement()?.Filled);
    set => SetProperty(ref _Filled, value);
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
    set => SetProperty(ref _fillColor, value);
  }
  private VmlColor? _fillColor;

  /// <summary>
  ///   Black-and-White Mode
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Background.BlackWhiteMode))]
  public BlackAndWhiteMode? BlackWhiteMode
  {
    get => GetProperty<BlackAndWhiteMode>(ref _BlackWhiteMode, GetBackstageElement()?.BlackWhiteMode);
    set => SetProperty(ref _BlackWhiteMode, value);
  }
  private BlackAndWhiteMode? _BlackWhiteMode;

  /// <summary>
  ///   Pure Black-and-White Mode
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Background.PureBlackWhiteMode))]
  public BlackAndWhiteMode? PureBlackWhiteMode
  {
    get => GetProperty<BlackAndWhiteMode>(ref _PureBlackWhiteMode, GetBackstageElement()?.PureBlackWhiteMode);
    set => SetProperty(ref _PureBlackWhiteMode, value);
  }
  private BlackAndWhiteMode? _PureBlackWhiteMode;

  /// <summary>
  ///   Normal Black-and-White Mode
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Background.NormalBlackWhiteMode))]
  public BlackAndWhiteMode? NormalBlackWhiteMode
  {
    get => GetProperty<BlackAndWhiteMode>(ref _NormalBlackWhiteMode, GetBackstageElement()?.NormalBlackWhiteMode);
    set => SetProperty(ref _NormalBlackWhiteMode, value);
  }
  private BlackAndWhiteMode? _NormalBlackWhiteMode;

  /// <summary>
  ///   Target Screen Size
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Background.TargetScreenSize))]
  public ScreenSize? TargetScreenSize
  {
    get => GetProperty<ScreenSize>(ref _TargetScreenSize, GetBackstageElement()?.TargetScreenSize);
    set => SetProperty(ref _TargetScreenSize, value);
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
    set => SetProperty(ref _Fill, value);
  }
  private Fill? _Fill;
}