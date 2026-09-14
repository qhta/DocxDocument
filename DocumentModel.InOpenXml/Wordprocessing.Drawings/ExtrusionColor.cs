namespace DocumentModel.Wordprocessing.Drawings;

/// <summary>
/// Represents the color settings for the extrusion effect of a drawing element in a Wordprocessing document.
/// This class provides properties for specifying the extrusion color using either an RGB value or a scheme color, enabling flexible color customization for 3D effects.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.RgbColorHex</description></item>
/// <item><description>DocumentModel.Wordprocessing.SchemeColor</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO10W.ExtrusionColor))]
[DataContract]
[XmlRoot("ExtrusionColor", Namespace = "DocumentModel.Wordprocessing.Drawings")]
public partial class ExtrusionColor: ModelElement<DXO10W.ExtrusionColor>
{
  /// <summary>
  /// The RGB color value used for the extrusion, allowing precise color specification.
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
  /// The scheme color used for the extrusion, enabling the use of document-defined color schemes.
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
