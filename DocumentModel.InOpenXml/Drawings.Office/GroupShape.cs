namespace DocumentModel.Drawings.Office;
/// <summary>
///   Represents a DrawingML group shape in Office documents, providing a container for grouping multiple shapes and graphical elements.
///   Enables hierarchical organization, transformation, and formatting of grouped shapes in Office drawings.
/// </summary>
[OpenXmlType(typeof(DXOD.GroupShape))]
[DataContract]
[XmlRoot("GroupShape", Namespace = "DocumentModel.Drawings.Office")]
public partial class GroupShape : ModelElement<DXOD.GroupShape>
{
  /// <summary>
  ///   Non-visual properties for the group shape, including IDs, names, and locking information.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.GroupShape.GroupShapeNonVisualProperties))]
  public GroupShapeNonVisualProperties? GroupShapeNonVisualProperties { get => GetProperty<GroupShapeNonVisualProperties>(ref _GroupShapeNonVisualProperties, GetBackstageElement()?.GroupShapeNonVisualProperties); set => UpdateField(ref _GroupShapeNonVisualProperties, value); }
  private GroupShapeNonVisualProperties? _GroupShapeNonVisualProperties;

  /// <summary>
  ///   Properties for the group shape, specifying layout, transformation, and formatting for the shape group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.GroupShape.GroupShapeProperties))]
  public GroupShapeProperties? GroupShapeProperties { get => GetProperty<GroupShapeProperties>(ref _GroupShapeProperties, GetBackstageElement()?.GroupShapeProperties); set => UpdateField(ref _GroupShapeProperties, value); }
  private GroupShapeProperties? _GroupShapeProperties;

  /// <summary>
  ///   A single shape contained within the group shape, representing an individual graphical element.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXOD.Shape))]
  public Shape? Shape { get => _Shape; set => UpdateField(ref _Shape, value); }
  private Shape? _Shape;

  /// <summary>
  ///   A nested group shape contained within this group shape, enabling hierarchical grouping of shapes.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXOD.GroupShape))]
  public GroupShape? ChildGroupShape { get => _ChildGroupShape; set => UpdateField(ref _ChildGroupShape, value); }
  private GroupShape? _ChildGroupShape;

  /// <summary>
  ///   List of OfficeArt extension elements for the group shape, supporting extensibility and application-specific data.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXOD.OfficeArtExtensionList))]
  public OfficeArtExtensionList? OfficeArtExtensionList { get => _OfficeArtExtensionList; set => UpdateField(ref _OfficeArtExtensionList, value); }
  private OfficeArtExtensionList? _OfficeArtExtensionList;
}