namespace DocumentModel.Wordprocessing;
/// <summary>
///   Abstract base class for markup range start elements in a WordprocessingML document.
///   Implemented by types such as <see cref = "BookmarkStart"/>, <see cref = "CommentRangeStart"/>, <see cref = "MoveFromRangeStart"/>, and <see cref = "MoveToRangeStart"/>.
///   Provides properties for linking paired range elements, tracking annotation metadata, and managing the placement of custom XML elements within the document.
/// </summary>
[DirectAccess]
public abstract partial class MarkupStartRangeElement<T1, T2> : ModelElement<T1>, /*IIdentifiedChange,*/ IMarkupElement, IChildItem<Paragraph>
  where T1 : DX.OpenXmlElement where T2 : DX.OpenXmlElement
{
  /// <summary>
  ///   Indicates that the parent annotation's placement is directly linked with the location of the physical presentation of a custom XML element in the document.
  ///   This property only has an effect when the custom XML element is block-level (i.e., surrounds an entire paragraph), as the logical and physical placement of the annotation and custom XML element can differ in this scenario.
  /// </summary>
  [DataMember]
  public DisplacedByCustomXml? DisplacedByCustomXml 
  { 
    get => GetProperty(ref _DisplacedByCustomXml, GetBackstageObject(), "DisplacedByCustomXml"); 
    set => SetProperty(ref _DisplacedByCustomXml, value); 
  }
  private DisplacedByCustomXml? _DisplacedByCustomXml;

  /// <summary>
  ///   The element that forms the matching pair for this markup range start element, if one exists (e.g., the corresponding range end element).
  /// </summary>
  [XmlIgnore]
  [JsonIgnore]
  [NotMapped]
  [OpenXmlNotMapped]
  public MarkupEndRangeElement<T2, T1>? PairedElement
  {
    get => _PairedElement;
    set => SetProperty(ref _PairedElement, value);
  }
  private MarkupEndRangeElement<T2, T1>? _PairedElement;

  /// <summary>
  ///   Unique identifier for the markup range, used to associate start and end elements and track changes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty("Id")]
  public int? Id
  {
    get => GetProperty(ref _Id, GetBackstageObject(), "Id"); 
    set => SetProperty(ref _Id, value);
  }
  private int? _Id;

  ///// <summary>
  /////   Name of the author or user who created or modified the markup range annotation.
  ///// </summary>
  //[DataMember]
  //[OpenXmlProperty("Author")]
  //public string? Author
  //{
  //  get => GetProperty(ref _Author,GetBackstageObject(), "Author"); 
  //  set => SetProperty(ref _Author, value);
  //}
  //private string? _Author;

  ///// <summary>
  /////   Date and time when the markup range annotation was created or last modified.
  ///// </summary>
  //[DataMember]
  //[OpenXmlProperty("Date")]
  //public DateTime? Date
  //{
  //  get => GetProperty(ref _Date, GetBackstageObject(), "Date"); 
  //  set => SetProperty(ref _Date, value);
  //}
  //private DateTime? _Date;
}
