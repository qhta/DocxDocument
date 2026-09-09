namespace DocumentModel.Drawings;
/// <summary>
///   Represents a directed acyclic graph (DAG) structure for organizing and applying visual effects in DrawingML.
/// </summary>
/// <remarks>
///   <para>
///   The <b>EffectDag</b> models a complex effect composition system where multiple effects and effect containers
///   are connected in a directed acyclic graph. This allows for advanced layering, dependency management, and non-linear
///   effect application to shapes, images, and other graphical elements.
///   </para>
///   <para>
///   Unlike simple sequential effect lists, an effect DAG enables effects to be reused, shared, and composed in flexible
///   topologies, supporting scenarios such as:
///   <list type="bullet">
///     <item><description>Layering effects with dependencies</description></item>
///     <item><description>Branching effect chains</description></item>
///     <item><description>Combining multiple effect containers and primitives</description></item>
///     <item><description>Efficient effect reuse and inheritance</description></item>
///   </list>
///   </para>
///   <para>
///   The DAG structure is especially useful for rendering engines that optimize effect processing and for documents
///   requiring sophisticated visual treatments.
///   </para>
/// </remarks>
[OpenXmlType(typeof(DXD.EffectDag))]
[DataContract]
[XmlRoot("EffectDag", Namespace = "DocumentModel.Drawings")]
public partial class EffectDag : ModelElement<DXD.EffectDag>
{
 /// <summary>
 ///   Gets or sets a nested effect container node within the DAG.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.EffectContainer))]
 public EffectContainer? EffectContainer
 {
   get => GetElement<EffectContainer?, DXD.EffectContainer>(ref _EffectContainer, GetBackstageElement());
   set => SetProperty(ref _EffectContainer, value);
 }
 private EffectContainer? _EffectContainer;

 /// <summary>
 ///   Gets or sets a reference to a single effect node within the DAG.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.Effect))]
 public Effect? Effect
 {
   get => GetElement<Effect?, DXD.Effect>(ref _Effect, GetBackstageElement());
   set => SetProperty(ref _Effect, value);
 }
 private Effect? _Effect;

 /// <summary>
 ///   Gets or sets an effect node that applies a bi-level alpha threshold.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.AlphaBiLevel))]
 public AlphaBiLevel? AlphaBiLevel
 {
   get => GetElement<AlphaBiLevel?, DXD.AlphaBiLevel>(ref _AlphaBiLevel, GetBackstageElement());
   set => SetProperty(ref _AlphaBiLevel, value);
 }
 private AlphaBiLevel? _AlphaBiLevel;

 /// <summary>
 ///   Gets or sets a flag indicating whether alpha ceiling (maximum alpha) is applied.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.AlphaCeiling))]
 public bool? AlphaCeiling
 {
   get => GetElement<bool?, DXD.AlphaCeiling>(ref _AlphaCeiling, GetBackstageElement());
   set => SetProperty(ref _AlphaCeiling, value);
 }
 private bool? _AlphaCeiling;

 /// <summary>
 ///   Gets or sets a flag indicating whether alpha floor (minimum alpha) is applied.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.AlphaFloor))]
 public bool? AlphaFloor
 {
   get => GetElement<bool?, DXD.AlphaFloor>(ref _AlphaFloor, GetBackstageElement());
   set => SetProperty(ref _AlphaFloor, value);
 }
 private bool? _AlphaFloor;

 /// <summary>
 ///   Gets or sets an effect node that inverts the alpha channel.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.AlphaInverse))]
 public AlphaInverse? AlphaInverse
 {
   get => GetElement<AlphaInverse?, DXD.AlphaInverse>(ref _AlphaInverse, GetBackstageElement());
   set => SetProperty(ref _AlphaInverse, value);
 }
 private AlphaInverse? _AlphaInverse;

 /// <summary>
 ///   Gets or sets an effect node that modulates alpha based on another effect.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.AlphaModulationEffect))]
 public AlphaModulationEffect? AlphaModulationEffect
 {
   get => GetElement<AlphaModulationEffect?, DXD.AlphaModulationEffect>(ref _AlphaModulationEffect, GetBackstageElement());
   set => SetProperty(ref _AlphaModulationEffect, value);
 }
 private AlphaModulationEffect? _AlphaModulationEffect;

 /// <summary>
 ///   Gets or sets an effect node that applies a fixed alpha modulation.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.AlphaModulationFixed))]
 public AlphaModulationFixed? AlphaModulationFixed
 {
   get => GetElement<AlphaModulationFixed?, DXD.AlphaModulationFixed>(ref _AlphaModulationFixed, GetBackstageElement());
   set => SetProperty(ref _AlphaModulationFixed, value);
 }
 private AlphaModulationFixed? _AlphaModulationFixed;

 /// <summary>
 ///   Gets or sets an effect node that expands the alpha channel outward.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.AlphaOutset))]
 public AlphaOutset? AlphaOutset
 {
   get => GetElement<AlphaOutset?, DXD.AlphaOutset>(ref _AlphaOutset, GetBackstageElement());
   set => SetProperty(ref _AlphaOutset, value);
 }
 private AlphaOutset? _AlphaOutset;

 /// <summary>
 ///   Gets or sets an effect node that replaces the alpha channel.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.AlphaReplace))]
 public AlphaReplace? AlphaReplace
 {
   get => GetElement<AlphaReplace?, DXD.AlphaReplace>(ref _AlphaReplace, GetBackstageElement());
   set => SetProperty(ref _AlphaReplace, value);
 }
 private AlphaReplace? _AlphaReplace;

 /// <summary>
 ///   Gets or sets an effect node that applies a bi-level threshold to color channels.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.BiLevel))]
 public BiLevel? BiLevel
 {
   get => GetElement<BiLevel?, DXD.BiLevel>(ref _BiLevel, GetBackstageElement());
   set => SetProperty(ref _BiLevel, value);
 }
 private BiLevel? _BiLevel;

 /// <summary>
 ///   Gets or sets a blend effect node that combines multiple visual elements.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.Blend))]
 public Blend? Blend
 {
   get => GetElement<Blend?, DXD.Blend>(ref _Blend, GetBackstageElement());
   set => SetProperty(ref _Blend, value);
 }
 private Blend? _Blend;

 /// <summary>
 ///   Gets or sets a blur effect node that softens the appearance of the object.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.Blur))]
 public Blur? Blur
 {
   get => GetElement<Blur?, DXD.Blur>(ref _Blur, GetBackstageElement());
   set => SetProperty(ref _Blur, value);
 }
 private Blur? _Blur;

 /// <summary>
 ///   Gets or sets an effect node that changes colors based on specified rules.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.ColorChange))]
 public ColorChange? ColorChange
 {
   get => GetElement<ColorChange?, DXD.ColorChange>(ref _ColorChange, GetBackstageElement());
   set => SetProperty(ref _ColorChange, value);
 }
 private ColorChange? _ColorChange;

 /// <summary>
 ///   Gets or sets an effect node that replaces one color with another.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.ColorReplacement))]
 public ColorReplacement? ColorReplacement
 {
   get => GetElement<ColorReplacement?, DXD.ColorReplacement>(ref _ColorReplacement, GetBackstageElement());
   set => SetProperty(ref _ColorReplacement, value);
 }
 private ColorReplacement? _ColorReplacement;

 /// <summary>
 ///   Gets or sets a duotone effect node that maps colors to two tones.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.Duotone))]
 public Duotone? Duotone
 {
   get => GetElement<Duotone?, DXD.Duotone>(ref _Duotone, GetBackstageElement());
   set => SetProperty(ref _Duotone, value);
 }
 private Duotone? _Duotone;

 /// <summary>
 ///   Gets or sets a fill effect node that applies a solid or gradient fill.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.Fill))]
 public Fill? Fill
 {
   get => GetElement<Fill?, DXD.Fill>(ref _Fill, GetBackstageElement());
   set => SetProperty(ref _Fill, value);
 }
 private Fill? _Fill;

 /// <summary>
 ///   Gets or sets a fill overlay effect node that layers a fill over the object.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.FillOverlay))]
 public FillOverlay? FillOverlay
 {
   get => GetElement<FillOverlay?, DXD.FillOverlay>(ref _FillOverlay, GetBackstageElement());
   set => SetProperty(ref _FillOverlay, value);
 }
 private FillOverlay? _FillOverlay;

 /// <summary>
 ///   Gets or sets a glow effect node that adds a colored halo around the object.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.Glow))]
 public Glow? Glow
 {
   get => GetElement<Glow?, DXD.Glow>(ref _Glow, GetBackstageElement());
   set => SetProperty(ref _Glow, value);
 }
 private Glow? _Glow;

 /// <summary>
 ///   Gets or sets a flag indicating whether the object is rendered in grayscale.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.Grayscale))]
 public Boolean? Grayscale
 {
   get => GetElement<Boolean?, DXD.Grayscale>(ref _Grayscale, GetBackstageElement());
   set => SetProperty(ref _Grayscale, value);
 }
 private Boolean? _Grayscale;

 /// <summary>
 ///   Gets or sets an HSL (Hue, Saturation, Luminance) color effect node.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.Hsl))]
 public Hsl? Hsl
 {
   get => GetElement<Hsl?, DXD.Hsl>(ref _Hsl, GetBackstageElement());
   set => SetProperty(ref _Hsl, value);
 }
 private Hsl? _Hsl;

 /// <summary>
 ///   Gets or sets an inner shadow effect node applied inside the object's edges.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.InnerShadow))]
 public InnerShadow? InnerShadow
 {
   get => GetElement<InnerShadow?, DXD.InnerShadow>(ref _InnerShadow, GetBackstageElement());
   set => SetProperty(ref _InnerShadow, value);
 }
 private InnerShadow? _InnerShadow;

 /// <summary>
 ///   Gets or sets a luminance effect node that adjusts brightness and contrast.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.LuminanceEffect))]
 public LuminanceEffect? LuminanceEffect
 {
   get => GetElement<LuminanceEffect?, DXD.LuminanceEffect>(ref _LuminanceEffect, GetBackstageElement());
   set => SetProperty(ref _LuminanceEffect, value);
 }
 private LuminanceEffect? _LuminanceEffect;

 /// <summary>
 ///   Gets or sets an outer shadow effect node applied outside the object's edges.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.OuterShadow))]
 public OuterShadow? OuterShadow
 {
   get => GetElement<OuterShadow?, DXD.OuterShadow>(ref _OuterShadow, GetBackstageElement());
   set => SetProperty(ref _OuterShadow, value);
 }
 private OuterShadow? _OuterShadow;

 /// <summary>
 ///   Gets or sets a preset shadow effect node using predefined shadow styles.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.PresetShadow))]
 public PresetShadow? PresetShadow
 {
   get => GetElement<PresetShadow?, DXD.PresetShadow>(ref _PresetShadow, GetBackstageElement());
   set => SetProperty(ref _PresetShadow, value);
 }
 private PresetShadow? _PresetShadow;

 /// <summary>
 ///   Gets or sets a reflection effect node that creates a mirrored image below the object.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.Reflection))]
 public Reflection? Reflection
 {
   get => GetElement<Reflection?, DXD.Reflection>(ref _Reflection, GetBackstageElement());
   set => SetProperty(ref _Reflection, value);
 }
 private Reflection? _Reflection;

 /// <summary>
 ///   Gets or sets a relative offset effect node that shifts the object or its effect.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.RelativeOffset))]
 public RelativeOffset? RelativeOffset
 {
   get => GetElement<RelativeOffset?, DXD.RelativeOffset>(ref _RelativeOffset, GetBackstageElement());
   set => SetProperty(ref _RelativeOffset, value);
 }
 private RelativeOffset? _RelativeOffset;

 /// <summary>
 ///   Gets or sets a soft edge effect node that feathers the object's edges.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.SoftEdge))]
 public SoftEdge? SoftEdge
 {
   get => GetElement<SoftEdge?, DXD.SoftEdge>(ref _SoftEdge, GetBackstageElement());
   set => SetProperty(ref _SoftEdge, value);
 }
 private SoftEdge? _SoftEdge;

 /// <summary>
 ///   Gets or sets a tint effect node that applies a color tint to the object.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.TintEffect))]
 public TintEffect? TintEffect
 {
   get => GetElement<TintEffect?, DXD.TintEffect>(ref _TintEffect, GetBackstageElement());
   set => SetProperty(ref _TintEffect, value);
 }
 private TintEffect? _TintEffect;

 /// <summary>
 ///   Gets or sets a transform effect node that applies geometric transformations.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.TransformEffect))]
 public TransformEffect? TransformEffect
 {
   get => GetElement<TransformEffect?, DXD.TransformEffect>(ref _TransformEffect, GetBackstageElement());
   set => SetProperty(ref _TransformEffect, value);
 }
 private TransformEffect? _TransformEffect;
}