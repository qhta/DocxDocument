namespace DocumentModel.Drawings;
/// <summary>
///   Represents a collection of line style definitions.
/// </summary>
[OpenXmlType(typeof(DXD.LineStyleList))]
[DataContract]
[XmlRoot("LineStyleList", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(FormatScheme))]
public partial class LineStyleList : ElementCollection<Outline>
{
}