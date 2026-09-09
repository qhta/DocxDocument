namespace DocumentModel.Vml;

/// <summary>
///   Diagram Relationship Table.
/// </summary>
[OpenXmlType(typeof(DXVO.RelationTable))]
[DataContract]
[XmlRoot("RelationTable", Namespace = "DocumentModel.Vml")]
public partial class RelationTable: ModelElement<DXVO.RelationTable>
{
  /// <summary>
  ///   Collection of diagram relationships.
  /// </summary>
  [OpenXmlElementCollection(typeof(DXVO.Relation))]
  public Relations? Relations
  {
    get => _Relations;
    set => SetProperty(ref _Relations, value);
  }
  private Relations? _Relations;

  /// <summary>
  ///   VML Extension Handling Behavior
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.RelationTable.Extension))]
  public ExtensionHandlingBehavior? Extension
  {
    get => GetProperty<ExtensionHandlingBehavior>(ref _Extension, GetBackstageElement()?.Extension);
    set => SetProperty(ref _Extension, value);
  }
  private ExtensionHandlingBehavior? _Extension;
}