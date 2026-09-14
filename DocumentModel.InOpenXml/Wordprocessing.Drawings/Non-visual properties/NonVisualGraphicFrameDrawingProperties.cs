namespace DocumentModel.Wordprocessing.Drawings;


/// <summary>
/// Describes non-visual properties for a graphic frame in chart drawings, including locking options that restrict editing or manipulation of the frame.
/// </summary>
[OpenXmlType(typeof(DXDW.NonVisualGraphicFrameDrawingProperties))]
[DataContract]
[XmlRoot("NonVisualGraphicFrameDrawingProperties", Namespace = "DocumentModel.Drawings.ChartDrawing")]
[ChildOf(typeof(Anchor))]
[ChildOf(typeof(Inline))]
public partial class
  NonVisualGraphicFrameDrawingProperties : ModelElement<
  DXDW.NonVisualGraphicFrameDrawingProperties> //
{
  /// <summary>
  /// Specifies locking options for the graphic frame to control editing and manipulation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDW.NonVisualGraphicFrameDrawingProperties.GraphicFrameLocks))]
  public DMD.GraphicFrameLocks? GraphicFrameLocks
  {
    get => GetProperty(ref _GraphicFrameLocks, GetBackstageObject()?.GraphicFrameLocks);
    set => SetProperty(ref _GraphicFrameLocks, value);
  }
  private DMD.GraphicFrameLocks? _GraphicFrameLocks;
}