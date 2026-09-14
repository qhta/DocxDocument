namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents a person associated with a revision in a WordprocessingML document.
/// This class extends <see cref = "CollectionItem"/> and provides properties for contact information, author name, and presence information, enabling tracking and management of user metadata for collaborative editing and revision history.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.PresenceInfo</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO13W.Person))]
[DataContract]
[XmlRoot("Person", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(People))]
public partial class Person: ModelElement<DXO13W.Person>, ICollectionItem
{
  /// <summary>
  /// Contact information for the person, available for backwards compatibility.
  /// </summary>
  [OpenXmlNotMapped]
  public string? Contact
  {
    get => _Contact;
    set => SetProperty(ref _Contact, value);
  }
  private string? _Contact;

  /// <summary>
  /// Name of the author associated with the revision or document change.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13W.Person.Author))]
  public string? Author
  {
    get => GetProperty(ref _Author, GetBackstageObject()?.Author);
    set => SetProperty(ref _Author, value);
  }
  private string? _Author;

  /// <summary>
  /// Presence information for the person, providing metadata about user presence and collaboration status.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13W.Person.PresenceInfo))]
  public PresenceInfo? PresenceInfo
  {
    get => GetProperty<PresenceInfo>(ref _PresenceInfo, GetBackstageObject()?.PresenceInfo);
    set => SetProperty(ref _PresenceInfo, value);
  }
  private PresenceInfo? _PresenceInfo;
}
