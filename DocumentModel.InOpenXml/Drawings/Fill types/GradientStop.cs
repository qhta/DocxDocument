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
    get => _Position ??= (Percentage?)GetProperty<Percentage?>(GetBackstageElement()?.Position);
    set => UpdateField(ref _Position, value, nameof(Position));
  }

  private Percentage? _Position;

  /// <summary>
  ///   RGB Color Model - Percentage Variant.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GradientStop.RgbColorModelPercentage))]
  public ColorType? Color
  {
    get => _color ??= (ColorType?)GetProperty<ColorType?>(GetBackstageElement()?.RgbColorModelPercentage);
    set => UpdateField(ref _color, value, nameof(Color));
  }

  private ColorType? _color;
}