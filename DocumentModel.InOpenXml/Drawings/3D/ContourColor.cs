namespace DocumentModel.Drawings;
/// <summary>
///   Represents the color used for the contour of a 3D object, supporting multiple color models.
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
[OpenXmlType(typeof(DXD.ContourColor))]
[DataContract]
[XmlRoot("ContourColor", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(DMD.Diagrams.Shape3D))]
[ChildOf(typeof(HiddenShape3D))]
[ChildOf(typeof(Shape3DType))]
public partial class ContourColor : ColorHolder<DXD.ContourColor>
{

}
