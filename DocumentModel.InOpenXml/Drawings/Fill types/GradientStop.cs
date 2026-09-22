namespace DocumentModel.Drawings;

/// <summary>
///   Gradient stops.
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
[OpenXmlType(typeof(DXD.GradientStop))]
[DataContract]
[XmlRoot("GradientStop", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(GradientStopList))]
public partial class GradientStop: ModelElement<DXD.GradientStop>
{
  /// <summary>
  ///   Position
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GradientStop.Position))]
  public Percentage? Position
  {
    get => GetProperty(ref _Position);
    set => SetProperty(ref _Position, value);
  }
  private Percentage? _Position;

  /// <summary>
  ///   RGB Color Model - Percentage Variant.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GradientStop.RgbColorModelPercentage))]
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

