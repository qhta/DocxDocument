namespace DocumentModel.Drawings.ChartDrawing;
/// <summary>
/// Describes a marker type in chart drawings, including relative X and Y coordinate settings for positioning within the drawing canvas.
/// </summary>
[OpenXmlType(typeof(DXDCD.MarkerType))]
public partial class MarkerType<T> : ModelElement<T> where T: DXDCD.MarkerType
{
  /// <summary>
  /// Relative horizontal coordinate for positioning the marker.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDCD.XPosition))]
  public string? XPosition
  {
    get => GetElement(ref _XPosition, GetBackstageObject(), typeof(DXDCD.XPosition));
    set => SetProperty(ref _XPosition, value);
  }
  private string? _XPosition;

  /// <summary>
  /// Relative vertical coordinate for positioning the marker.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDCD.YPosition))]
  public string? YPosition
  {
    get => GetElement(ref _YPosition, GetBackstageObject(), typeof(DXDCD.YPosition));
    set => SetProperty(ref _YPosition, value);
  }
  private string? _YPosition;
}