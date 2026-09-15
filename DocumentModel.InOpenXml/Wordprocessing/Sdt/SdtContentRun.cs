namespace DocumentModel.Wordprocessing;


/// <summary>
/// Represents the content of a structured document tag (SDT) in a Wordprocessing document. This class serves as a container for the content within an SDT, allowing for the inclusion of various child elements that define the structure and formatting of the content.
/// </summary>
[OpenXmlType(typeof(DXW.SdtContentRun))]
[DataContract]
[XmlRoot("SdtContentRun", Namespace = "DocumentModel.Wordprocessing")]
public partial class SdtContentRun: ModelElementWithItems<DXW.SdtContentRun>
{
}
