namespace DocumentModel.Drawings;
/// <summary>
///   Represents an outer shadow effect, including blur, offset, direction, scaling, skew, alignment, rotation, and color options.
/// </summary>
[OpenXmlType(typeof(DXD.OuterShadow))]
[DataContract]
[XmlRoot("OuterShadow", Namespace = "DocumentModel.Drawings")]
public partial class OuterShadow : ModelElement<DXD.OuterShadow>
{
  /// <summary>
  ///   Blur radius of the shadow.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.OuterShadow.BlurRadius))]
  public Int64? BlurRadius
  {
    get => GetProperty(ref _BlurRadius, GetBackstageElement()?.BlurRadius);
    set => UpdateField(ref _BlurRadius, value);
  }
  private Int64? _BlurRadius;

  /// <summary>
  ///   Distance to offset the shadow from the object.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.OuterShadow.Distance))]
  public Int64? Distance
  {
    get => GetProperty(ref _Distance, GetBackstageElement()?.Distance);
    set => UpdateField(ref _Distance, value);
  }
  private Int64? _Distance;

  /// <summary>
  ///   Direction angle of the shadow.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.OuterShadow.Direction))]
  public Int32? Direction
  {
    get => GetProperty(ref _Direction, GetBackstageElement()?.Direction);
    set => UpdateField(ref _Direction, value);
  }
  private Int32? _Direction;

  /// <summary>
  ///   Horizontal scaling factor for the shadow.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.OuterShadow.HorizontalRatio))]
  public Int32? HorizontalRatio
  {
    get => GetProperty(ref _HorizontalRatio, GetBackstageElement()?.HorizontalRatio);
    set => UpdateField(ref _HorizontalRatio, value);
  }
  private Int32? _HorizontalRatio;

  /// <summary>
  ///   Vertical scaling factor for the shadow.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.OuterShadow.VerticalRatio))]
  public Int32? VerticalRatio
  {
    get => GetProperty(ref _VerticalRatio, GetBackstageElement()?.VerticalRatio);
    set => UpdateField(ref _VerticalRatio, value);
  }
  private Int32? _VerticalRatio;

  /// <summary>
  ///   Horizontal skew of the shadow.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.OuterShadow.HorizontalSkew))]
  public Int32? HorizontalSkew
  {
    get => GetProperty(ref _HorizontalSkew, GetBackstageElement()?.HorizontalSkew);
    set => UpdateField(ref _HorizontalSkew, value);
  }
  private Int32? _HorizontalSkew;

  /// <summary>
  ///   Vertical skew of the shadow.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.OuterShadow.VerticalSkew))]
  public Int32? VerticalSkew
  {
    get => GetProperty(ref _VerticalSkew, GetBackstageElement()?.VerticalSkew);
    set => UpdateField(ref _VerticalSkew, value);
  }
  private Int32? _VerticalSkew;

  /// <summary>
  ///   Alignment of the shadow relative to the object.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.OuterShadow.Alignment))]
  public RectangleAlignment? Alignment
  {
    get => GetProperty(ref _Alignment, GetBackstageElement()?.Alignment);
    set => UpdateField(ref _Alignment, value);
  }
  private RectangleAlignment? _Alignment;

  /// <summary>
  ///   Indicates whether the shadow rotates with the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.OuterShadow.RotateWithShape))]
  public bool? RotateWithShape
  {
    get => GetProperty(ref _RotateWithShape, GetBackstageElement()?.RotateWithShape);
    set => UpdateField(ref _RotateWithShape, value);
  }
  private bool? _RotateWithShape;

  /// <summary>
  ///   Shadow color specified using the RGB color model with percentage values.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ColorType))]
  public ColorType? Color
  {
    get => GetElement<ColorType?, DXD.ColorType>(ref _Color, GetBackstageElement());
    set => UpdateField(ref _Color, value);
  }
  private ColorType? _Color;
}