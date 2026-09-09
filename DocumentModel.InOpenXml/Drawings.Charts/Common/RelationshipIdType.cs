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
    get => GetProperty(ref _Id, GetBackstageElement()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private string? _Id;
}