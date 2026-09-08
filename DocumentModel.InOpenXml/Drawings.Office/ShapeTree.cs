namespace DocumentModel.Drawings.Office;

/// <summary>
///   Represents a DrawingML shape tree in Office documents, providing the root container for shapes, groups, and graphical elements.
///   Enables advanced grouping, layering, and organization of shapes and graphical content in Office drawings.
/// </summary>
[OpenXmlType(typeof(DXOD.ShapeTree))]
[DataContract]
[XmlRoot("ShapeTree", Namespace = "DocumentModel.Drawings.Office")]
public partial class ShapeTree: ModelElement<DXOD.ShapeTree>
{
  /// <summary>
  ///   Non-visual properties for the group shape, including IDs, names, and locking information.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.ShapeTree.GroupShapeNonVisualProperties))]
  public GroupShapeNonVisualProperties? GroupShapeNonVisualProperties
  {
    get => GetProperty<GroupShapeNonVisualProperties>(ref _GroupShapeNonVisualProperties, GetBackstageElement()?.GroupShapeNonVisualProperties);
    set => UpdateField(ref _GroupShapeNonVisualProperties, value);
  }
  private GroupShapeNonVisualProperties? _GroupShapeNonVisualProperties;

  /// <summary>
  ///   Properties for the group shape, specifying layout, transformation, and formatting for the shape group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.ShapeTree.GroupShapeProperties))]
  public GroupShapeProperties? GroupShapeProperties
  {
    get => GetProperty<GroupShapeProperties>(ref _GroupShapeProperties, GetBackstageElement()?.GroupShapeProperties);
    set => UpdateField(ref _GroupShapeProperties, value);
  }
  private GroupShapeProperties? _GroupShapeProperties;

  /// <summary>
  ///   A single shape contained within the shape tree, representing an individual graphical element.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXOD.Shape))]
  public Shape? Shape
  {
    get => GetElement<Shape?, DXOD.Shape>(ref _Shape, GetBackstageElement());
    set => UpdateField(ref _Shape, value);
  }
  private Shape? _Shape;

  /// <summary>
  ///   A nested group shape contained within the shape tree, enabling hierarchical grouping of shapes.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXOD.GroupShape))]
  public GroupShape? GroupShape
  {
    get => GetElement<GroupShape?, DXOD.GroupShape>(ref _GroupShape, GetBackstageElement());
    set => UpdateField(ref _GroupShape, value);
  }
  private GroupShape? _GroupShape;

  /// <summary>
  ///   List of OfficeArt extension elements for the shape tree, supporting extensibility and application-specific data.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXOD.OfficeArtExtensionList))]
  public OfficeArtExtensionList? OfficeArtExtensionList
  {
    get => GetElement<OfficeArtExtensionList?, DXOD.OfficeArtExtensionList>(ref _OfficeArtExtensionList, GetBackstageElement());
    set => UpdateField(ref _OfficeArtExtensionList, value);
  }
  private OfficeArtExtensionList? _OfficeArtExtensionList;
}