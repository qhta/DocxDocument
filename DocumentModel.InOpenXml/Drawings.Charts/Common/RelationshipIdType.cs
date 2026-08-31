namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Defines the RelationshipIdType Class.
/// </summary>
[OpenXmlType(typeof(DXDC.RelationshipIdType))]
[DataContract]
[XmlRoot("RelationshipIdType", Namespace = "DocumentModel.Drawings.Charts")]
public partial class RelationshipIdType : ModelElement<DXDC.RelationshipIdType>
{
  /// <summary>
  ///   Relationship Reference
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.RelationshipIdType.Id))]
  public string? Id
  {
    get => _Id ??= (string?)GetProperty<string?>(GetBackstageElement()?.Id);
    set => UpdateField(ref _Id, value, nameof(Id));
  }
  private string? _Id;
}