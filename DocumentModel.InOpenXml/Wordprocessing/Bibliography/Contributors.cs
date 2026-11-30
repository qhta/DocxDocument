namespace DocumentModel.Wordprocessing;
/// <summary>
///   Represents a collection of contributors (authors, editors, etc.).
/// </summary>
[OpenXmlElementCollection(typeof(DXB.Person))]
[DataContract]
[XmlRoot("Contributors", Namespace = "DocumentModel.Wordprocessing")]
public partial class Contributors : ModelElementCollection<DMW.Contributor>
{
}