namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents the root element of the CommentsIds part of a WordprocessingML document.
/// This class provides access to and management of <see cref = "CommentId"/> objects, enabling advanced tracking, organization, and persistent identification of comments throughout the document for synchronization and collaborative editing workflows.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.CommentId</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO19WC.CommentsIds))]
[DataContract]
[XmlRoot("CommentsIds", Namespace = "DocumentModel.Wordprocessing")]
public partial class CommentsIds : ModelElementCollection<CommentId, DXO19WC.CommentsIds, DXO19WC.CommentId>
{
}
