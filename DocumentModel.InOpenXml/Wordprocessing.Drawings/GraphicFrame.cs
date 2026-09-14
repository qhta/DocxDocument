using DocumentModel.Drawings;

namespace DocumentModel.Wordprocessing.Drawings;

/// <summary>
/// Represents a graphic frame element in a Wordprocessing document.
/// This class provides access to non-visual properties, transformation settings, and the contained graphic, enabling advanced layout and rendering of graphical content such as images, charts, or diagrams within the document.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ExtensionList</description></item>
/// <item><description>DocumentModel.Drawings.Graphic</description></item>
/// <item><description>DocumentModel.Drawings.NonVisualGraphicFrameProperties</description></item>
/// <item><description>DocumentModel.Drawings.Transform2D</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.GraphicFrame))]
[DataContract]
[XmlRoot("GraphicFrame", Namespace = "DocumentModel.Wordprocessing.Drawings")]
public partial class GraphicFrame: ModelElement<DXD.GraphicFrame>, IOfficeArtExtendableElement
{
  /// <summary>
  /// Non-visual properties for the graphic frame, including identifiers, names, and descriptive information for the frame element.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.NonVisualDrawingProperties))]
  public NonVisualDrawingProperties? NonVisualDrawingProperties
  {
    get => GetElement<NonVisualDrawingProperties?, DXD.NonVisualDrawingProperties>(ref _NonVisualDrawingProperties, GetBackstageObject());
    set => SetProperty(ref _NonVisualDrawingProperties, value);
  }
  private NonVisualDrawingProperties? _NonVisualDrawingProperties;

  /// <summary>
  /// Non-visual properties specific to the graphic frame, such as locking and extension settings for advanced configuration.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GraphicFrame.NonVisualGraphicFrameProperties))]
  public NonVisualGraphicFrameProperties? NonVisualGraphicFrameProperties
  {
    get => GetProperty<NonVisualGraphicFrameProperties>(ref _NonVisualGraphicFrameProperties, GetBackstageObject()?.NonVisualGraphicFrameProperties);
    set => SetProperty(ref _NonVisualGraphicFrameProperties, value);
  }
  private NonVisualGraphicFrameProperties? _NonVisualGraphicFrameProperties;

  /// <summary>
  /// The 2D transformation applied to the graphic frame, including translation, scaling, rotation, and skew, which determines the frame's position and orientation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GraphicFrame.Transform2D))]
  public Transform2D? Transform2D
  {
    get => GetProperty<Transform2D>(ref _Transform2D, GetBackstageObject()?.Transform2D);
    set => SetProperty(ref _Transform2D, value);
  }
  private Transform2D? _Transform2D;

  /// <summary>
  /// The graphic content contained within the frame, which may include images, charts, diagrams, or other graphical objects.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GraphicFrame.Graphic))]
  public Graphic? Graphic
  {
    get => GetProperty<Graphic>(ref _Graphic, GetBackstageObject()?.Graphic);
    set => SetProperty(ref _Graphic, value);
  }
  private Graphic? _Graphic;

  /// <summary>
  /// List of OfficeArt extensions associated with the graphic frame, allowing for additional properties and behaviors to be defined.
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
