namespace DocumentModel.Drawings;
/// <summary>
///   Represents a 2D transformation, including rotation, flipping, offset, and extents for a drawing element.
/// </summary>
public abstract partial class Transform2D<T> : ModelElement<T> where T : DX.OpenXmlElement
{
  /// <summary>
  ///   Rotation angle for the transformation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Transform2D.Rotation))]
  public Int32? Rotation
  {
    get => GetProperty(ref _Rotation, GetBackstageElement(),"Rotation");
    set => SetProperty(ref _Rotation, value);
  }
  private Int32? _Rotation;

  /// <summary>
  ///   Indicates whether the element is flipped horizontally.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Transform2D.HorizontalFlip))]
  public bool? HorizontalFlip
  {
    get => GetProperty(ref _HorizontalFlip, GetBackstageElement(),"HorizontalFlip");
    set => SetProperty(ref _HorizontalFlip, value);
  }
  private bool? _HorizontalFlip;

  /// <summary>
  ///   Indicates whether the element is flipped vertically.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Transform2D.VerticalFlip))]
  public bool? VerticalFlip
  {
    get => GetProperty(ref _VerticalFlip, GetBackstageElement(),"VerticalFlip");
    set => SetProperty(ref _VerticalFlip, value);
  }
  private bool? _VerticalFlip;

  /// <summary>
  ///   Offset point for the transformation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Transform2D.Offset))]
  public Point2DType? Offset
  {
    get => GetProperty(ref _Offset, GetBackstageElement(),"Offset");
    set => SetProperty(ref _Offset, value);
  }
  private Point2DType? _Offset;

  /// <summary>
  ///   Extents (width and height) for the transformation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Transform2D.Extents))]
  public PositiveSize2DType? Extents
  {
    get => GetProperty(ref _Extents, GetBackstageElement(),"Extents");
    set => SetProperty(ref _Extents, value);
  }
  private PositiveSize2DType? _Extents;
}

/// <summary>
/// Specific DXD.Transform2D mapping type.
/// </summary>
[OpenXmlType(typeof(DXD.Transform2D))]
[DataContract]
[XmlRoot("Transform2D", Namespace = "DocumentModel.Drawings")]
public class Transform2D : Transform2D<DXD.Transform2D>
{
}