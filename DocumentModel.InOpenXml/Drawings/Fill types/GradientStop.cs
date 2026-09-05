namespace DocumentModel.Drawings;

/// <summary>
///   Gradient stops.
/// </summary>
[OpenXmlType(typeof(DXD.GradientStop))]
[DataContract]
[XmlRoot("GradientStop", Namespace = "DocumentModel.Drawings")]
public partial class GradientStop: ModelElement<DXD.GradientStop>
{
  /// <summary>
  ///   Position
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GradientStop.Position))]
  public Percentage? Position
  {
    get => GetValueProperty<Percentage>(ref _Position, GetBackstageElement()?.Position);
    set => UpdateField(ref _Position, value);
  }

  private Percentage? _Position;

  /// <summary>
  ///   RGB Color Model - Percentage Variant.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GradientStop.RgbColorModelPercentage))]
  public ColorType? Color
  {
    get => GetProperty<ColorType>(ref _color, GetBackstageElement()?.RgbColorModelPercentage);
    set => UpdateField(ref _color, value);
  }

  private ColorType? _color;
}