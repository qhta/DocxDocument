namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the Transform2D Class.
/// </summary>
[OpenXmlType(typeof(DXO10DCD.Transform2D))]
[DataContract]
[XmlRoot("Transform2D", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(ContentPart))]
public partial class Transform2D: ModelElement<DXO10DCD.Transform2D>
{
  /// <summary>
  /// Specifies the rotation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.Transform2D.Rotation))]
  public Int32? Rotation
  {
    get => GetProperty(ref _Rotation);
    set => SetProperty(ref _Rotation, value);
  }
  private Int32? _Rotation;

  /// <summary>
  /// Specifies the horizontal flip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.Transform2D.HorizontalFlip))]
  public bool? HorizontalFlip
  {
    get => GetProperty(ref _HorizontalFlip);
    set => SetProperty(ref _HorizontalFlip, value);
  }
  private bool? _HorizontalFlip;

  /// <summary>
  /// Specifies the vertical flip.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.Transform2D.VerticalFlip))]
  public bool? VerticalFlip
  {
    get => GetProperty(ref _VerticalFlip);
    set => SetProperty(ref _VerticalFlip, value);
  }
  private bool? _VerticalFlip;

  /// <summary>
  /// Specifies the offset.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.Transform2D.Offset))]
  public Offset? Offset
  {
    get => GetProperty(ref _Offset);
    set => SetProperty(ref _Offset, value);
  }
  private Offset? _Offset;

  /// <summary>
  /// Specifies the extents.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.Transform2D.Extents))]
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
  public Offset? ChildOffset
  {
    get => GetProperty(ref _ChildOffset);
    set => SetProperty(ref _ChildOffset, value);
  }
  private Offset? _ChildOffset;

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
