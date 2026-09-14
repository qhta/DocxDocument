namespace DocumentModel.Drawings;
/// <summary>
///   Represents a collection of line style definitions.
/// </summary>
[OpenXmlType(typeof(DXD.LineStyleList))]
[DataContract]
[XmlRoot("LineStyleList", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(FormatScheme))]
public class LineStyleList : ElementCollection<LineProperties>
{
}