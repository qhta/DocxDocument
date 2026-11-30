namespace DocumentModel.Wordprocessing;
/// <summary>
/// Common interface for <see cref = "Header"/> and <see cref = "Footer"/> elements in a WordprocessingML document.
/// This class extends <see cref = "IStory"/> and is used to represent the shared structure and behavior of document headers and footers, enabling advanced management and manipulation of page-level content.
/// </summary>
[DataContract]
[XmlRoot("HeaderFooter", Namespace = "DocumentModel.Wordprocessing")]
public partial class HeaderFooter : Story<DXW.HeaderFooterType>
{
}