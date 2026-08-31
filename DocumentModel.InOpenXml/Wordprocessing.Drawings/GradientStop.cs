namespace DocumentModel.Wordprocessing.Drawings;

/// <summary>
/// Represents a single stop in a gradient fill for a drawing element in a Wordprocessing document.
/// This class provides properties for specifying the position and color of the gradient stop, enabling precise control over color transitions in gradient effects.
/// </summary>
[OpenXmlType(typeof(DXO10W.GradientStop))]
[DataContract]
[XmlRoot("GradientStop", Namespace = "DocumentModel.Wordprocessing.Drawings")]
public partial class GradientStop: ModelElement<DXO10W.GradientStop>
{
  /// <summary>
  /// The position of the gradient stop, specified as a percentage or value indicating where the color is applied along the gradient axis.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.GradientStop.StopPosition))]
  public Int32? StopPosition
  {
    get => _StopPosition ??= (Int32?)GetProperty<Int32?>(GetBackstageElement()?.StopPosition);
    set => UpdateField(ref _StopPosition, value, nameof(StopPosition));
  }

  private Int32? _StopPosition;

  /// <summary>
  /// The RGB color value for the gradient stop, allowing precise color specification.
  /// </summary>
  public RgbColorHex? RgbColor { get => _RgbColor; set => UpdateField(ref _RgbColor, value, nameof(RgbColor)); }

  private RgbColorHex? _RgbColor;

  /// <summary>
  /// The scheme color for the gradient stop, enabling the use of document-defined color schemes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.GradientStop.SchemeColor))]
  public SchemeColor? SchemeColor
  {
    get => _SchemeColor ??= (SchemeColor?)GetProperty<SchemeColor?>(GetBackstageElement()?.SchemeColor);
    set => UpdateField(ref _SchemeColor, value, nameof(SchemeColor));
  }

  private SchemeColor? _SchemeColor;
}