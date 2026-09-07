namespace DocumentModel.Drawings;

/// <summary>
/// Represents an artistic photocopy effect, which simulates a photocopied appearance with adjustable transparency and detail.
/// </summary>
[OpenXmlType(typeof(DXO10D.ArtisticPhotocopy))]
[DataContract]
[XmlRoot("ArtisticPhotocopy", Namespace = "DocumentModel.Drawings")]
public partial class ArtisticPhotocopy: ArtisticEEffectWithTransparency<DXO10D.ArtisticPhotocopy>
{

  /// <summary>
  /// Detail level of the photocopy effect, influencing the sharpness and clarity of the simulated photocopy.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ArtisticPhotocopy.Detail))]
  public Int32? Detail
  {
    get => GetValueProperty<int>(ref _Detail, GetBackstageElement()?.Detail);
    set => UpdateField(ref _Detail, value);
  }

  private Int32? _Detail;
}