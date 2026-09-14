namespace DocumentModel.Drawings.ChartsStyle;
/// <summary>
///   EffectReference in ChartsStyle extends EffectReference in Drawings with StyleColor.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartsStyle.StyleColor</description></item>
/// <item><description>DocumentModel.Drawings.HslColor</description></item>
/// <item><description>DocumentModel.Drawings.PresetColor</description></item>
/// <item><description>DocumentModel.Drawings.RgbColorModelHex</description></item>
/// <item><description>DocumentModel.Drawings.RgbColorModelPercentage</description></item>
/// <item><description>DocumentModel.Drawings.SchemeColor</description></item>
/// <item><description>DocumentModel.Drawings.SystemColor</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO13DCS.EffectReference))]
[DataContract]
[XmlRoot("EffectReference", Namespace = "DocumentModel.Drawings.ChartsStyle")]
public partial class EffectReference : DocumentModel.Drawings.EffectReference
{
  /// <summary>
  /// The style color for the effect reference, which can be used to specify a color from the chart's style. 
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO13DCS.StyleColor))]
  public StyleColor? StyleColor
  {
    get => GetElement<StyleColor?, DXO13DCS.StyleColor>(ref _StyleColor, GetBackstageObject());
    set => SetProperty(ref _StyleColor, value);
  }
  private StyleColor? _StyleColor;
}
