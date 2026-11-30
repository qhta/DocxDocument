namespace DocumentModel.Drawings;
/// <summary>
///   Represents a custom dash pattern for lines, defined by a collection of dash stops.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.DashStop</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.CustomDash))]
[DataContract]
[XmlRoot("CustomDash", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(HiddenLineProperties))]
[ChildOf(typeof(Outline))]
public partial class CustomDash : ModelElementCollection<DashStop, DXD.CustomDash, DXD.DashStop>
{
}
