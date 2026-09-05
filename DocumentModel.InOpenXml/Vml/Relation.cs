namespace DocumentModel.Vml;

/// <summary>
///   Diagram Relationship.
/// </summary>
[OpenXmlType(typeof(DXVO.Relation))]
[DataContract]
[XmlRoot("Relation", Namespace = "DocumentModel.Vml")]
public partial class Relation: ModelElement<DXVO.Relation>
{
  /// <summary>
  ///   VML Extension Handling Behavior
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Relation.Extension))]
  public ExtensionHandlingBehavior? Extension
  {
    get => GetValueProperty<ExtensionHandlingBehavior>(ref _Extension, GetBackstageElement()?.Extension);
    set => UpdateField(ref _Extension, value);
  }

  private ExtensionHandlingBehavior? _Extension;

  /// <summary>
  ///   Diagram Relationship Source Shape
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Relation.SourceId))]
  public string? SourceId
  {
    get => GetStringProperty(ref _SourceId, GetBackstageElement()?.SourceId);
    set => UpdateStringField(ref _SourceId, value);
  }

  private string? _SourceId;

  /// <summary>
  ///   Diagram Relationship Destination Shape
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Relation.DestinationId))]
  public string? DestinationId
  {
    get => GetStringProperty(ref _DestinationId, GetBackstageElement()?.DestinationId);
    set => UpdateStringField(ref _DestinationId, value);
  }

  private string? _DestinationId;

  /// <summary>
  ///   Diagram Relationship Center Shape
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Relation.CenterShapeId))]
  public string? CenterShapeId
  {
    get => GetStringProperty(ref _CenterShapeId, GetBackstageElement()?.CenterShapeId);
    set => UpdateStringField(ref _CenterShapeId, value);
  }

  private string? _CenterShapeId;
}