namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents a collection of header reference elements in a WordprocessingML document.
/// This class provides access to and management of <see cref = "HeaderReference"/> objects, enabling advanced organization and referencing of document headers for different sections and page types.
/// </summary>
[OpenXmlElementCollection(typeof(DXW.HeaderReference))]
[DataContract]
[XmlRoot("HeaderReferences", Namespace = "DocumentModel.Wordprocessing")]
public class HeaderReferences : ElementCollection<HeaderReference>
{
}