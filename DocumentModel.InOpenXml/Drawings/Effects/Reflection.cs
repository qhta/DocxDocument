namespace DocumentModel.Drawings;

/// <summary>
///   Represents a reflection effect, including blur, opacity, position, distance, direction, scaling, skew, alignment, and rotation options.
/// </summary>
[OpenXmlType(typeof(DXD.Reflection))]
[DataContract]
[XmlRoot("Reflection", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(EffectContainer))]
[ChildOf(typeof(EffectContainerType))]
[ChildOf(typeof(EffectDag))]
[ChildOf(typeof(EffectList))]
public partial class Reflection: ModelElement<DXD.Reflection>
{
  /// <summary>
  ///   Blur radius of the reflection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Reflection.BlurRadius))]
  public Int64? BlurRadius
  {
    get => GetProperty<Int64>(ref _BlurRadius, GetBackstageObject()?.BlurRadius);
    set => SetProperty(ref _BlurRadius, value);
  }
  private Int64? _BlurRadius;

  /// <summary>
  ///   Starting opacity of the reflection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Reflection.StartOpacity))]
  public Int32? StartOpacity
  {
    get => GetProperty<int>(ref _StartOpacity, GetBackstageObject()?.StartOpacity);
    set => SetProperty(ref _StartOpacity, value);
  }
  private Int32? _StartOpacity;

  /// <summary>
  ///   Starting position of the reflection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Reflection.StartPosition))]
  public Int32? StartPosition
  {
    get => GetProperty<int>(ref _StartPosition, GetBackstageObject()?.StartPosition);
    set => SetProperty(ref _StartPosition, value);
  }
  private Int32? _StartPosition;

  /// <summary>
  ///   Ending alpha value of the reflection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Reflection.EndAlpha))]
  public Int32? EndAlpha
  {
    get => GetProperty<int>(ref _EndAlpha, GetBackstageObject()?.EndAlpha);
    set => SetProperty(ref _EndAlpha, value);
  }
  private Int32? _EndAlpha;

  /// <summary>
  ///   Ending position of the reflection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Reflection.EndPosition))]
  public Int32? EndPosition
  {
    get => GetProperty<int>(ref _EndPosition, GetBackstageObject()?.EndPosition);
    set => SetProperty(ref _EndPosition, value);
  }
  private Int32? _EndPosition;

  /// <summary>
  ///   Distance to offset the reflection from the object.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Reflection.Distance))]
  public Int64? Distance
  {
    get => GetProperty<Int64>(ref _Distance, GetBackstageObject()?.Distance);
    set => SetProperty(ref _Distance, value);
  }
  private Int64? _Distance;

  /// <summary>
  ///   Direction angle of the reflection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Reflection.Direction))]
  public Int32? Direction
  {
    get => GetProperty<int>(ref _Direction, GetBackstageObject()?.Direction);
    set => SetProperty(ref _Direction, value);
  }
  private Int32? _Direction;

  /// <summary>
  ///   Fade direction of the reflection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Reflection.FadeDirection))]
  public Int32? FadeDirection
  {
    get => GetProperty<int>(ref _FadeDirection, GetBackstageObject()?.FadeDirection);
    set => SetProperty(ref _FadeDirection, value);
  }
  private Int32? _FadeDirection;

  /// <summary>
  ///   Horizontal scaling factor for the reflection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Reflection.HorizontalRatio))]
  public Int32? HorizontalRatio
  {
    get => GetProperty<int>(ref _HorizontalRatio, GetBackstageObject()?.HorizontalRatio);
    set => SetProperty(ref _HorizontalRatio, value);
  }
  private Int32? _HorizontalRatio;

  /// <summary>
  ///   Vertical scaling factor for the reflection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Reflection.VerticalRatio))]
  public Int32? VerticalRatio
  {
    get => GetProperty<int>(ref _VerticalRatio, GetBackstageObject()?.VerticalRatio);
    set => SetProperty(ref _VerticalRatio, value);
  }
  private Int32? _VerticalRatio;

  /// <summary>
  ///   Horizontal skew of the reflection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Reflection.HorizontalSkew))]
  public Int32? HorizontalSkew
  {
    get => GetProperty<int>(ref _HorizontalSkew, GetBackstageObject()?.HorizontalSkew);
    set => SetProperty(ref _HorizontalSkew, value);
  }
  private Int32? _HorizontalSkew;

  /// <summary>
  ///   Vertical skew of the reflection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Reflection.VerticalSkew))]
  public Int32? VerticalSkew
  {
    get => GetProperty<int>(ref _VerticalSkew, GetBackstageObject()?.VerticalSkew);
    set => SetProperty(ref _VerticalSkew, value);
  }
  private Int32? _VerticalSkew;

  /// <summary>
  ///   Alignment of the reflection relative to the object.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Reflection.Alignment))]
  public RectangleAlignment? Alignment
  {
    get => GetProperty<RectangleAlignment>(ref _Alignment, GetBackstageObject()?.Alignment);
    set => SetProperty(ref _Alignment, value);
  }
  private RectangleAlignment? _Alignment;

  /// <summary>
  ///   Indicates whether the reflection rotates with the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Reflection.RotateWithShape))]
  public bool? RotateWithShape
  {
    get => GetProperty<bool>(ref _RotateWithShape, GetBackstageObject()?.RotateWithShape);
    set => SetProperty(ref _RotateWithShape, value);
  }
  private bool? _RotateWithShape;
}