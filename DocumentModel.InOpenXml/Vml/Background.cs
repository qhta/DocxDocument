namespace DocumentModel.Vml;

/// <summary>
///   Document Background.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Vml.Fill</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXV.Background))]
[DataContract]
[XmlRoot("Background", Namespace = "DocumentModel.Vml")]
[ChildOf(typeof(DMD.GraphicData))]
[ChildOf(typeof(DMW.DocumentBackground))]
public partial class Background: ModelElement<DXV.Background>
{
  /// <summary>
  ///   Unique Identifier
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Background.Id))]
  public string? Id
  {
    get => GetProperty(ref _Id, GetBackstageObject()?.Id);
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
    get => GetProperty<bool>(ref _Filled, GetBackstageObject()?.Filled);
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
    get => GetProperty<VmlColor>(ref _fillColor, GetBackstageObject()?.Fillcolor);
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
    get => GetProperty<BlackAndWhiteMode>(ref _BlackWhiteMode, GetBackstageObject()?.BlackWhiteMode);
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
    get => GetProperty<BlackAndWhiteMode>(ref _PureBlackWhiteMode, GetBackstageObject()?.PureBlackWhiteMode);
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
    get => GetProperty<BlackAndWhiteMode>(ref _NormalBlackWhiteMode, GetBackstageObject()?.NormalBlackWhiteMode);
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
    get => GetProperty<ScreenSize>(ref _TargetScreenSize, GetBackstageObject()?.TargetScreenSize);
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
    get => GetProperty<Fill>(ref _Fill, GetBackstageObject()?.Fill);
    set => SetProperty(ref _Fill, value);
  }
  private Fill? _Fill;
}
