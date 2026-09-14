namespace DocumentModel.Drawings.ChartDrawing;

/// <summary>
/// Describes the transformation properties for a graphic frame in chart drawing, including rotation, flipping, offset, and extents for precise visual positioning and scaling.
/// </summary>
[OpenXmlType(typeof(DXDCD.Transform))]
[DataContract]
[XmlRoot("Transform", Namespace = "DocumentModel.Drawings.ChartDrawing")]
[ChildOf(typeof(GraphicFrame))]
public partial class Transform: ModelElement<DXDCD.Transform>
{
  /// <summary>
  /// Rotation angle in degrees.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.Transform.Rotation))]
  public Int32? Rotation
  {
    get => GetProperty<int>(ref _Rotation, GetBackstageObject()?.Rotation);
    set => SetProperty(ref _Rotation, value);
  }
  private Int32? _Rotation;

  /// <summary>
  /// Indicates horizontal flip transformation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.Transform.HorizontalFlip))]
  public bool? HorizontalFlip
  {
    get => GetProperty<bool>(ref _HorizontalFlip, GetBackstageObject()?.HorizontalFlip);
    set => SetProperty(ref _HorizontalFlip, value);
  }
  private bool? _HorizontalFlip;

  /// <summary>
  /// Indicates vertical flip transformation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.Transform.VerticalFlip))]
  public bool? VerticalFlip
  {
    get => GetProperty<bool>(ref _VerticalFlip, GetBackstageObject()?.VerticalFlip);
    set => SetProperty(ref _VerticalFlip, value);
  }
  private bool? _VerticalFlip;

  /// <summary>
  /// Offset point specifying the position of the graphic frame.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.Transform.Offset))]
  public Point2DType? Offset
  {
    get => GetProperty<Point2DType>(ref _Offset, GetBackstageObject()?.Offset);
    set => SetProperty(ref _Offset, value);
  }
  private Point2DType? _Offset;

  /// <summary>
  /// Extents specifying the size of the graphic frame.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.Transform.Extents))]
  public PositiveSize2DType? Extents
  {
    get => GetProperty<PositiveSize2DType>(ref _Extents, GetBackstageObject()?.Extents);
    set => SetProperty(ref _Extents, value);
  }
  private PositiveSize2DType? _Extents;
}