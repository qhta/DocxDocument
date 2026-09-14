namespace DocumentModel.Drawings.Diagrams;
/// <summary>
///   Text Fill Color List.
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
[OpenXmlType(typeof(DXDD.TextFillColorList))]
[DataContract]
[XmlRoot("TextFillColorList", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(ColorTransformStyleLabel))]
public partial class TextFillColorList : ColorsType<DXDD.TextFillColorList>
{

}
