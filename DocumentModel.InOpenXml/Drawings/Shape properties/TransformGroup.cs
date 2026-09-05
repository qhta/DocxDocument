namespace DocumentModel.Drawings;

/// <summary>
///   Represents a 2D transformation for grouped objects, including rotation, flipping, offset, extents, and child transformation settings.
/// </summary>
[OpenXmlType(typeof(DXD.TransformGroup))]
[DataContract]
[XmlRoot("TransformGroup", Namespace = "DocumentModel.Drawings")]
public partial class TransformGroup: ModelElement<DXD.TransformGroup>
{
  /// <summary>
  ///   Rotation angle for the group transformation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TransformGroup.Rotation))]
  public Int32? Rotation
  {
    get => GetValueProperty<int>(ref _Rotation, GetBackstageElement()?.Rotation);
    set => UpdateField(ref _Rotation, value);
  }

  private Int32? _Rotation;

  /// <summary>
  ///   Indicates whether the group is flipped horizontally.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TransformGroup.HorizontalFlip))]
  public bool? HorizontalFlip
  {
    get => GetValueProperty<bool>(ref _HorizontalFlip, GetBackstageElement()?.HorizontalFlip);
    set => UpdateField(ref _HorizontalFlip, value);
  }

  private bool? _HorizontalFlip;

  /// <summary>
  ///   Indicates whether the group is flipped vertically.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TransformGroup.VerticalFlip))]
  public bool? VerticalFlip
  {
    get => GetValueProperty<bool>(ref _VerticalFlip, GetBackstageElement()?.VerticalFlip);
    set => UpdateField(ref _VerticalFlip, value);
  }

  private bool? _VerticalFlip;

  /// <summary>
  ///   Offset point for the group transformation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TransformGroup.Offset))]
  public Point2DType? Offset
  {
    get => GetProperty<Point2DType>(ref _Offset, GetBackstageElement()?.Offset);
    set => UpdateField(ref _Offset, value);
  }

  private Point2DType? _Offset;

  /// <summary>
  ///   Extents (width and height) for the group transformation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TransformGroup.Extents))]
  public PositiveSize2DType? Extents
  {
    get => GetProperty<PositiveSize2DType>(ref _Extents, GetBackstageElement()?.Extents);
    set => UpdateField(ref _Extents, value);
  }

  private PositiveSize2DType? _Extents;

  /// <summary>
  ///   Offset point for child elements within the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TransformGroup.ChildOffset))]
  public Point2DType? ChildOffset
  {
    get => GetProperty<Point2DType>(ref _ChildOffset, GetBackstageElement()?.ChildOffset);
    set => UpdateField(ref _ChildOffset, value);
  }

  private Point2DType? _ChildOffset;

  /// <summary>
  ///   Extents (width and height) for child elements within the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TransformGroup.ChildExtents))]
  public PositiveSize2DType? ChildExtents
  {
    get => GetProperty<PositiveSize2DType>(ref _ChildExtents, GetBackstageElement()?.ChildExtents);
    set => UpdateField(ref _ChildExtents, value);
  }

  private PositiveSize2DType? _ChildExtents;
}