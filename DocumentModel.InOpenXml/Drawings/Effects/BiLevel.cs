namespace DocumentModel.Drawings;

/// <summary>
/// Represents a bi-level effect, which applies a threshold to convert an image or shape to strictly two levels (e.g., black and white).
/// </summary>
[OpenXmlType(typeof(DXD.BiLevel))]
[DataContract]
[XmlRoot("BiLevel", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(Blip))]
[ChildOf(typeof(EffectContainer))]
[ChildOf(typeof(EffectContainerType))]
[ChildOf(typeof(EffectDag))]
[ChildOf(typeof(DM.WebExtensions.Snapshot))]
public partial class BiLevel: ModelElement<DXD.BiLevel>
{
  /// <summary>
  /// Threshold value used to determine the separation between the two levels.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.BiLevel.Threshold))]
  public Int32? Threshold
  {
    get => GetProperty<int>(ref _Threshold, GetBackstageObject()?.Threshold);
    set => SetProperty(ref _Threshold, value);
  }
  private Int32? _Threshold;
}