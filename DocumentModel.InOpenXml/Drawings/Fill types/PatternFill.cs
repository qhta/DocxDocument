namespace DocumentModel.Drawings;

/// <summary>
///   Represents a pattern fill, including preset pattern type and foreground/background colors.
/// </summary>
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
    get => GetValueProperty<PresetPattern>(ref _Preset, GetBackstageElement()?.Preset);
    set => UpdateField(ref _Preset, value);
  }

  private PresetPattern? _Preset;

  /// <summary>
  ///   Foreground color of the pattern.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PatternFill.ForegroundColor))]
  public ForegroundColor? ForegroundColor
  {
    get => GetProperty<ForegroundColor>(ref _ForegroundColor, GetBackstageElement()?.ForegroundColor);
    set => UpdateField(ref _ForegroundColor, value);
  }

  private ForegroundColor? _ForegroundColor;

  /// <summary>
  ///   Background color of the pattern.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PatternFill.BackgroundColor))]
  public BackgroundColor? BackgroundColor
  {
    get => GetProperty<BackgroundColor>(ref _BackgroundColor, GetBackstageElement()?.BackgroundColor);
    set => UpdateField(ref _BackgroundColor, value);
  }

  private BackgroundColor? _BackgroundColor;
}