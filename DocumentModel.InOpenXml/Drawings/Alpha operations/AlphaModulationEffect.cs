namespace DocumentModel.Drawings;

/// <summary>
/// Represents an alpha modulation effect, which modulates the alpha channel of an image or shape using an effect container.
/// </summary>
[OpenXmlType(typeof(DXD.AlphaModulationEffect))]
[DataContract]
[XmlRoot("AlphaModulationEffect", Namespace = "DocumentModel.Drawings")]
public partial class AlphaModulationEffect : ModelElement<DXD.AlphaModulationEffect>
{
  /// <summary>
  /// Effect container that defines the parameters for alpha modulation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AlphaModulationEffect.EffectContainer))]
  public EffectContainer? EffectContainer
  {
    get => _EffectContainer ??= (EffectContainer?)GetProperty<EffectContainer?>(GetBackstageElement()?.EffectContainer);
    set => UpdateField(ref _EffectContainer, value, nameof(EffectContainer));
  }
  private EffectContainer? _EffectContainer;
}