namespace DocumentModel.Drawings;

/// <summary>
///   Represents a pattern fill, including preset pattern type and foreground/background colors.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.BackgroundColor</description></item>
/// <item><description>DocumentModel.Drawings.ForegroundColor</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.PatternFill))]
[DataContract]
[XmlRoot("PatternFill", Namespace = "DocumentModel.Drawings")]
public partial class PatternFill: ModelElement<DXD.PatternFill>
{
  /// <summary>
  ///   Preset pattern type used for the fill.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PatternFill.Preset))]
  public PresetPattern? Preset
  {
    get => GetProperty<PresetPattern>(ref _Preset, GetBackstageObject()?.Preset);
    set => SetProperty(ref _Preset, value);
  }
  private PresetPattern? _Preset;

  /// <summary>
  ///   Foreground color of the pattern.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PatternFill.ForegroundColor))]
  public ForegroundColor? ForegroundColor
  {
    get => GetProperty<ForegroundColor>(ref _ForegroundColor, GetBackstageObject()?.ForegroundColor);
    set => SetProperty(ref _ForegroundColor, value);
  }
  private ForegroundColor? _ForegroundColor;

  /// <summary>
  ///   Background color of the pattern.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PatternFill.BackgroundColor))]
  public BackgroundColor? BackgroundColor
  {
    get => GetProperty<BackgroundColor>(ref _BackgroundColor, GetBackstageObject()?.BackgroundColor);
    set => SetProperty(ref _BackgroundColor, value);
  }
  private BackgroundColor? _BackgroundColor;
}
