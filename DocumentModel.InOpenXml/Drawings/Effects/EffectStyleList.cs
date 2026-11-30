namespace DocumentModel.Drawings;
/// <summary>
/// Represents a collection of effect styles, each defining a set of effects and 3D properties for drawing elements.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.EffectStyle</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.EffectStyleList))]
[DataContract]
[XmlRoot("EffectStyleList", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(FormatScheme))]
public partial class EffectStyleList : ModelElementCollection<EffectStyle, DXD.EffectStyleList, DXD.EffectStyle>
{
}
