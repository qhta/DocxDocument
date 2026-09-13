namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents a reference to a subdocument in a WordprocessingML document.
/// </summary>
[OpenXmlType(typeof(DXW.SubDocumentReference))]
[DataContract]
[XmlRoot("SubDocumentReference", Namespace = "DocumentModel.Wordprocessing")]
public class SubDocumentReference : RelationshipType<DXW.SubDocumentReference>, IChildItem<Paragraph>, ISdtRunContent, IBidirectionalContent
{
}