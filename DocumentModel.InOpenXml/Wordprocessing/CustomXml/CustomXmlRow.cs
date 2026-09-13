namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents a custom XML element surrounding a single table row in a WordprocessingML document.
/// </summary>
[OpenXmlType(typeof(DXW.CustomXmlRow))]
[DataContract]
[XmlRoot("CustomXmlRow", Namespace = "DocumentModel.Wordprocessing")]
public class CustomXmlRow : ModelElement<DXW.CustomXmlRow>, IChildItem<Table>, ISdtRowContent
{
}