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
    get => _Preset ??= (PresetShadows?)GetProperty<PresetShadows?>(GetBackstageElement()?.Preset);
    set => UpdateField(ref _Preset, value, nameof(Preset));
  }

  private PresetShadows? _Preset;

  /// <summary>
  ///   Distance to offset the shadow from the object.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PresetShadow.Distance))]
  public Int64? Distance
  {
    get => _Distance ??= (Int64?)GetProperty<Int64?>(GetBackstageElement()?.Distance);
    set => UpdateField(ref _Distance, value, nameof(Distance));
  }

  private Int64? _Distance;

  /// <summary>
  ///   Direction angle of the shadow.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PresetShadow.Direction))]
  public Int32? Direction
  {
    get => _Direction ??= (Int32?)GetProperty<Int32?>(GetBackstageElement()?.Direction);
    set => UpdateField(ref _Direction, value, nameof(Direction));
  }

  private Int32? _Direction;

  /// <summary>
  ///   Shadow color specified using the RGB color model with percentage values.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PresetShadow.RgbColorModelPercentage))]
  public ColorType? Color
  {
    get => _Color ??= (ColorType?)GetProperty<ColorType?>(GetBackstageElement()?.RgbColorModelPercentage);
    set => UpdateField(ref _Color, value, nameof(Color));
  }

  private ColorType? _Color;
}