namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents a rich text box content container in a Wordprocessing document.
/// This class is used to encapsulate rich text content within a text box, enabling advanced formatting and layout options for embedded text regions.
/// </summary>
[DataContract]
[OpenXmlType(typeof(DXW.TextBoxContent))]
[XmlRoot("TextBoxContent", Namespace = "DocumentModel.Wordprocessing")]
public partial class TextBoxContent : ModelElementWithItems<DXW.TextBoxContent>
{

}