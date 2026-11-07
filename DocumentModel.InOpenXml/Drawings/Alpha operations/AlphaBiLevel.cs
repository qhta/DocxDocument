namespace DocumentModel.Drawings;

/// <summary>
/// Represents an alpha bi-level effect, which applies a threshold to the alpha channel of an image or shape.
/// It affects only alpha (opacity) values, converting them to either fully opaque or fully transparent based on the specified threshold.
/// <list type="bullet">
/// <item><description>Below the threshold: If a pixel's opacity is lower than the threshold, its alpha is dropped to 0% (fully transparent).</description></item>
/// <item><description>At or above the threshold: If a pixel's opacity meets or exceeds the threshold, its alpha is pushed to 100% (fully opaque).</description></item>
/// </list>
/// </summary>
[OpenXmlType(typeof(DXD.AlphaBiLevel))]
[DataContract]
[XmlRoot("AlphaBiLevel", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(Blip))]
[ChildOf(typeof(EffectContainer))]
[ChildOf(typeof(EffectContainerType))]
[ChildOf(typeof(EffectDag))]
[ChildOf(typeof(DM.WebExtensions.Snapshot))]
public partial class AlphaBiLevel : Effect<DXD.AlphaBiLevel>
{
  /// <summary>
  /// Threshold value used to determine the bi-level separation of the alpha channel.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AlphaBiLevel.Threshold))]
  public Percentage? Threshold
  {
    get => GetProperty(ref _Threshold);
    set => SetProperty(ref _Threshold, value);
  }
  private Percentage? _Threshold;
}
