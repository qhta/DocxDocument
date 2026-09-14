namespace DocumentModel.Drawings.ChartDrawing;

/// <summary>
/// Describes non-visual properties for a graphic frame in chart drawings, including locking options that restrict editing or manipulation of the frame.
/// </summary>
[OpenXmlType(typeof(DXDW.NonVisualGraphicFrameDrawingProperties))]
[DataContract]
[XmlRoot("NonVisualGraphicFrameDrawingProperties", Namespace = "DocumentModel.Drawings.ChartDrawing")]
[ChildOf(typeof(DMWD.Anchor))]
[ChildOf(typeof(DMWD.Inline))]
public partial class
  NonVisualGraphicFrameDrawingProperties: ModelElement<DXDW.NonVisualGraphicFrameDrawingProperties>
{
  public NonVisualGraphicFrameDrawingProperties() { }

  /// <summary>
  /// Specifies locking options for the graphic frame to control editing and manipulation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDW.NonVisualGraphicFrameDrawingProperties.GraphicFrameLocks))]
  public GraphicFrameLocks? GraphicFrameLocks
  {
    get => GetProperty<GraphicFrameLocks>(ref _GraphicFrameLocks, GetBackstageObject()?.GraphicFrameLocks);
    set => SetProperty(ref _GraphicFrameLocks, value);
  }
  private GraphicFrameLocks? _GraphicFrameLocks;

  /// <summary>
  ///  Specifies a list of extensions that can be used to add additional information or functionality to the graphic frame drawing properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDW.NonVisualGraphicFrameDrawingProperties.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetProperty<ExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;

}