namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents a collection of footer reference elements in a WordprocessingML document.
/// </summary>
[OpenXmlElementCollection(typeof(DXW.FooterReference))]
[DataContract]
[XmlRoot("FooterReferences", Namespace = "DocumentModel.Wordprocessing")]
public partial class FooterReferences : ModelElementCollection<FooterReference>
{
}