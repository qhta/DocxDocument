namespace DocumentModel.Drawings;

/// <summary>
///   Represents a foreground color, supporting multiple color models for fill formatting.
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
[OpenXmlType(typeof(DXD.ForegroundColor))]
[DataContract]
[XmlRoot("ForegroundColor", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(PatternFill))]
public partial class ForegroundColor : ModelElement<DXD.ForegroundColor>
{
  /// <summary>
  ///   Foreground color specified using a preset color.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ForegroundColor.PresetColor))]
  [OpenXmlElement(typeof(DXD.HslColor))]
  [OpenXmlElement(typeof(DXD.PresetColor))]
  [OpenXmlElement(typeof(DXD.RgbColorModelHex))]
  [OpenXmlElement(typeof(DXD.RgbColorModelPercentage))]
  [OpenXmlElement(typeof(DXD.SchemeColor))]
  [OpenXmlElement(typeof(DXD.SystemColor))]
  public Color? Color
  {
    get => GetProperty(ref _Color);
    set => SetProperty(ref _Color, value);
  }
  private Color? _Color;
}

