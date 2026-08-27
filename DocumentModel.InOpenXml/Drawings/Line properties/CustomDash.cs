namespace DocumentModel.Drawings;
/// <summary>
///   Represents a custom dash pattern for lines, defined by a collection of dash stops.
/// </summary>
[OpenXmlType(typeof(DXD.CustomDash))]
[DataContract]
[XmlRoot("CustomDash", Namespace = "DocumentModel.Drawings")]
public class CustomDash : ModelElementCollection<DashStop, DXD.CustomDash, DXD.DashStop>
{
}