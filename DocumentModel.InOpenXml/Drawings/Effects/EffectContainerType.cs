namespace DocumentModel.Drawings;

/// <summary>
///   Represents metadata describing a container for visual effects in DrawingML.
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
[OpenXmlType(typeof(DXD.EffectContainerType))]
[DataContract]
[XmlRoot("EffectContainerType", Namespace = "DocumentModel.Drawings")]
public partial class EffectContainerType: ModelElement<DXD.EffectContainerType>
{
  /// <summary>
  ///   Type of the effect container, indicating how effects are grouped or applied.
  /// </summary>
  /// <remarks>
  ///   <para>
  ///   The <b>Type</b> property specifies the container's organizational role, such as grouping effects sequentially,
  ///   nesting them hierarchically, or defining special effect regions (e.g., outer, inner, background).
  ///   </para>
  ///   <para>
  ///   The value is typically an enumeration (EffectContainment) that may include options like:
  ///   <list type="bullet">
  ///     <item><description>Outer - effects applied outside the object</description></item>
  ///     <item><description>Inner - effects applied inside the object</description></item>
  ///     <item><description>Background - effects applied to the background</description></item>
  ///     <item><description>Group - a generic grouping of effects</description></item>
  ///   </list>
  ///   </para>
  /// </remarks>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.EffectContainerType.Type))]
  public EffectContainment? Type
  {
    get => GetProperty<EffectContainment>(ref _Type, GetBackstageObject()?.Type);
    set => SetProperty(ref _Type, value);
  }
  private EffectContainment? _Type;

  /// <summary>
  ///   Name of the effect container for identification or documentation purposes.
  /// </summary>
  /// <remarks>
  ///   <para>
  ///   The Name of the property provides a human-readable identifier for the effect container, which can be used
  ///   for referencing, documentation, or semantic grouping of effects. Names help distinguish between different
  ///   effect containers within a document or drawing context.
  ///   </para>
  ///   <para>
  ///   Example names include:
  ///   <list type="bullet">
  ///     <item><description>"OuterShadowEffects"</description></item>
  ///     <item><description>"GlowAndReflection"</description></item>
  ///     <item><description>"BackgroundEffects"</description></item>
  ///   </list>
  ///   </para>
  /// </remarks>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.EffectContainerType.Name))]
  public string? Name
  {
    get => GetProperty(ref _Name, GetBackstageObject()?.Name);
    set => SetProperty(ref _Name, value);
  }
  private string? _Name;
}
