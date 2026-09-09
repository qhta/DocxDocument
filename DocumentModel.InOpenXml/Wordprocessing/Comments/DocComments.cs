namespace DocumentModel.Wordprocessing;
/// <summary>
/// Specifies all of the comments defined in the current WordprocessingML document.
/// This class provides properties for collections of comments, extended comments, comment identifiers, and extensible comments, enabling advanced tracking, organization, and management of comment metadata and content throughout the document.
/// </summary>
[DataContract]
[XmlRoot("DocComments", Namespace = "DocumentModel.Wordprocessing")]
public partial class DocComments : ModelElement<DX.OpenXmlCompositeElement>
{
  /// <summary>
  /// Collection of comments, providing access to standard comment annotations in the document.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.Comments))]
  public Comments? Comments
  {
    get => GetElement<Comments?, DXW.Comments>(ref _Comments, GetBackstageElement());
    set => SetProperty(ref _Comments, value);
  }
  private Comments? _Comments;

  /// <summary>
  /// Collection of extended comments, providing access to additional metadata and behaviors for comments.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO13W.CommentsEx))]
  public CommentsEx? CommentsEx
  {
    get => GetElement<CommentsEx?, DXO13W.CommentsEx>(ref _CommentsEx, GetBackstageElement());
    set => SetProperty(ref _CommentsEx, value);
  }
  private CommentsEx? _CommentsEx;

  /// <summary>
  /// Collection of comment identifiers, enabling persistent and stable references to comments for tracking and synchronization.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO19WC.CommentsIds))]
  public CommentsIds? CommentsIds
  {
    get => GetElement<CommentsIds?, DXO19WC.CommentsIds>(ref _CommentsIds, GetBackstageElement());
    set => SetProperty(ref _CommentsIds, value);
  }
  private CommentsIds? _CommentsIds;

  /// <summary>
  /// Collection of extensible comments, supporting advanced extensibility and custom metadata for comments.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO21WCE.CommentsExtensible))]
  public CommentsExtensible? CommentsExtensible
  {
    get => GetElement<CommentsExtensible?, DXO21WCE.CommentsExtensible>(ref _CommentsExtensible, GetBackstageElement());
    set => SetProperty(ref _CommentsExtensible, value);
  }
  private CommentsExtensible? _CommentsExtensible;
}