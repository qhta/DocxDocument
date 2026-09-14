namespace DocumentModel.Drawings;

/// <summary>
/// Represents a reference to various color models and color types used in drawing effects.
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
[OpenXmlType(typeof(DXD.EffectReference))]
[DataContract]
[XmlRoot("EffectReference", Namespace = "DocumentModel.Drawings")]
public partial class EffectReference: ModelElement<DXD.EffectReference>
{
  /// <summary>
  /// RGB color model using percentage values.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.EffectReference.RgbColorModelPercentage))]
  public ColorType? Color
  {
    get => GetProperty<ColorType>(ref _Color, GetBackstageObject()?.RgbColorModelPercentage);
    set => SetProperty(ref _Color, value);
  }
  private ColorType? _Color;
}
