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
    get => GetProperty<Percentage>(ref _Position, GetBackstageObject()?.Position);
    set => SetProperty(ref _Position, value);
  }
  private Percentage? _Position;

  /// <summary>
  ///   RGB Color Model - Percentage Variant.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GradientStop.RgbColorModelPercentage))]
  public ColorType? Color
  {
    get => GetProperty<ColorType>(ref _color, GetBackstageObject()?.RgbColorModelPercentage);
    set => SetProperty(ref _color, value);
  }
  private ColorType? _color;
}
