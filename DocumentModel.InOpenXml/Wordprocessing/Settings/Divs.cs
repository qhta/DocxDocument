namespace DocumentModel.Wordprocessing;
/// <summary>
///   Represents a collection of div elements in a WordprocessingML document.
///   Provides access to and management of <see cref = "Div"/> objects, enabling advanced organization and manipulation of HTML-like div structures within the document body or settings.
/// </summary>
[OpenXmlElementCollection(typeof(DXW.Div))]
[DataContract]
[XmlRoot("Divs", Namespace = "DocumentModel.Wordprocessing")]
public partial class Divs : ModelElementCollection<Div>
{
}