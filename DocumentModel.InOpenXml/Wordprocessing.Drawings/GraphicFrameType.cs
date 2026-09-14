using DocumentModel.Drawings;

namespace DocumentModel.Wordprocessing.Drawings;

/// <summary>
/// Represents the type definition for a graphic frame in a Wordprocessing document.
/// This class provides access to non-visual properties, transformation settings, the contained graphic, and extension data, enabling advanced layout, rendering, and extensibility for graphical content.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Graphic</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.NonVisualGraphicFrameProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO10WDC.GraphicFrameType))]
[DataContract]
[XmlRoot("GraphicFrameType", Namespace = "DocumentModel.Wordprocessing.Drawings")]
[ChildOf(typeof(WordprocessingCanvas))]
public partial class GraphicFrameType: ModelElement<DXO10WDC.GraphicFrameType>
{
  /// <summary>
  /// Non-visual properties for the graphic frame, including identifiers, names, and descriptive information.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10WDC.GraphicFrameType.NonVisualDrawingProperties))]
  public NonVisualDrawingProperties? NonVisualDrawingProperties
  {
    get => GetProperty<NonVisualDrawingProperties>(ref _NonVisualDrawingProperties, GetBackstageObject()?.NonVisualDrawingProperties);
    set => SetProperty(ref _NonVisualDrawingProperties, value);
  }
  private NonVisualDrawingProperties? _NonVisualDrawingProperties;

  /// <summary>
  /// Non-visual properties specific to the graphic frame, such as locking and extension settings.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10WDC.GraphicFrameType.NonVisualGraphicFrameProperties))]
  public NonVisualGraphicFrameProperties? NonVisualGraphicFrameProperties
  {
    get => GetProperty<NonVisualGraphicFrameProperties>(ref _NonVisualGraphicFrameProperties, GetBackstageObject()?.NonVisualGraphicFrameProperties);
    set => SetProperty(ref _NonVisualGraphicFrameProperties, value);
  }
  private NonVisualGraphicFrameProperties? _NonVisualGraphicFrameProperties;

  /// <summary>
  /// The 2D transformation applied to the graphic frame, including translation, scaling, rotation, and skew.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10WDC.GraphicFrameType.Transform2D))]
  public Transform2D? Transform2D
  {
    get => GetProperty<Transform2D>(ref _Transform2D, GetBackstageObject()?.Transform2D);
    set => SetProperty(ref _Transform2D, value);
  }
  private Transform2D? _Transform2D;

  /// <summary>
  /// The graphic content contained within the frame, such as images, charts, or diagrams.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10WDC.GraphicFrameType.Graphic))]
  public Graphic? Graphic
  {
    get => GetProperty<Graphic>(ref _Graphic, GetBackstageObject()?.Graphic);
    set => SetProperty(ref _Graphic, value);
  }
  private Graphic? _Graphic;

  /// <summary>
  /// List of OfficeArt extensions associated with the graphic frame, allowing for additional metadata or custom features.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10WDC.GraphicFrameType.OfficeArtExtensionList))]
  public OfficeArtExtensionList? OfficeArtExtensionList
  {
    get => GetProperty<OfficeArtExtensionList>(ref _OfficeArtExtensionList, GetBackstageObject()?.OfficeArtExtensionList);
    set => SetProperty(ref _OfficeArtExtensionList, value);
  }
  private OfficeArtExtensionList? _OfficeArtExtensionList;
}
