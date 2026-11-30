namespace DocumentModel.Wordprocessing.Drawings;
/// <summary>
/// Represents a collection of shape elements within a Wordprocessing document.
/// This class provides access to and management of <see cref = "WordprocessingShape"/> objects, which are graphical elements embedded in the document.
/// </summary>
[OpenXmlElementCollection(typeof(DXD.Shape))]
[DataContract]
[XmlRoot("Shapes", Namespace = "DocumentModel.Wordprocessing.Drawings")]
public partial class Shapes : ElementCollection<WordprocessingShape>
{
}