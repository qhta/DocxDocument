namespace DocumentModel.Wordprocessing.Drawings;

/// <summary>
/// Represents the color settings for the extrusion effect of a drawing element in a Wordprocessing document.
/// This class provides properties for specifying the extrusion color using either an RGB value or a scheme color, enabling flexible color customization for 3D effects.
/// </summary>
[OpenXmlType(typeof(DXO10W.ExtrusionColor))]
[DataContract]
[XmlRoot("ExtrusionColor", Namespace = "DocumentModel.Wordprocessing.Drawings")]
public partial class ExtrusionColor: ModelElement<DXO10W.ExtrusionColor>
{
  /// <summary>
  /// The RGB color value used for the extrusion, allowing precise color specification.
  /// </summary>
  public RgbColorHex? RgbColor { get => _RgbColor; set => UpdateField(ref _RgbColor, value, nameof(RgbColor)); }

  private RgbColorHex? _RgbColor;

  /// <summary>
  /// The scheme color used for the extrusion, enabling the use of document-defined color schemes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.ExtrusionColor.SchemeColor))]
  public SchemeColor? SchemeColor
  {
    get => _SchemeColor ??= (SchemeColor?)GetProperty<SchemeColor?>(GetBackstageElement()?.SchemeColor);
    set => UpdateField(ref _SchemeColor, value, nameof(SchemeColor));
  }

  private SchemeColor? _SchemeColor;
}