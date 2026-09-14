namespace DocumentModel.Drawings.Diagrams;
/// <summary>
///   Fill Color List.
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
[OpenXmlType(typeof(DXDD.FillColorList))]
[DataContract]
[XmlRoot("FillColor", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(ColorTransformStyleLabel))]
public partial class FillColor : ColorsType<DXDD.FillColorList>
{
}
