namespace DocumentModel.Drawings;
/// <summary>
/// Defines the color replacement effect for drawing elements.
/// When the rendering engine processes this effect, it discards the original color information of every pixel
/// inside the target shape or raster image and replaces it with the specified replacement color.
/// Alpha (opacity) values are completely unaffected. If a pixel in an icon or PNG image was 100% solid, it becomes 100% solid of the new color.
/// If it was 40% transparent, it remains 40% transparent but shifts to the new color. Fully transparent pixels stay completely invisible.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.HslColor</description></item>
/// <item><description>DocumentModel.Drawings.PresetColor</description></item>
/// <item><description>DocumentModel.Drawings.RgbColorModelHex</description></item>
/// <item><description>DocumentModel.Drawings.RgbColorModelPercentage</description></item>
/// <item><description>DocumentModel.Drawings.SchemeColor</description></item>
/// <item><description>DocumentModel.Drawings.SystemColor</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.ColorReplacement))]
[DataContract]
[XmlRoot("ColorReplacement", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(Blip))]
[ChildOf(typeof(EffectContainer))]
[ChildOf(typeof(EffectContainerType))]
[ChildOf(typeof(EffectDag))]
[ChildOf(typeof(DM.WebExtensions.Snapshot))]
public partial class ColorReplacement : Effect<DXD.ColorReplacement>
{

}
