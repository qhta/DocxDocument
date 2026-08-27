namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents the root element of the CommentsExtended part of a WordprocessingML document.
/// This class provides access to and management of <see cref = "CommentEx"/> objects, enabling advanced tracking, organization, and management of extended comment metadata and behaviors throughout the document.
/// </summary>
[OpenXmlElementCollection(typeof(DXO13W.CommentEx))]
[OpenXmlType(typeof(DXO13W.CommentsEx))]
[DataContract]
[XmlRoot("CommentsEx", Namespace = "DocumentModel.Wordprocessing")]
public class CommentsEx : ModelElementCollection<CommentEx, DXO13W.CommentsEx, DXO13W.CommentEx>
{
}