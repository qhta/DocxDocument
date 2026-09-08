namespace DocumentModel.Drawings;
/// <summary>
/// Represents a blend effect, allowing the combination of effects using a specified blend mode.
/// </summary>
[OpenXmlType(typeof(DXD.Blend))]
[DataContract]
[XmlRoot("Blend", Namespace = "DocumentModel.Drawings")]
public partial class Blend : ModelElement<DXD.Blend>
{
 /// <summary>
 /// Blend mode used to combine effects.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXD.Blend.BlendMode))]
 public BlendMode? BlendMode
 {
   get => GetProperty<BlendMode>(ref _BlendMode, GetBackstageElement()?.BlendMode);
   set => UpdateField(ref _BlendMode, value);
 }
 private BlendMode? _BlendMode;

 /// <summary>
 /// Effect container that is blended using the specified blend mode.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXD.Blend.EffectContainer))]
 public EffectContainer? EffectContainer
 {
   get => GetProperty<EffectContainer>(ref _EffectContainer, GetBackstageElement()?.EffectContainer);
   set => UpdateField(ref _EffectContainer, value);
 }
 private EffectContainer? _EffectContainer;
}