namespace DocumentModel.Wordprocessing.Drawings;

/// <summary>
/// Represents the color settings for the contour of a drawing element in a Wordprocessing document.
/// This class provides properties for specifying the contour color using either an RGB value or a scheme color, enabling flexible color customization.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.RgbColorHex</description></item>
/// <item><description>DocumentModel.Wordprocessing.SchemeColor</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO10W.ContourColor))]
[DataContract]
[XmlRoot("ContourColor", Namespace = "DocumentModel.Wordprocessing.Drawings")]
public partial class ContourColor: ModelElement<DXO10W.ContourColor>
{
  /// <summary>
  /// The RGB color value used for the contour, allowing precise color specification.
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
  /// The scheme color used for the contour, enabling the use of document-defined color schemes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.ContourColor.SchemeColor))]
  public SchemeColor? SchemeColor
  {
    get => GetProperty<SchemeColor>(ref _SchemeColor, GetBackstageObject()?.SchemeColor);
    set => SetProperty(ref _SchemeColor, value);
  }
  private SchemeColor? _SchemeColor;
}
