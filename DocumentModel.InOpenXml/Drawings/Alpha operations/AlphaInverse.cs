namespace DocumentModel.Drawings;
/// <summary>
/// Represents an alpha inverse effect, which inverts the alpha channel values of an image, shape, or color by subtracting the current opacity percentage from 100%.
/// It can be used in two modes:
/// <list type="bullet">
/// <item><description>If a Color property is not specified, only the alpha channel changes. The underlying RGB or HSL color channels of the image or shape remain completely untouched.</description></item>
/// <item><description>If a Color property is specified, the effect replaces all base colors with that single constant color value and then applies the inverted alpha mask over it.</description></item>
/// </list>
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
[OpenXmlType(typeof(DXD.AlphaInverse))]
[DataContract]
[XmlRoot("AlphaInverse", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(Blip))]
[ChildOf(typeof(EffectContainer))]
[ChildOf(typeof(EffectContainerType))]
[ChildOf(typeof(EffectDag))]
[ChildOf(typeof(DM.WebExtensions.Snapshot))]
public partial class AlphaInverse : Effect<DXD.AlphaInverse>
{
  /// <summary>
  /// Color parameter that replaces all base colors.
  /// </summary>
  [DataMember]
  [XmlIgnore]
  [JsonIgnore]
  [OpenXmlLoadData(nameof(IColorHolder.LoadColorFromOpenXml))]
  [OpenXmlUpdateData(nameof(IColorHolder.UpdateColorInOpenXml))]
  public ColorType? Color
  {
    get => GetProperty(ref _Color);
    set => SetProperty(ref _Color, value);
  }
  private ColorType? _Color;
}
