namespace DocumentModel.Drawings;
/// <summary>
///   Represents a duotone effect, allowing colorization using two colors specified in various color models.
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
[OpenXmlType(typeof(DXD.Duotone))]
[DataContract]
[XmlRoot("Duotone", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(Blip))]
[ChildOf(typeof(EffectContainer))]
[ChildOf(typeof(EffectContainerType))]
[ChildOf(typeof(EffectDag))]
[ChildOf(typeof(DM.WebExtensions.Snapshot))]
public partial class Duotone : Effect<DXD.Duotone>
{
  /// <summary>
  /// First color used in the duotone effect, mapped to the zero-intensity/the darkest areas of the source image.
  /// </summary>
  [DataMember]
  [XmlIgnore]
  [JsonIgnore]
  [OpenXmlLoadData(nameof(IColorHolder.LoadColorFromOpenXml))]
  [OpenXmlUpdateData(nameof(IColorHolder.UpdateColorInOpenXml))]
  public ColorType? Shadows
  {
    get => GetProperty(ref _Shadows);
    set => SetProperty(ref _Shadows, value);
  }
  private ColorType? _Shadows;

  /// <summary>
  /// Second color used in the duotone effect, mapped to the maximum-intensity/the brightest areas of the source image.
  /// </summary>
  [DataMember]
  [XmlIgnore]
  [JsonIgnore]
  [OpenXmlLoadData(nameof(IColorHolder.LoadColorFromOpenXml))]
  [OpenXmlUpdateData(nameof(IColorHolder.UpdateColorInOpenXml))]
  public ColorType? Highlights
  {
    get => GetProperty(ref _Highlights);
    set => SetProperty(ref _Highlights, value);
  }
  private ColorType? _Highlights;
}
