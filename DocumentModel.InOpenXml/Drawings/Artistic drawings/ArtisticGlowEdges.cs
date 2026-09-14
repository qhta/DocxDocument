namespace DocumentModel.Drawings;

/// <summary>
/// Represents an artistic glow edges effect, which simulates glowing edges with adjustable transparency and smoothness.
/// </summary>
[OpenXmlType(typeof(DXO10D.ArtisticGlowEdges))]
[DataContract]
[XmlRoot("ArtisticGlowEdges", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(ImageEffect))]
public partial class ArtisticGlowEdges: ModelElement<DXO10D.ArtisticGlowEdges>
{
  /// <summary>
  /// Transparency level of the glow edges effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ArtisticChalkSketch.Transparancy))]
  public Int32? Transparency
  {
    get => GetProperty(ref _Transparency, GetBackstageObject()?.Transparancy);
    set => SetProperty(ref _Transparency, value);
  }
  private Int32? _Transparency;

  /// <summary>
  /// Smoothness of the glow edges effect, influencing the softness of the glow.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ArtisticGlowEdges.Smoothness))]
  public Int32? Smoothness
  {
    get => GetProperty<int>(ref _Smoothness, GetBackstageObject()?.Smoothness);
    set => SetProperty(ref _Smoothness, value);
  }
  private Int32? _Smoothness;
}