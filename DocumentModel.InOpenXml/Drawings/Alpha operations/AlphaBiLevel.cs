namespace DocumentModel.Drawings;

/// <summary>
/// Represents an alpha bi-level effect, which applies a threshold to the alpha channel of an image or shape.
/// </summary>
[OpenXmlType(typeof(DXD.AlphaBiLevel))]
[DataContract]
[XmlRoot("AlphaBiLevel", Namespace = "DocumentModel.Drawings")]
public partial class AlphaBiLevel : ModelElement<DXD.AlphaBiLevel>
{
  /// <summary>
  /// Threshold value used to determine the bi-level separation of the alpha channel.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AlphaBiLevel.Threshold))]
  public Int32? Threshold
  {
    get => _Threshold ??= (Int32?)GetProperty<Int32?>(GetBackstageElement()?.Threshold);
    set => UpdateField(ref _Threshold, value, nameof(Threshold));
  }

  private Int32? _Threshold;
}