namespace DocumentModel.Wordprocessing;
/// <summary>
///   Represents a position that delimited the end of a page 
///   when this document was last saved by an application which paginates its content. 
/// </summary>
[OpenXmlType(typeof(DXW.LastRenderedPageBreak))]
[DataContract]
[XmlRoot("LastRenderedPageBreak", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DMM.Run))]
[ChildOf(typeof(Run))]
public partial class LastRenderedPageBreak : ModelElement<DXW.LastRenderedPageBreak>, IChildItem<Run>
{
}