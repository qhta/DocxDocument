namespace DocumentModel.Drawings.Office;

/// <summary>
///   Represents a DrawingML shape tree in Office documents, providing the root container for shapes, groups, and graphical elements.
///   Enables advanced grouping, layering, and organization of shapes and graphical content in Office drawings.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Office.GroupShape</description></item>
/// <item><description>DocumentModel.Drawings.Office.GroupShapeNonVisualProperties</description></item>
/// <item><description>DocumentModel.Drawings.Office.GroupShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.Office.Shape</description></item>
/// <item><description>DocumentModel.OfficeArtExtensionList</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.GroupShapeProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXOD.ShapeTree))]
[DataContract]
[XmlRoot("ShapeTree", Namespace = "DocumentModel.Drawings.Office")]
[ChildOf(typeof(Drawing))]
public partial class ShapeTree: ModelElement<DXOD.ShapeTree>
{
  /// <summary>
  ///   Non-visual properties for the group shape, including IDs, names, and locking information.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.ShapeTree.GroupShapeNonVisualProperties))]
  public GroupShapeNonVisualProperties? GroupShapeNonVisualProperties
  {
    get => GetProperty<GroupShapeNonVisualProperties>(ref _GroupShapeNonVisualProperties, GetBackstageObject()?.GroupShapeNonVisualProperties);
    set => SetProperty(ref _GroupShapeNonVisualProperties, value);
  }
  private GroupShapeNonVisualProperties? _GroupShapeNonVisualProperties;

  /// <summary>
  ///   Properties for the group shape, specifying layout, transformation, and formatting for the shape group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXOD.ShapeTree.GroupShapeProperties))]
  public GroupShapeProperties? GroupShapeProperties
  {
    get => GetProperty<GroupShapeProperties>(ref _GroupShapeProperties, GetBackstageObject()?.GroupShapeProperties);
    set => SetProperty(ref _GroupShapeProperties, value);
  }
  private GroupShapeProperties? _GroupShapeProperties;

  /// <summary>
  ///   A single shape contained within the shape tree, representing an individual graphical element.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXOD.Shape))]
  public Shape? Shape
  {
    get => GetElement<Shape?, DXOD.Shape>(ref _Shape, GetBackstageObject());
    set => SetProperty(ref _Shape, value);
  }
  private Shape? _Shape;

  /// <summary>
  ///   A nested group shape contained within the shape tree, enabling hierarchical grouping of shapes.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXOD.GroupShape))]
  public GroupShape? GroupShape
  {
    get => GetElement<GroupShape?, DXOD.GroupShape>(ref _GroupShape, GetBackstageObject());
    set => SetProperty(ref _GroupShape, value);
  }
  private GroupShape? _GroupShape;

  /// <summary>
  ///   List of OfficeArt extension elements for the shape tree, supporting extensibility and application-specific data.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXOD.OfficeArtExtensionList))]
  public OfficeArtExtensionList? OfficeArtExtensionList
  {
    get => GetElement<OfficeArtExtensionList?, DXOD.OfficeArtExtensionList>(ref _OfficeArtExtensionList, GetBackstageObject());
    set => SetProperty(ref _OfficeArtExtensionList, value);
  }
  private OfficeArtExtensionList? _OfficeArtExtensionList;
}
