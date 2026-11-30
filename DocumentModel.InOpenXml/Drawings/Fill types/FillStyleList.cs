namespace DocumentModel.Drawings;
/// <summary>
///   This element defines a set of three fill styles that are used within a theme. 
///   The three fill styles are arranged in order from subtle to moderate to intense.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.BlipFill</description></item>
/// <item><description>DocumentModel.Drawings.GradientFill</description></item>
/// <item><description>DocumentModel.Drawings.GroupFill</description></item>
/// <item><description>DocumentModel.Drawings.NoFill</description></item>
/// <item><description>DocumentModel.Drawings.PatternFill</description></item>
/// <item><description>DocumentModel.Drawings.SolidFill</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.FillStyleList))]
[DataContract]
[XmlRoot("FillStyleList", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(FormatScheme))]
public partial class FillStyleList : ModelElement<DXD.FillStyleList>
{
}
