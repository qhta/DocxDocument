namespace DocumentModel.Drawings;
/// <summary>
/// Represents a container for various drawing effects that can be applied to graphical elements.
/// </summary>
[OpenXmlType(typeof(DXD.EffectList))]
[DataContract]
[XmlRoot("EffectList", Namespace = "DocumentModel.Drawings")]
public partial class EffectList : ModelElementCollection<Effect, DXD.EffectList, DXD.Effect>
{
 /// <summary>
 /// Blur effect applied to the element.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXD.EffectList.Blur))]
 public Blur? Blur
 {
   get => GetProperty(ref _Blur, GetBackstageElement()?.Blur);
   set => SetProperty(ref _Blur, value);
 }
 private Blur? _Blur;

 /// <summary>
 /// Fill overlay effect, which overlays a fill on the element.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXD.EffectList.FillOverlay))]
 public FillOverlay? FillOverlay
 {
   get => GetProperty(ref _FillOverlay, GetBackstageElement()?.FillOverlay);
   set => SetProperty(ref _FillOverlay, value);
 }
 private FillOverlay? _FillOverlay;

 /// <summary>
 /// Glow effect, which adds a glowing outline to the element.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXD.EffectList.Glow))]
 public Glow? Glow
 {
   get => GetProperty(ref _Glow, GetBackstageElement()?.Glow);
   set => SetProperty(ref _Glow, value);
 }
 private Glow? _Glow;

 /// <summary>
 /// Inner shadow effect, which adds a shadow inside the boundaries of the element.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXD.EffectList.InnerShadow))]
 public InnerShadow? InnerShadow
 {
   get => GetProperty(ref _InnerShadow, GetBackstageElement()?.InnerShadow);
   set => SetProperty(ref _InnerShadow, value);
 }
 private InnerShadow? _InnerShadow;

 /// <summary>
 /// Outer shadow effect, which adds a shadow outside the boundaries of the element.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXD.EffectList.OuterShadow))]
 public OuterShadow? OuterShadow
 {
   get => GetProperty(ref _OuterShadow, GetBackstageElement()?.OuterShadow);
   set => SetProperty(ref _OuterShadow, value);
 }
 private OuterShadow? _OuterShadow;

 /// <summary>
 /// Preset shadow effect, which applies a predefined shadow style to the element.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXD.EffectList.PresetShadow))]
 public PresetShadow? PresetShadow
 {
   get => GetProperty(ref _PresetShadow, GetBackstageElement()?.PresetShadow);
   set => SetProperty(ref _PresetShadow, value);
 }
 private PresetShadow? _PresetShadow;

 /// <summary>
 /// Reflection effect, which creates a mirrored reflection of the element.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXD.EffectList.Reflection))]
 public Reflection? Reflection
 {
   get => GetProperty(ref _Reflection, GetBackstageElement()?.Reflection);
   set => SetProperty(ref _Reflection, value);
 }
 private Reflection? _Reflection;

 /// <summary>
 /// Soft edge effect, which softens the edges of the element.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXD.EffectList.SoftEdge))]
 public SoftEdge? SoftEdge
 {
   get => GetProperty(ref _SoftEdge, GetBackstageElement()?.SoftEdge);
   set => SetProperty(ref _SoftEdge, value);
 }
 private SoftEdge? _SoftEdge;
}