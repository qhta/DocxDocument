namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents an RGB color using hexadecimal notation with optional color transformations.
/// This is one of several color model variants used in Office Open XML DrawingML, 
/// allowing colors to be specified as hex RGB values (e.g., "FF0000" for red) 
/// with optional modifications like tint, shade, alpha transparency, and hue/saturation/luminance adjustments.
/// </summary>
[OpenXmlType(typeof(DXO10W.RgbColorModelHex))]
[DataContract]
[XmlRoot("RgbColorHex", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DMD.ChartDrawings.SolidColorFillProperties))]
[ChildOf(typeof(DMWD.ContourColor))]
[ChildOf(typeof(DMWD.ExtrusionColor))]
[ChildOf(typeof(DMWD.Glow))]
[ChildOf(typeof(DMWD.GradientStop))]
[ChildOf(typeof(DMWD.Shadow))]
[ChildOf(typeof(DMWD.SolidColorFillProperties))]
public partial class RgbColorHex : WordDrawingsColorBase<DXO10W.RgbColorModelHex>
{
  /// <summary>
  /// Base RGB color value in hexadecimal format.
  /// </summary>
  /// <remarks>
  /// This is the primary color value specified as a 24-bit RGB color (8 bits per channel).
  /// Common values include 0xFF0000 (red), 0x00FF00 (green), 0x0000FF (blue), 0x000000 (black), and 0xFFFFFF (white).
  /// </remarks>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.RgbColorModelHex.Val))]
  public HexColor? Value
  {
    get => GetProperty(ref _value, GetBackstageObject()?.Val);
    set => SetProperty(ref _value, value);
  }
  private HexColor? _value;
}