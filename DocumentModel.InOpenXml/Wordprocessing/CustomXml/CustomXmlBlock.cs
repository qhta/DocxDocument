namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents a custom XML element that surrounds one or more block-level structures (such as paragraphs, tables, etc.) in a WordprocessingML document.
/// The attributes on this element specify the name and namespace UriString of the custom XML element.
/// </summary>
[OpenXmlType(typeof(DXW.CustomXmlBlock))]
[DataContract]
[XmlRoot("CustomXmlBlock", Namespace = "DocumentModel.Wordprocessing")]
public class CustomXmlBlock : ModelElement<DXW.CustomXmlBlock>, IStoryContent, IChildItem<TableCell>, ISdtBlockContent, ICustomXmlBlockContent, ICommentContent
{
}