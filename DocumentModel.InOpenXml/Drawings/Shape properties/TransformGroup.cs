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
    get => GetProperty(ref _Rotation);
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
    get => GetProperty(ref _HorizontalFlip);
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
    get => GetProperty(ref _VerticalFlip);
    set => SetProperty(ref _VerticalFlip, value);
  }
  private bool? _VerticalFlip;

  /// <summary>
  ///   Offset point for the group transformation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TransformGroup.Offset))]
  public Offset? Offset
  {
    get => GetProperty(ref _Offset);
    set => SetProperty(ref _Offset, value);
  }
  private Offset? _Offset;

  /// <summary>
  ///   Extents (width and height) for the group transformation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TransformGroup.Extents))]
  public Extents? Extents
  {
    get => GetProperty(ref _Extents);
    set => SetProperty(ref _Extents, value);
  }
  private Extents? _Extents;

  /// <summary>
  ///   Offset point for child elements within the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TransformGroup.ChildOffset))]
  public ChildOffset? ChildOffset
  {
    get => GetProperty(ref _ChildOffset);
    set => SetProperty(ref _ChildOffset, value);
  }
  private ChildOffset? _ChildOffset;

  /// <summary>
  ///   Extents (width and height) for child elements within the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.TransformGroup.ChildExtents))]
  public ChildExtents? ChildExtents
  {
    get => GetProperty(ref _ChildExtents);
    set => SetProperty(ref _ChildExtents, value);
  }
  private ChildExtents? _ChildExtents;
}
