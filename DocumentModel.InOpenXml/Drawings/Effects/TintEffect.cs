namespace DocumentModel.Drawings;
/// <summary>
///   Represents a tint effect, allowing adjustment of hue and amount for color modification.
/// </summary>
[OpenXmlType(typeof(DXD.TintEffect))]
[DataContract]
[XmlRoot("TintEffect", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(Blip))]
[ChildOf(typeof(EffectContainer))]
[ChildOf(typeof(EffectContainerType))]
[ChildOf(typeof(EffectDag))]
[ChildOf(typeof(DM.WebExtensions.Snapshot))]
public partial class TintEffect : ModelElement<DXD.TintEffect>
{
 /// <summary>
 ///   Hue adjustment value for the tint effect.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.TintEffect.Hue))]
 public Int32? Hue
 {
   get => GetProperty(ref _Hue, GetBackstageObject()?.Hue);
   set => SetProperty(ref _Hue, value);
 }
 private Int32? _Hue;

 /// <summary>
 ///   Amount of tint to apply.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.TintEffect.Amount))]
 public Int32? Amount
 {
   get => GetProperty(ref _Amount, GetBackstageObject()?.Amount);
   set => SetProperty(ref _Amount, value);
 }
 private Int32? _Amount;
}