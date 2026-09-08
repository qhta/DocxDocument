namespace DocumentModel.Drawings;

/// <summary>
///   Fill Overlay Effect.
/// </summary>
[OpenXmlType(typeof(DXD.FillOverlay))]
[DataContract]
[XmlRoot("FillOverlay", Namespace = "DocumentModel.Drawings")]
public partial class FillOverlay: ModelElement<DXD.FillOverlay>
{
  /// <summary>
  ///   Blend
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.FillOverlay.Blend))]
  public BlendMode? Blend
  {
    get => GetProperty<BlendMode>(ref _Blend, GetBackstageElement()?.Blend);
    set => UpdateField(ref _Blend, value);
  }
  private BlendMode? _Blend;

  /// <summary>
  ///   NoFill.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Fill))]
  public Fill? Fill
  {
    get => GetElement<Fill?, DXD.Fill>(ref _Fill, GetBackstageElement());
    set => UpdateField(ref _Fill, value);
  }
  private Fill? _Fill;
}