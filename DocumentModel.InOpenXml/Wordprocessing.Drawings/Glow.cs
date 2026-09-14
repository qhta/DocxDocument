using DocumentModel.Drawings;

namespace DocumentModel.Wordprocessing.Drawings;

/// <summary>
/// Represents the glow effect applied to a drawing element in a Wordprocessing document.
/// This class provides properties for configuring the glow radius and color, enabling visual emphasis and styling for graphical objects.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.RgbColorHex</description></item>
/// <item><description>DocumentModel.Wordprocessing.SchemeColor</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO10W.Glow))]
[DataContract]
[XmlRoot("Glow", Namespace = "DocumentModel.Wordprocessing.Drawings")]
[ChildOf(typeof(DMW.ParagraphMarkRunProperties))]
[ChildOf(typeof(DMW.PreviousParagraphMarkRunProperties))]
[ChildOf(typeof(DMW.PreviousRunProperties))]
[ChildOf(typeof(DMW.RunProperties))]
[ChildOf(typeof(DMW.TableStyleRunProperties))]
public partial class Glow: ModelElement<DXO10W.Glow>, IDrawingProperty
{
  /// <summary>
  /// The radius of the glow effect, specified in EMUs (English Metric Units), determining the size of the glow around the element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Glow.GlowRadius))]
  public Int64? GlowRadius
  {
    get => GetProperty<Int64>(ref _GlowRadius, GetBackstageObject()?.GlowRadius);
    set => SetProperty(ref _GlowRadius, value);
  }
  private Int64? _GlowRadius;

  /// <summary>
  /// The RGB color value for the glow effect, allowing precise color specification using hexadecimal notation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Glow.RgbColorModelHex))]
  public RgbColorHex? RgbColorModelHex
  {
    get => GetProperty<RgbColorHex>(ref _RgbColorModelHex, GetBackstageObject()?.RgbColorModelHex);
    set => SetProperty(ref _RgbColorModelHex, value);
  }
  private RgbColorHex? _RgbColorModelHex;

  /// <summary>
  /// The scheme color for the glow effect, enabling the use of document-defined color schemes for consistent styling.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Glow.SchemeColor))]
  public SchemeColor? SchemeColor
  {
    get => GetProperty<SchemeColor>(ref _SchemeColor, GetBackstageObject()?.SchemeColor);
    set => SetProperty(ref _SchemeColor, value);
  }
  private SchemeColor? _SchemeColor;
}
