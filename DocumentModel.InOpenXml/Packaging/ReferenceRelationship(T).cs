namespace DocumentModel.Packaging;
/// <summary>
/// Represents an identified relationship type in a WordprocessingML document.
/// This class provides a property for the relationship ID, enabling advanced linking and referencing of document parts, external files, or resources within the document structure.
/// </summary>
[OpenXmlType(typeof(DXPP.ReferenceRelationship))]
public abstract partial class ReferenceRelationship<T> : ModelElement where T : DXPP.ReferenceRelationship
{
  /// <summary>
  /// Gets the type of the relationship represented by this instance.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXPP.ReferenceRelationship.RelationshipType))]
  public string? RelationshipType
  {
    get => GetProperty(ref _RelationshipType, GetBackstageElement(),"RelationshipType");
    set => UpdateField(ref _RelationshipType, value);
  }
  private string? _RelationshipType;

  /// <summary>
  /// Gets a value indicating whether the target of the relationship is Internal or External to the <see cref="T:DocumentFormat.OpenXml.Packaging.OpenXmlPackage"/>.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXPP.ReferenceRelationship.IsExternal))]
  public bool? IsExternal
  {
    get => GetProperty(ref _IsExternal, GetBackstageElement(),"IsExternal");
    set => UpdateField(ref _IsExternal, value);
  }
  private bool? _IsExternal;

  /// <summary>Gets the relationship ID.</summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXPP.ReferenceRelationship.Id))]
  public string? Id
  {
    get => GetProperty(ref _Id, GetBackstageElement(),"Id");
    set => UpdateField(ref _Id, value);
  }
  private string? _Id;

  /// <summary>Gets the target URI of the relationship.</summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXPP.ReferenceRelationship.Uri))]
  public string? Uri
  {
    get => GetProperty(ref _Uri, GetBackstageElement(),"Uri");
    set => UpdateField(ref _Uri, value);
  }
  private string? _Uri;
}