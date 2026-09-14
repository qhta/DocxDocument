namespace DocumentModel.Drawings;
/// <summary>
///   Represents a glow effect that can be applied to a drawing object.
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
[OpenXmlType(typeof(DXD.Glow))]
[DataContract]
[XmlRoot("GlowEffect", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(EffectContainer))]
[ChildOf(typeof(EffectContainerType))]
[ChildOf(typeof(EffectDag))]
[ChildOf(typeof(EffectList))]
public partial class Glow : ModelElement<DXD.Glow>
{
  /// <summary>
  ///   Radius
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Glow.Radius))]
  public Int64? Radius
  {
    get => GetProperty<Int64>(ref _Radius, GetBackstageObject()?.Radius);
    set => SetProperty(ref _Radius, value);
  }
  private Int64? _Radius;

  /// <summary>
  ///   RGB Color Model - Percentage Variant.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Glow.RgbColorModelPercentage))]
  public ColorType? Color
  {
    get => GetProperty<ColorType>(ref _Color, GetBackstageObject()?.RgbColorModelPercentage);
    set => SetProperty(ref _Color, value);
  }
  private ColorType? _Color;
}
