namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents the root element of the Comments part of a WordprocessingML document.
/// This class provides access to and management of <see cref = "Comment"/> objects, enabling advanced tracking, organization, and collaborative review of comments throughout the document.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.Comment</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.Comments))]
[DataContract]
[XmlRoot("Comments", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DMD.GraphicData))]
public partial class Comments : ModelElementCollection<Comment, DXW.Comments, DXW.Comment>
{
}
