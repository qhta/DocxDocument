namespace DocumentModel.Vml;

/// <summary>
///   Diagram Relationship.
/// </summary>
[OpenXmlType(typeof(DXVO.Relation))]
[DataContract]
[XmlRoot("Relation", Namespace = "DocumentModel.Vml")]
[ChildOf(typeof(RelationTable))]
public partial class Relation: ModelElement<DXVO.Relation>
{
  /// <summary>
  ///   VML Extension Handling Behavior
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Relation.Extension))]
  public ExtensionHandlingBehavior? Extension
  {
    get => GetProperty<ExtensionHandlingBehavior>(ref _Extension, GetBackstageObject()?.Extension);
    set => SetProperty(ref _Extension, value);
  }
  private ExtensionHandlingBehavior? _Extension;

  /// <summary>
  ///   Diagram Relationship Source Shape
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Relation.SourceId))]
  public string? SourceId
  {
    get => GetProperty(ref _SourceId, GetBackstageObject()?.SourceId);
    set => SetProperty(ref _SourceId, value);
  }
  private string? _SourceId;

  /// <summary>
  ///   Diagram Relationship Destination Shape
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Relation.DestinationId))]
  public string? DestinationId
  {
    get => GetProperty(ref _DestinationId, GetBackstageObject()?.DestinationId);
    set => SetProperty(ref _DestinationId, value);
  }
  private string? _DestinationId;

  /// <summary>
  ///   Diagram Relationship Center Shape
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Relation.CenterShapeId))]
  public string? CenterShapeId
  {
    get => GetProperty(ref _CenterShapeId, GetBackstageObject()?.CenterShapeId);
    set => SetProperty(ref _CenterShapeId, value);
  }
  private string? _CenterShapeId;
}