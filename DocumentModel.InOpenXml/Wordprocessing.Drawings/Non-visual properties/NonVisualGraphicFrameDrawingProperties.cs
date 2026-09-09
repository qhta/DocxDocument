namespace DocumentModel.Wordprocessing.Drawings;


/// <summary>
/// Describes non-visual properties for a graphic frame in chart drawings, including locking options that restrict editing or manipulation of the frame.
/// </summary>
[OpenXmlType(typeof(DXDCD.NonVisualGraphicFrameDrawingProperties))]
[DataContract]
[XmlRoot("NonVisualGraphicFrameDrawingProperties", Namespace = "DocumentModel.Drawings.ChartDrawing")]
public partial class
  NonVisualGraphicFrameDrawingProperties : ModelElement<
  DXDCD.NonVisualGraphicFrameDrawingProperties> //, IExtendableElement
{
  /// <summary>
  /// Specifies locking options for the graphic frame to control editing and manipulation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.NonVisualGraphicFrameDrawingProperties.GraphicFrameLocks))]
  public DMD.GraphicFrameLocks? GraphicFrameLocks
  {
    get => GetProperty(ref _GraphicFrameLocks, GetBackstageElement()?.GraphicFrameLocks);
    set => SetProperty(ref _GraphicFrameLocks, value);
  }
  private DMD.GraphicFrameLocks? _GraphicFrameLocks;
}