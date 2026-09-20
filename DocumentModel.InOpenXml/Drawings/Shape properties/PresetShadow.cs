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
    get => GetProperty(ref _Preset, GetBackstageObject()?.Preset);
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
    get => GetProperty(ref _Distance, GetBackstageObject()?.Distance);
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
    get => GetProperty(ref _Direction, GetBackstageObject()?.Direction);
    set => SetProperty(ref _Direction, value);
  }
  private Int32? _Direction;

  /// <summary>
  ///   Shadow color specified using the RGB color model with percentage values.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.PresetShadow.RgbColorModelPercentage))]
  [OpenXmlElement(typeof(DXD.HslColor))]
  [OpenXmlElement(typeof(DXD.PresetColor))]
  [OpenXmlElement(typeof(DXD.RgbColorModelHex))]
  [OpenXmlElement(typeof(DXD.RgbColorModelPercentage))]
  [OpenXmlElement(typeof(DXD.SchemeColor))]
  [OpenXmlElement(typeof(DXD.SystemColor))]
  public Color? Color
  {
    get => GetElement(ref _Color, GetBackstageObject(), 
      typeof(DXD.HslColor),
      typeof(DXD.PresetColor),
      typeof(DXD.RgbColorModelHex),
      typeof(DXD.RgbColorModelPercentage),
      typeof(DXD.SchemeColor),
      typeof(DXD.SystemColor));
    set => SetProperty(ref _Color, value);
  }
  private Color? _Color;
}

