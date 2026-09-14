namespace DocumentModel.Wordprocessing.Drawings;

/// <summary>
/// Represents a single stop in a gradient fill for a drawing element in a Wordprocessing document.
/// This class provides properties for specifying the position and color of the gradient stop, enabling precise control over color transitions in gradient effects.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.RgbColorHex</description></item>
/// <item><description>DocumentModel.Wordprocessing.SchemeColor</description></item>
/// </list>
/// </remarks>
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
    get => GetProperty<int>(ref _StopPosition, GetBackstageObject()?.StopPosition);
    set => SetProperty(ref _StopPosition, value);
  }
  private Int32? _StopPosition;

  /// <summary>
  /// The RGB color value for the gradient stop, allowing precise color specification.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.RgbColorModelHex))]
  public RgbColorHex? RgbColor
  {
    get => GetElement<RgbColorHex?, DXD.RgbColorModelHex>(ref _RgbColor, GetBackstageObject());
    set => SetProperty(ref _RgbColor, value);
  }
  private RgbColorHex? _RgbColor;

  /// <summary>
  /// The scheme color for the gradient stop, enabling the use of document-defined color schemes.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.SchemeColor))]
  public SchemeColor? SchemeColor
  {
    get => GetProperty<SchemeColor>(ref _SchemeColor, GetBackstageObject()?.SchemeColor);
    set => SetProperty(ref _SchemeColor, value);
  }
  private SchemeColor? _SchemeColor;
}
