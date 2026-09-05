namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the Transform2D Class.
/// </summary>
[OpenXmlType(typeof(DXO10DCD.Transform2D))]
[DataContract]
[XmlRoot("Transform2D", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class Transform2D: ModelElement<DXO10DCD.Transform2D>
{
  /// <summary>
  /// Specifies the rotation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.Transform2D.Rotation))]
  public Int32? Rotation
  {
    get => GetValueProperty<int>(ref _Rotation, GetBackstageElement()?.Rotation);
    set => UpdateField(ref _Rotation, value);
  }

  private Int32? _Rotation;

  /// <summary>
  /// Specifies the horizontal flip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.Transform2D.HorizontalFlip))]
  public bool? HorizontalFlip
  {
    get => GetValueProperty<bool>(ref _HorizontalFlip, GetBackstageElement()?.HorizontalFlip);
    set => UpdateField(ref _HorizontalFlip, value);
  }

  private bool? _HorizontalFlip;

  /// <summary>
  /// Specifies the vertical flip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.Transform2D.VerticalFlip))]
  public bool? VerticalFlip
  {
    get => GetValueProperty<bool>(ref _VerticalFlip, GetBackstageElement()?.VerticalFlip);
    set => UpdateField(ref _VerticalFlip, value);
  }

  private bool? _VerticalFlip;

  /// <summary>
  /// Specifies the offset.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.Transform2D.Offset))]
  public Point2DType? Offset
  {
    get => GetProperty<Point2DType>(ref _Offset, GetBackstageElement()?.Offset);
    set => UpdateField(ref _Offset, value);
  }

  private Point2DType? _Offset;

  /// <summary>
  /// Specifies the extents.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.Transform2D.Extents))]
  public PositiveSize2DType? Extents
  {
    get => GetProperty<PositiveSize2DType>(ref _Extents, GetBackstageElement()?.Extents);
    set => UpdateField(ref _Extents, value);
  }

  private PositiveSize2DType? _Extents;
}