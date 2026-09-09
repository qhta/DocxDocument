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
    get => GetElement<string?, DXDCD.XPosition>(ref _XPosition, GetBackstageElement());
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
    get => GetElement<string?, DXDCD.YPosition>(ref _YPosition, GetBackstageElement());
    set => SetProperty(ref _YPosition, value);
  }
  private string? _YPosition;
}