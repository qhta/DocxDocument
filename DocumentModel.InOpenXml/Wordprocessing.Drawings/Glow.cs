using DocumentModel.Drawings;

namespace DocumentModel.Wordprocessing.Drawings;

/// <summary>
/// Represents the glow effect applied to a drawing element in a Wordprocessing document.
/// This class provides properties for configuring the glow radius and color, enabling visual emphasis and styling for graphical objects.
/// </summary>
[OpenXmlType(typeof(DXO10W.Glow))]
[DataContract]
[XmlRoot("Glow", Namespace = "DocumentModel.Wordprocessing.Drawings")]
public partial class Glow: ModelElement<DXO10W.Glow>, IDrawingProperty
{
  /// <summary>
  /// The radius of the glow effect, specified in EMUs (English Metric Units), determining the size of the glow around the element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Glow.GlowRadius))]
  public Int64? GlowRadius
  {
    get => _GlowRadius ??= (Int64?)GetProperty<Int64?>(GetBackstageElement()?.GlowRadius);
    set => UpdateField(ref _GlowRadius, value, nameof(GlowRadius));
  }

  private Int64? _GlowRadius;

  /// <summary>
  /// The RGB color value for the glow effect, allowing precise color specification using hexadecimal notation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Glow.RgbColorModelHex))]
  public RgbColorHex? RgbColorModelHex
  {
    get => _RgbColorModelHex ??= (RgbColorHex?)GetProperty<RgbColorHex?>(GetBackstageElement()?.RgbColorModelHex);
    set => UpdateField(ref _RgbColorModelHex, value, nameof(RgbColorModelHex));
  }

  private RgbColorHex? _RgbColorModelHex;

  /// <summary>
  /// The scheme color for the glow effect, enabling the use of document-defined color schemes for consistent styling.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Glow.SchemeColor))]
  public SchemeColor? SchemeColor
  {
    get => _SchemeColor ??= (SchemeColor?)GetProperty<SchemeColor?>(GetBackstageElement()?.SchemeColor);
    set => UpdateField(ref _SchemeColor, value, nameof(SchemeColor));
  }

  private SchemeColor? _SchemeColor;
}