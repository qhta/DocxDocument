namespace DocumentModel.Drawings;
/// <summary>
///   Represents a directed acyclic graph (DAG) structure for organizing and applying visual effects in DrawingML.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.AlphaBiLevel</description></item>
/// <item><description>DocumentModel.Drawings.AlphaInverse</description></item>
/// <item><description>DocumentModel.Drawings.AlphaModulationEffect</description></item>
/// <item><description>DocumentModel.Drawings.AlphaModulationFixed</description></item>
/// <item><description>DocumentModel.Drawings.AlphaOutset</description></item>
/// <item><description>DocumentModel.Drawings.AlphaReplace</description></item>
/// <item><description>DocumentModel.Drawings.BiLevel</description></item>
/// <item><description>DocumentModel.Drawings.Blend</description></item>
/// <item><description>DocumentModel.Drawings.Blur</description></item>
/// <item><description>DocumentModel.Drawings.ColorChange</description></item>
/// <item><description>DocumentModel.Drawings.ColorReplacement</description></item>
/// <item><description>DocumentModel.Drawings.Duotone</description></item>
/// <item><description>DocumentModel.Drawings.Effect</description></item>
/// <item><description>DocumentModel.Drawings.EffectContainer</description></item>
/// <item><description>DocumentModel.Drawings.FillOverlay</description></item>
/// <item><description>DocumentModel.Drawings.Glow</description></item>
/// <item><description>DocumentModel.Drawings.Grayscale</description></item>
/// <item><description>DocumentModel.Drawings.Hsl</description></item>
/// <item><description>DocumentModel.Drawings.InnerShadow</description></item>
/// <item><description>DocumentModel.Drawings.LuminanceEffect</description></item>
/// <item><description>DocumentModel.Drawings.OuterShadow</description></item>
/// <item><description>DocumentModel.Drawings.PresetShadow</description></item>
/// <item><description>DocumentModel.Drawings.Reflection</description></item>
/// <item><description>DocumentModel.Drawings.RelativeOffset</description></item>
/// <item><description>DocumentModel.Drawings.SoftEdge</description></item>
/// <item><description>DocumentModel.Drawings.TintEffect</description></item>
/// <item><description>DocumentModel.Drawings.TransformEffect</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.EffectDag))]
[DataContract]
[XmlRoot("EffectDag", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(DMD.ChartDrawing.GroupShapeProperties))]
[ChildOf(typeof(DMD.ChartDrawing.ShapeProperties))]
[ChildOf(typeof(DMD.ChartDrawings.ShapeProperties))]
[ChildOf(typeof(DMD.Charts.ChartShapeProperties))]
[ChildOf(typeof(DMD.Charts.ShapeProperties))]
[ChildOf(typeof(DMD.ChartsStyle.ShapeProperties))]
[ChildOf(typeof(DMD.ChartsStyle.TextCharacterPropertiesType))]
[ChildOf(typeof(DefaultRunProperties))]
[ChildOf(typeof(DMD.Diagrams.Background))]
[ChildOf(typeof(DMD.Diagrams.ShapeProperties))]
[ChildOf(typeof(DMD.Diagrams.Whole))]
[ChildOf(typeof(EffectStyle))]
[ChildOf(typeof(EndParagraphRunProperties))]
[ChildOf(typeof(HiddenEffectsProperties))]
[ChildOf(typeof(DMDO.GroupShapeProperties))]
[ChildOf(typeof(DMDO.ShapeProperties))]
[ChildOf(typeof(DMD.Pictures.ShapeProperties))]
[ChildOf(typeof(RunProperties))]
[ChildOf(typeof(ShapeProperties))]
[ChildOf(typeof(TextCharacterPropertiesType))]
[ChildOf(typeof(DMWD.BackgroundFormatting))]
[ChildOf(typeof(DMWD.GroupShapeProperties))]
[ChildOf(typeof(DMWD.WholeFormatting))]
public partial class EffectDag : ModelElement<DXD.EffectDag>
{
 /// <summary>
 ///   Gets or sets a nested effect container node within the DAG.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.EffectContainer))]
 public EffectContainer? EffectContainer
 {
   get => GetElement(ref _EffectContainer, GetBackstageObject(), typeof(DXD.EffectContainer));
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
   get => GetElement(ref _Effect, GetBackstageObject(), typeof(DXD.Effect));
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
   get => GetElement(ref _AlphaBiLevel, GetBackstageObject(), typeof(DXD.AlphaBiLevel));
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
   get => GetElement(ref _AlphaCeiling, GetBackstageObject(), typeof(DXD.AlphaCeiling));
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
   get => GetElement(ref _AlphaFloor, GetBackstageObject(), typeof(DXD.AlphaFloor));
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
   get => GetElement(ref _AlphaInverse, GetBackstageObject(), typeof(DXD.AlphaInverse));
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
   get => GetElement(ref _AlphaModulationEffect, GetBackstageObject(), typeof(DXD.AlphaModulationEffect));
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
   get => GetElement(ref _AlphaModulationFixed, GetBackstageObject(), typeof(DXD.AlphaModulationFixed));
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
   get => GetElement(ref _AlphaOutset, GetBackstageObject(), typeof(DXD.AlphaOutset));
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
   get => GetElement(ref _AlphaReplace, GetBackstageObject(), typeof(DXD.AlphaReplace));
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
   get => GetElement(ref _BiLevel, GetBackstageObject(), typeof(DXD.BiLevel));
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
   get => GetElement(ref _Blend, GetBackstageObject(), typeof(DXD.Blend));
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
   get => GetElement(ref _Blur, GetBackstageObject(), typeof(DXD.Blur));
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
   get => GetElement(ref _ColorChange, GetBackstageObject(), typeof(DXD.ColorChange));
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
   get => GetElement(ref _ColorReplacement, GetBackstageObject(), typeof(DXD.ColorReplacement));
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
   get => GetElement(ref _Duotone, GetBackstageObject(), typeof(DXD.Duotone));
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
   get => GetElement(ref _Fill, GetBackstageObject(), typeof(DXD.Fill));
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
   get => GetElement(ref _FillOverlay, GetBackstageObject(), typeof(DXD.FillOverlay));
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
   get => GetElement(ref _Glow, GetBackstageObject(), typeof(DXD.Glow));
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
   get => GetElement(ref _Grayscale, GetBackstageObject(), typeof(DXD.Grayscale));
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
   get => GetElement(ref _Hsl, GetBackstageObject(), typeof(DXD.Hsl));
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
   get => GetElement(ref _InnerShadow, GetBackstageObject(), typeof(DXD.InnerShadow));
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
   get => GetElement(ref _LuminanceEffect, GetBackstageObject(), typeof(DXD.LuminanceEffect));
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
   get => GetElement(ref _OuterShadow, GetBackstageObject(), typeof(DXD.OuterShadow));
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
   get => GetElement(ref _PresetShadow, GetBackstageObject(), typeof(DXD.PresetShadow));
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
   get => GetElement(ref _Reflection, GetBackstageObject(), typeof(DXD.Reflection));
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
   get => GetElement(ref _RelativeOffset, GetBackstageObject(), typeof(DXD.RelativeOffset));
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
   get => GetElement(ref _SoftEdge, GetBackstageObject(), typeof(DXD.SoftEdge));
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
   get => GetElement(ref _TintEffect, GetBackstageObject(), typeof(DXD.TintEffect));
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
   get => GetElement(ref _TransformEffect, GetBackstageObject(), typeof(DXD.TransformEffect));
   set => SetProperty(ref _TransformEffect, value);
 }
 private TransformEffect? _TransformEffect;
}
