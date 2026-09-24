namespace DocumentModel.Wordprocessing;
/// <summary>
/// Represents a bookmark in a WordprocessingML document.
/// This class extends <see cref = "CollectionItem"/> and provides properties for the bookmark start and end elements, enabling advanced referencing, navigation, and content marking within the document.
/// </summary>
[DataContract]
[XmlRoot("Bookmark", Namespace = "DocumentModel.Wordprocessing")]
public partial class Bookmark : ModelElement
{
  /// <summary>
  /// Start element of the bookmark, specifying the location where the bookmark begins.
  /// </summary>
  public BookmarkStart? Start
  {
    get => GetProperty(ref _Start);
    set => SetProperty(ref _Start, value);
  }
  private BookmarkStart? _Start;
  /// <summary>
  /// End element of the bookmark, specifying the location where the bookmark ends.
  /// </summary>
  public BookmarkEnd? End
  {
    get => GetProperty(ref _End);
    set => SetProperty(ref _End, value);
  }
  private BookmarkEnd? _End;
}