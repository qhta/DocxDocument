namespace DocumentModel.Drawings;
/// <summary>
/// Represents a container for various drawing effects that can be applied to graphical elements.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.AlphaBiLevel</description></item>
/// <item><description>DocumentModel.Drawings.AlphaInverse</description></item>
/// <item><description>DocumentModel.Drawings.AlphaModulationEffect</description></item>
/// <item><description>DocumentModel.Drawings.AlphaModulationFixed</description></item>
/// <item><description>DocumentModel.Drawings.AlphaReplace</description></item>
/// <item><description>DocumentModel.Drawings.BiLevel</description></item>
/// <item><description>DocumentModel.Drawings.Blur</description></item>
/// <item><description>DocumentModel.Drawings.ColorChange</description></item>
/// <item><description>DocumentModel.Drawings.ColorReplacement</description></item>
/// <item><description>DocumentModel.Drawings.Duotone</description></item>
/// <item><description>DocumentModel.Drawings.FillOverlay</description></item>
/// <item><description>DocumentModel.Drawings.Grayscale</description></item>
/// <item><description>DocumentModel.Drawings.Hsl</description></item>
/// <item><description>DocumentModel.Drawings.LuminanceEffect</description></item>
/// <item><description>DocumentModel.Drawings.TintEffect</description></item>
/// </list>
/// </remarks>
[DataContract]
[XmlRoot("BlipEffects", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(DMD.Blip))]
public partial class BlipEffects : ModelElementCollection<Effect>
{
  /// <summary>
  /// Default constructor needed for serialization
  /// </summary>
  public BlipEffects(): base() { }

  /// <summary>
  /// Initializing constructor
  /// </summary>
  /// <param name="parentBlip"></param>
  /// <param name="blipElement"></param>
  public BlipEffects(DMD.Blip parentBlip, DXD.Blip blipElement) : base(parentBlip, blipElement) { }
}
