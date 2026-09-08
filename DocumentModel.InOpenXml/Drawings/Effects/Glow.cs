namespace DocumentModel.Drawings;
/// <summary>
///   Represents a glow effect that can be applied to a drawing object.
/// </summary>
[OpenXmlType(typeof(DXD.Glow))]
[DataContract]
[XmlRoot("GlowEffect", Namespace = "DocumentModel.Drawings")]
public partial class Glow : ModelElement<DXD.Glow>
{
  /// <summary>
  ///   Radius
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Glow.Radius))]
  public Int64? Radius
  {
    get => GetProperty<Int64>(ref _Radius, GetBackstageElement()?.Radius);
    set => UpdateField(ref _Radius, value);
  }
  private Int64? _Radius;

  /// <summary>
  ///   RGB Color Model - Percentage Variant.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Glow.RgbColorModelPercentage))]
  public ColorType? Color
  {
    get => GetProperty<ColorType>(ref _Color, GetBackstageElement()?.RgbColorModelPercentage);
    set => UpdateField(ref _Color, value);
  }
  private ColorType? _Color;
}