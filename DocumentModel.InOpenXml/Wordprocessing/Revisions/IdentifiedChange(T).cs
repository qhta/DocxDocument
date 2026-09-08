namespace DocumentModel.Wordprocessing;
/// <summary>
/// Abstract base class for changes that have an identifier, author, and date.
/// </summary>
/// <typeparam name = "T"></typeparam>
public abstract partial class IdentifiedChange<T> : ModelElement<T>, IIdentifiedChange where T : DX.OpenXmlElement
{
  /// <summary>
  /// Identifier of the change.
  /// </summary>
  [DataMember]
  [OpenXmlProperty("Id")]
  public int? Id
  {
    get => GetProperty(ref _Id, GetBackstageElement(), "Id");
    set => UpdateField(ref _Id, value);
  }
  private int? _Id;

  /// <summary>
  /// Author of the change.
  /// </summary>
  [DataMember]
  [OpenXmlProperty("Author")]
  public string? Author
  {
    get => GetProperty(ref _Author, GetBackstageElement(), "Author");
    set => UpdateField(ref _Author, value);
  }
  private string? _Author;

  /// <summary>
  /// Date of the change.
  /// </summary>
  [DataMember]
  [OpenXmlProperty("Date")]
  public DateTime? Date
  {
    get => GetProperty(ref _Date, GetBackstageElement(), "Date");
    set => UpdateField(ref _Date, value);
  }
  private DateTime? _Date;
}