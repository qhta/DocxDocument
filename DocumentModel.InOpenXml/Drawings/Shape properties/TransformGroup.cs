namespace DocumentModel.Drawings;

/// <summary>
///   Represents a 2D transformation for grouped objects, including rotation, flipping, offset, extents, and child transformation settings.
/// </summary>
[OpenXmlType(typeof(DXD.TransformGroup))]
[DataContract]
[XmlRoot("TransformGroup", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(DMD.ChartDrawing.GroupShapeProperties))]
[ChildOf(typeof(DMDO.GroupShapeProperties))]
[ChildOf(typeof(DMWD.GroupShapeProperties))]
public partial class TransformGroup: ModelElement<DXD.TransformGroup>
{
  /// <summary>
  ///   Rotation angle for the group transformation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TransformGroup.Rotation))]
  public Int32? Rotation
  {
    get => GetProperty<int>(ref _Rotation, GetBackstageObject()?.Rotation);
    set => SetProperty(ref _Rotation, value);
  }
  private Int32? _Rotation;

  /// <summary>
  ///   Indicates whether the group is flipped horizontally.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TransformGroup.HorizontalFlip))]
  public bool? HorizontalFlip
  {
    get => GetProperty<bool>(ref _HorizontalFlip, GetBackstageObject()?.HorizontalFlip);
    set => SetProperty(ref _HorizontalFlip, value);
  }
  private bool? _HorizontalFlip;

  /// <summary>
  ///   Indicates whether the group is flipped vertically.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TransformGroup.VerticalFlip))]
  public bool? VerticalFlip
  {
    get => GetProperty<bool>(ref _VerticalFlip, GetBackstageObject()?.VerticalFlip);
    set => SetProperty(ref _VerticalFlip, value);
  }
  private bool? _VerticalFlip;

  /// <summary>
  ///   Offset point for the group transformation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TransformGroup.Offset))]
  public Point2DType? Offset
  {
    get => GetProperty<Point2DType>(ref _Offset, GetBackstageObject()?.Offset);
    set => SetProperty(ref _Offset, value);
  }
  private Point2DType? _Offset;

  /// <summary>
  ///   Extents (width and height) for the group transformation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TransformGroup.Extents))]
  public PositiveSize2DType? Extents
  {
    get => GetProperty<PositiveSize2DType>(ref _Extents, GetBackstageObject()?.Extents);
    set => SetProperty(ref _Extents, value);
  }
  private PositiveSize2DType? _Extents;

  /// <summary>
  ///   Offset point for child elements within the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TransformGroup.ChildOffset))]
  public Point2DType? ChildOffset
  {
    get => GetProperty<Point2DType>(ref _ChildOffset, GetBackstageObject()?.ChildOffset);
    set => SetProperty(ref _ChildOffset, value);
  }
  private Point2DType? _ChildOffset;

  /// <summary>
  ///   Extents (width and height) for child elements within the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TransformGroup.ChildExtents))]
  public PositiveSize2DType? ChildExtents
  {
    get => GetProperty<PositiveSize2DType>(ref _ChildExtents, GetBackstageObject()?.ChildExtents);
    set => SetProperty(ref _ChildExtents, value);
  }
  private PositiveSize2DType? _ChildExtents;
}