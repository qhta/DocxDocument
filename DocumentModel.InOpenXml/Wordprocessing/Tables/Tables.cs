namespace DocumentModel.Wordprocessing;
/// <summary>
///   Represents a collection of tables in a document, section, range, or cell.
/// </summary>
[OpenXmlElementCollection(typeof(DXW.Table))]
[DataContract]
[XmlRoot("Tables", Namespace = "DocumentModel.Wordprocessing")]
public partial class Tables : ElementCollection<Table>
{
}