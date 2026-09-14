namespace DocumentModel.Drawings;

/// <summary>
///   Represents a preset shadow effect, including type, distance, direction, and color options.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.HslColor</description></item>
/// <item><description>DocumentModel.Drawings.PresetColor</description></item>
/// <item><description>DocumentModel.Drawings.RgbColorModelHex</description></item>
/// <item><description>DocumentModel.Drawings.RgbColorModelPercentage</description></item>
/// <item><description>DocumentModel.Drawings.SchemeColor</description></item>
/// <item><description>DocumentModel.Drawings.SystemColor</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.PresetShadow))]
[DataContract]
[XmlRoot("PresetShadow", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(EffectContainer))]
[ChildOf(typeof(EffectContainerType))]
[ChildOf(typeof(EffectDag))]
[ChildOf(typeof(EffectList))]
public partial class PresetShadow: ModelElement<DXD.PresetShadow>
{
  /// <summary>
  ///   Preset shadow type.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PresetShadow.Preset))]
  public PresetShadows? Preset
  {
    get => GetProperty<PresetShadows>(ref _Preset, GetBackstageObject()?.Preset);
    set => SetProperty(ref _Preset, value);
  }
  private PresetShadows? _Preset;

  /// <summary>
  ///   Distance to offset the shadow from the object.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PresetShadow.Distance))]
  public Int64? Distance
  {
    get => GetProperty<Int64>(ref _Distance, GetBackstageObject()?.Distance);
    set => SetProperty(ref _Distance, value);
  }
  private Int64? _Distance;

  /// <summary>
  ///   Direction angle of the shadow.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PresetShadow.Direction))]
  public Int32? Direction
  {
    get => GetProperty<int>(ref _Direction, GetBackstageObject()?.Direction);
    set => SetProperty(ref _Direction, value);
  }
  private Int32? _Direction;

  /// <summary>
  ///   Shadow color specified using the RGB color model with percentage values.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PresetShadow.RgbColorModelPercentage))]
  public ColorType? Color
  {
    get => GetProperty<ColorType>(ref _Color, GetBackstageObject()?.RgbColorModelPercentage);
    set => SetProperty(ref _Color, value);
  }
  private ColorType? _Color;
}
