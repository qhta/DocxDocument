namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents a reference to a subdocument in a WordprocessingML document.
/// </summary>
[OpenXmlType(typeof(DXW.SubDocumentReference))]
[DataContract]
[XmlRoot("SubDocumentReference", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(BidirectionalEmbedding))]
[ChildOf(typeof(BidirectionalOverride))]
[ChildOf(typeof(Hyperlink))]
[ChildOf(typeof(Paragraph))]
[ChildOf(typeof(SimpleField))]
public partial class SubDocumentReference : RelationshipType<DXW.SubDocumentReference>, IChildItem<Paragraph>, ISdtRunContent, IBidirectionalContent
{
}