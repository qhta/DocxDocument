namespace DocumentModel.Drawings;

/// <summary>
/// Represents an alpha bi-level effect, which applies a threshold to the alpha channel of an image or shape.
/// </summary>
[OpenXmlType(typeof(DXD.AlphaBiLevel))]
[DataContract]
[XmlRoot("AlphaBiLevel", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(Blip))]
[ChildOf(typeof(EffectContainer))]
[ChildOf(typeof(EffectContainerType))]
[ChildOf(typeof(EffectDag))]
[ChildOf(typeof(DM.WebExtensions.Snapshot))]
public partial class AlphaBiLevel : ModelElement<DXD.AlphaBiLevel>
{
  /// <summary>
  /// Threshold value used to determine the bi-level separation of the alpha channel.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AlphaBiLevel.Threshold))]
  public Int32? Threshold
  {
    get => GetProperty<int>(ref _Threshold, GetBackstageObject()?.Threshold);
    set => SetProperty(ref _Threshold, value);
  }
  private Int32? _Threshold;
}