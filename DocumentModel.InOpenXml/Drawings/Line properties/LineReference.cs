namespace DocumentModel.Drawings;
/// <summary>
///   Represents a reference to a line style, including style matrix index and color information in multiple color models.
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
[OpenXmlType(typeof(DXD.LineReference))]
[DataContract]
[XmlRoot("LineReference", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(DMD.ChartDrawing.Style))]
[ChildOf(typeof(DMD.Diagrams.Style))]
[ChildOf(typeof(DMDO.ShapeStyle))]
[ChildOf(typeof(DMD.Pictures.ShapeStyle))]
[ChildOf(typeof(ShapeStyle))]
[ChildOf(typeof(DMWD.ShapeStyle))]
public partial class LineReference : ModelElement<DXD.LineReference>
{
 /// <summary>
 ///   Index into the style matrix for the line style.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.StyleMatrixReferenceType.Index))]
 public int? StyleMatrixIndex
 {
   get => GetProperty(ref _StyleMatrixIndex, GetBackstageObject()?.Index);
   set => SetProperty(ref _StyleMatrixIndex, value);
 }
 private int? _StyleMatrixIndex;

 /// <summary>
 ///   Distance color specified using the RGB color model with percentage values.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.ColorType))]
 public ColorType? Color
 {
   get => GetElement<ColorType?, DXD.ColorType>(ref _Color, GetBackstageObject());
   set => SetProperty(ref _Color, value);
 }
 private ColorType? _Color;
}
