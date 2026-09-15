namespace DocumentModel.Wordprocessing.Drawings;
/// <summary>
/// Represents a group of drawing elements within a Wordprocessing document.
/// This class provides access to non-visual properties, group properties, child shapes, graphic frames, pictures, and extension data, enabling hierarchical organization and advanced layout of graphical content.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Pictures.Picture</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.ContentPart</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.GroupShape</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.NonVisualGroupDrawingShapeProperties</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.WordprocessingShape</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO10WDG.WordprocessingGroup))]
[DataContract]
[XmlRoot("WordprocessingGroup", Namespace = "DocumentModel.Wordprocessing.Drawings")]
[ChildOf(typeof(DMD.GraphicData))]
[ChildOf(typeof(WordprocessingCanvas))]
public partial class WordprocessingGroup : WordprocessingGroupType<DXO10WDG.WordprocessingGroup>
{
  /// <summary>
  /// A shape element contained within the group, representing an individual graphical object.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Shape))]
  public WordprocessingShape? WordprocessingShape
  {
    get => GetElement<WordprocessingShape?, DXD.Shape>(ref _WordprocessingShape, GetBackstageObject());
    set => SetProperty(ref _WordprocessingShape, value);
  }
  private WordprocessingShape? _WordprocessingShape;

  /// <summary>
  /// A child group shape element, enabling nested grouping of shapes for hierarchical organization.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.GroupShape))]
  public GroupShape? GroupShape
  {
    get => GetElement<GroupShape?, DXD.GroupShape>(ref _GroupShape, GetBackstageObject());
    set => SetProperty(ref _GroupShape, value);
  }
  private GroupShape? _GroupShape;

  /// <summary>
  /// A graphic frame element contained within the group, used for advanced graphical content such as images, charts, or diagrams.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.GraphicFrame))]
  public GraphicFrame? GraphicFrame
  {
    get => GetElement<GraphicFrame?, DXD.GraphicFrame>(ref _GraphicFrame, GetBackstageObject());
    set => SetProperty(ref _GraphicFrame, value);
  }
  private GraphicFrame? _GraphicFrame;

  /// <summary>
  /// A picture element contained within the group, representing an embedded image.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Picture))]
  public DocumentModel.Drawings.Pictures.Picture? Picture
  {
    get => GetElement<DocumentModel.Drawings.Pictures.Picture?, DXD.Picture>(ref _Picture, GetBackstageObject());
    set => SetProperty(ref _Picture, value);
  }
  private DocumentModel.Drawings.Pictures.Picture? _Picture;

  /// <summary>
  /// List of OfficeArt extensions associated with the group, allowing for additional metadata or custom features.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXOD.OfficeArtExtensionList))]
  public DMD.OfficeArtExtensionList? OfficeArtExtensionList
  {
    get => GetElement<DMD.OfficeArtExtensionList?, DXOD.OfficeArtExtensionList>(ref _OfficeArtExtensionList, GetBackstageObject());
    set => SetProperty(ref _OfficeArtExtensionList, value);
  }
  private DMD.OfficeArtExtensionList? _OfficeArtExtensionList;
}
