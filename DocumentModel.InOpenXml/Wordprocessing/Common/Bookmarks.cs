namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents a collection of bookmarks in a WordprocessingML document.
/// This class provides access to and management of <see cref = "Bookmark"/> objects, enabling advanced referencing, navigation, and content marking within the document.
/// </summary>
[DataContract]
[XmlRoot("Bookmarks", Namespace = "DocumentModel.Wordprocessing")]
public partial class Bookmarks : ElementCollection<Bookmark>
{
}