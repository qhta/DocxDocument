namespace DocumentModel.Drawings;

/// <summary>
/// Represents an alpha modulation effect, which modulates the alpha channel of an image or shape using an effect container.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.EffectContainer</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.AlphaModulationEffect))]
[DataContract]
[XmlRoot("AlphaModulationEffect", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(Blip))]
[ChildOf(typeof(EffectContainer))]
[ChildOf(typeof(EffectContainerType))]
[ChildOf(typeof(EffectDag))]
[ChildOf(typeof(DM.WebExtensions.Snapshot))]
public partial class AlphaModulationEffect : ModelElement<DXD.AlphaModulationEffect>
{
  /// <summary>
  /// Effect container that defines the parameters for alpha modulation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.AlphaModulationEffect.EffectContainer))]
  public EffectContainer? EffectContainer
  {
    get => GetProperty<EffectContainer>(ref _EffectContainer, GetBackstageObject()?.EffectContainer);
    set => SetProperty(ref _EffectContainer, value);
  }
  private EffectContainer? _EffectContainer;
}
