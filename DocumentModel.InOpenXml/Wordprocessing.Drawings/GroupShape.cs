namespace DocumentModel.Wordprocessing.Drawings;
/// <summary>
/// Represents a group shape element within a Wordprocessing document drawing group.
/// This class provides access to non-visual properties, group properties, child shapes, graphic frames, pictures, and extension data, enabling hierarchical organization and advanced layout of graphical content.
/// </summary>
[OpenXmlType(typeof(DXO10WDG.GroupShape))]
[DataContract]
[XmlRoot("GroupShape", Namespace = "DocumentModel.Wordprocessing.Drawings")]
public partial class GroupShape : WordprocessingGroupType<DXO10WDG.GroupShape>, DMD.IOfficeArtExtendableElement
{
  /// <summary>
  /// A shape element contained within the group, representing an individual graphical object.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Shape))]
  public WordprocessingShape? WordprocessingShape
  {
    get => GetElement<WordprocessingShape?, DXD.Shape>(ref _WordprocessingShape, GetBackstageElement());
    set => SetProperty(ref _WordprocessingShape, value);
  }
  private WordprocessingShape? _WordprocessingShape;

  /// <summary>
  /// A child group shape element, enabling nested grouping of shapes for hierarchical organization.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.GroupShape))]
  public GroupShape? ChildGroupShape
  {
    get => GetElement<GroupShape?, DXD.GroupShape>(ref _ChildGroupShape, GetBackstageElement());
    set => SetProperty(ref _ChildGroupShape, value);
  }
  private GroupShape? _ChildGroupShape;

  /// <summary>
  /// A graphic frame element contained within the group, used for advanced graphical content such as images, charts, or diagrams.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.GraphicFrame))]
  public GraphicFrame? GraphicFrame
  {
    get => GetElement<GraphicFrame?, DXD.GraphicFrame>(ref _GraphicFrame, GetBackstageElement());
    set => SetProperty(ref _GraphicFrame, value);
  }
  private GraphicFrame? _GraphicFrame;

  /// <summary>
  /// A picture element contained within the group, representing an embedded image.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXOD.OfficeArtExtensionList))]
  public OfficeArtExtensionList? OfficeArtExtensionList
  {
    get => GetElement<OfficeArtExtensionList?, DXOD.OfficeArtExtensionList>(ref _OfficeArtExtensionList, GetBackstageElement());
    set => SetProperty(ref _OfficeArtExtensionList, value);
  }
  private OfficeArtExtensionList? _OfficeArtExtensionList;
}