namespace DocumentModel.Drawings.Office;

/// <summary>
///   Defines the GroupShapeType Class.
/// </summary>
[OpenXmlType(typeof(DXOD.GroupShapeType))]
[DataContract]
[XmlRoot("GroupShapeType", Namespace = "DocumentModel.Drawings.Office")]
public partial class GroupShapeType: ModelElement<DXOD.GroupShapeType>
{
  /// <summary>
  ///   GroupShapeNonVisualProperties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.GroupShapeType.GroupShapeNonVisualProperties))]
  public GroupShapeNonVisualProperties? GroupShapeNonVisualProperties
  {
    get => _GroupShapeNonVisualProperties ??=
      (GroupShapeNonVisualProperties?)GetProperty<GroupShapeNonVisualProperties?>(GetBackstageElement()?.GroupShapeNonVisualProperties);
    set => UpdateField(ref _GroupShapeNonVisualProperties, value, nameof(GroupShapeNonVisualProperties));
  }

  private GroupShapeNonVisualProperties? _GroupShapeNonVisualProperties;

  /// <summary>
  ///   GroupShapeProperties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.GroupShapeType.GroupShapeProperties))]
  public GroupShapeProperties? GroupShapeProperties
  {
    get => _GroupShapeProperties ??= (GroupShapeProperties?)GetProperty<GroupShapeProperties?>(GetBackstageElement()?.GroupShapeProperties);
    set => UpdateField(ref _GroupShapeProperties, value, nameof(GroupShapeProperties));
  }

  private GroupShapeProperties? _GroupShapeProperties;
}