namespace DocumentModel.DocumentProperties;
/// <summary>
///   IHyperlink List.
/// </summary>
[SimpleType]
[DataContract]
[XmlRoot("HyperlinkList", Namespace = "DocumentModel")]
public partial class HyperlinkList : ElementCollection<HyperlinkInfo>
{
  /// <summary>
  /// Default constructor.
  /// </summary>
  public HyperlinkList() { }

  /// <summary>
  /// No backstage object type can be provided.
  /// </summary>
  public override Type? BackstageObjectType => null;

  /// <summary>
  /// Can't create BackstageObject here
  /// </summary>
  public override object? GetBackstageObject(bool createIfNotExists, [CallerMemberName] string context = "")
  {
    return base.GetBackstageObject(false);
  }
  /// <summary>
  /// Initializes a new instance of the HyperlinkList class with the specified collection of hyperlink information.
  /// </summary>
  /// <param name = "HyperlinkInfos">The collection of HyperlinkInfo objects to include in the list. Cannot be null.</param>
  public HyperlinkList(IEnumerable<HyperlinkInfo> HyperlinkInfos) : base(HyperlinkInfos)
  {
  }
}