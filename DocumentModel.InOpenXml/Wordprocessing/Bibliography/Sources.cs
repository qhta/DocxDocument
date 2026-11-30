namespace DocumentModel.Wordprocessing;
/// <summary>
///   Represents a collection of bibliographic sources.
/// </summary>
[OpenXmlElementCollection(typeof(DXB.Source))]
[DataContract]
[XmlRoot("Sources", Namespace = "DocumentModel.Wordprocessing")]
public partial class Sources : ElementCollection<DMW.Source>
{
}