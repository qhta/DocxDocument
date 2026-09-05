namespace DocumentModel.Drawings;

/// <summary>
///   Represents a preset shadow effect, including type, distance, direction, and color options.
/// </summary>
[OpenXmlType(typeof(DXD.PresetShadow))]
[DataContract]
[XmlRoot("PresetShadow", Namespace = "DocumentModel.Drawings")]
public partial class PresetShadow: ModelElement<DXD.PresetShadow>
{
  /// <summary>
  ///   Preset shadow type.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PresetShadow.Preset))]
  public PresetShadows? Preset
  {
    get => GetValueProperty<PresetShadows>(ref _Preset, GetBackstageElement()?.Preset);
    set => UpdateField(ref _Preset, value);
  }

  private PresetShadows? _Preset;

  /// <summary>
  ///   Distance to offset the shadow from the object.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PresetShadow.Distance))]
  public Int64? Distance
  {
    get => GetValueProperty<Int64>(ref _Distance, GetBackstageElement()?.Distance);
    set => UpdateField(ref _Distance, value);
  }

  private Int64? _Distance;

  /// <summary>
  ///   Direction angle of the shadow.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PresetShadow.Direction))]
  public Int32? Direction
  {
    get => GetValueProperty<int>(ref _Direction, GetBackstageElement()?.Direction);
    set => UpdateField(ref _Direction, value);
  }

  private Int32? _Direction;

  /// <summary>
  ///   Shadow color specified using the RGB color model with percentage values.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PresetShadow.RgbColorModelPercentage))]
  public ColorType? Color
  {
    get => GetProperty<ColorType>(ref _Color, GetBackstageElement()?.RgbColorModelPercentage);
    set => UpdateField(ref _Color, value);
  }

  private ColorType? _Color;
}