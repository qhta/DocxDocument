namespace DocumentModel.Drawings;
/// <summary>
///   Gradient Stop List.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.GradientStop</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.GradientStopList))]
[DataContract]
[XmlRoot("GradientStopList", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(GradientFill))]
public partial class GradientStopList : ModelElementCollection<GradientStop, DXD.GradientStopList, DXD.GradientStop>
{
}
