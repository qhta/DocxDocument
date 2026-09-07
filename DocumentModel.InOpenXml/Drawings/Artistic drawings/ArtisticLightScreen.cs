namespace DocumentModel.Drawings;

/// <summary>
/// Represents an artistic light screen effect, which simulates a grid-like light screen with adjustable transparency and grid size.
/// </summary>
[OpenXmlType(typeof(DXO10D.ArtisticLightScreen))]
[DataContract]
[XmlRoot("ArtisticLightScreen", Namespace = "DocumentModel.Drawings")]
public partial class ArtisticLightScreen: ArtisticEEffectWithTransparency<DXO10D.ArtisticLightScreen>
{

  /// <summary>
  /// Size of the grid in the light screen effect, influencing the pattern's appearance.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ArtisticLightScreen.GridSize))]
  public Int32? GridSize
  {
    get => GetValueProperty<int>(ref _GridSize, GetBackstageElement()?.GridSize);
    set => UpdateField(ref _GridSize, value);
  }

  private Int32? _GridSize;
}