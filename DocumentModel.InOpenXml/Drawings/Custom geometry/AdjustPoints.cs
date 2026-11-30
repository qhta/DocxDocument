namespace DocumentModel.Drawings;
/// <summary>
///   Represents a collection of adjustment points for 2D drawing commands.
/// </summary>
[OpenXmlElementCollection(typeof(DXD.Point))]
[DataContract]
[XmlRoot("AdjustPoints", Namespace = "DocumentModel.Drawings")]
public partial class AdjustPoints : ModelElementCollection<Point>
{
}