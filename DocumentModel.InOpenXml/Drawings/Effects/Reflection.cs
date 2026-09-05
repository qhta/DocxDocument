namespace DocumentModel.Drawings;

/// <summary>
///   Represents a reflection effect, including blur, opacity, position, distance, direction, scaling, skew, alignment, and rotation options.
/// </summary>
[OpenXmlType(typeof(DXD.Reflection))]
[DataContract]
[XmlRoot("Reflection", Namespace = "DocumentModel.Drawings")]
public partial class Reflection: ModelElement<DXD.Reflection>
{
  /// <summary>
  ///   Blur radius of the reflection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Reflection.BlurRadius))]
  public Int64? BlurRadius
  {
    get => GetValueProperty<Int64>(ref _BlurRadius, GetBackstageElement()?.BlurRadius);
    set => UpdateField(ref _BlurRadius, value);
  }

  private Int64? _BlurRadius;

  /// <summary>
  ///   Starting opacity of the reflection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Reflection.StartOpacity))]
  public Int32? StartOpacity
  {
    get => GetValueProperty<int>(ref _StartOpacity, GetBackstageElement()?.StartOpacity);
    set => UpdateField(ref _StartOpacity, value);
  }

  private Int32? _StartOpacity;

  /// <summary>
  ///   Starting position of the reflection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Reflection.StartPosition))]
  public Int32? StartPosition
  {
    get => GetValueProperty<int>(ref _StartPosition, GetBackstageElement()?.StartPosition);
    set => UpdateField(ref _StartPosition, value);
  }

  private Int32? _StartPosition;

  /// <summary>
  ///   Ending alpha value of the reflection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Reflection.EndAlpha))]
  public Int32? EndAlpha
  {
    get => GetValueProperty<int>(ref _EndAlpha, GetBackstageElement()?.EndAlpha);
    set => UpdateField(ref _EndAlpha, value);
  }

  private Int32? _EndAlpha;

  /// <summary>
  ///   Ending position of the reflection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Reflection.EndPosition))]
  public Int32? EndPosition
  {
    get => GetValueProperty<int>(ref _EndPosition, GetBackstageElement()?.EndPosition);
    set => UpdateField(ref _EndPosition, value);
  }

  private Int32? _EndPosition;

  /// <summary>
  ///   Distance to offset the reflection from the object.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Reflection.Distance))]
  public Int64? Distance
  {
    get => GetValueProperty<Int64>(ref _Distance, GetBackstageElement()?.Distance);
    set => UpdateField(ref _Distance, value);
  }

  private Int64? _Distance;

  /// <summary>
  ///   Direction angle of the reflection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Reflection.Direction))]
  public Int32? Direction
  {
    get => GetValueProperty<int>(ref _Direction, GetBackstageElement()?.Direction);
    set => UpdateField(ref _Direction, value);
  }

  private Int32? _Direction;

  /// <summary>
  ///   Fade direction of the reflection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Reflection.FadeDirection))]
  public Int32? FadeDirection
  {
    get => GetValueProperty<int>(ref _FadeDirection, GetBackstageElement()?.FadeDirection);
    set => UpdateField(ref _FadeDirection, value);
  }

  private Int32? _FadeDirection;

  /// <summary>
  ///   Horizontal scaling factor for the reflection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Reflection.HorizontalRatio))]
  public Int32? HorizontalRatio
  {
    get => GetValueProperty<int>(ref _HorizontalRatio, GetBackstageElement()?.HorizontalRatio);
    set => UpdateField(ref _HorizontalRatio, value);
  }

  private Int32? _HorizontalRatio;

  /// <summary>
  ///   Vertical scaling factor for the reflection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Reflection.VerticalRatio))]
  public Int32? VerticalRatio
  {
    get => GetValueProperty<int>(ref _VerticalRatio, GetBackstageElement()?.VerticalRatio);
    set => UpdateField(ref _VerticalRatio, value);
  }

  private Int32? _VerticalRatio;

  /// <summary>
  ///   Horizontal skew of the reflection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Reflection.HorizontalSkew))]
  public Int32? HorizontalSkew
  {
    get => GetValueProperty<int>(ref _HorizontalSkew, GetBackstageElement()?.HorizontalSkew);
    set => UpdateField(ref _HorizontalSkew, value);
  }

  private Int32? _HorizontalSkew;

  /// <summary>
  ///   Vertical skew of the reflection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Reflection.VerticalSkew))]
  public Int32? VerticalSkew
  {
    get => GetValueProperty<int>(ref _VerticalSkew, GetBackstageElement()?.VerticalSkew);
    set => UpdateField(ref _VerticalSkew, value);
  }

  private Int32? _VerticalSkew;

  /// <summary>
  ///   Alignment of the reflection relative to the object.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Reflection.Alignment))]
  public RectangleAlignment? Alignment
  {
    get => GetValueProperty<RectangleAlignment>(ref _Alignment, GetBackstageElement()?.Alignment);
    set => UpdateField(ref _Alignment, value);
  }

  private RectangleAlignment? _Alignment;

  /// <summary>
  ///   Indicates whether the reflection rotates with the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Reflection.RotateWithShape))]
  public bool? RotateWithShape
  {
    get => GetValueProperty<bool>(ref _RotateWithShape, GetBackstageElement()?.RotateWithShape);
    set => UpdateField(ref _RotateWithShape, value);
  }

  private bool? _RotateWithShape;
}