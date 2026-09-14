namespace DocumentModel.Drawings;

/// <summary>
/// Represents an artistic cement effect, which simulates a cement texture with adjustable transparency and crack spacing.
/// </summary>
[OpenXmlType(typeof(DXO10D.ArtisticCement))]
[DataContract]
[XmlRoot("ArtisticCement", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(ImageEffect))]
public partial class ArtisticCement: ModelElement<DXO10D.ArtisticCement>
{
  /// <summary>
  /// Transparency level of the cement effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ArtisticCement.Transparancy))]
  public Int32? Transparency
  {
    get => GetProperty<int>(ref _Transparency, GetBackstageObject()?.Transparancy);
    set => SetProperty(ref _Transparency, value);
  }
  private Int32? _Transparency;

  /// <summary>
  /// Spacing between cracks in the cement effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ArtisticCement.CrackSpacing))]
  public Int32? CrackSpacing
  {
    get => GetProperty<int>(ref _CrackSpacing, GetBackstageObject()?.CrackSpacing);
    set => SetProperty(ref _CrackSpacing, value);
  }
  private Int32? _CrackSpacing;
}