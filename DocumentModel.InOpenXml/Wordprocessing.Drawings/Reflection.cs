using DocumentModel.Drawings;

namespace DocumentModel.Wordprocessing.Drawings;

/// <summary>
/// Represents the reflection effect applied to a drawing element in a Wordprocessing document.
/// This class provides properties for configuring blur radius, opacity, position, distance, direction, scaling, skew, and alignment, enabling advanced visual effects for graphical objects.
/// </summary>
[OpenXmlType(typeof(DXO10W.Reflection))]
[DataContract]
[XmlRoot("Reflection", Namespace = "DocumentModel.Wordprocessing.Drawings")]
public partial class Reflection: ModelElement<DXO10W.Reflection>, IDrawingProperty
{
  /// <summary>
  /// The blur radius of the reflection, specified in EMUs (English Metric Units), determining the softness of the reflected image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Reflection.BlurRadius))]
  public Int64? BlurRadius
  {
    get => GetValueProperty<Int64>(ref _BlurRadius, GetBackstageElement()?.BlurRadius);
    set => UpdateField(ref _BlurRadius, value);
  }

  private Int64? _BlurRadius;

  /// <summary>
  /// The starting opacity of the reflection, specified as a percentage, controlling the transparency at the beginning of the reflection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Reflection.StartingOpacity))]
  public Int32? StartingOpacity
  {
    get => GetValueProperty<int>(ref _StartingOpacity, GetBackstageElement()?.StartingOpacity);
    set => UpdateField(ref _StartingOpacity, value);
  }

  private Int32? _StartingOpacity;

  /// <summary>
  /// The start position of the reflection, indicating where the reflection effect begins relative to the object.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Reflection.StartPosition))]
  public Int32? StartPosition
  {
    get => GetValueProperty<int>(ref _StartPosition, GetBackstageElement()?.StartPosition);
    set => UpdateField(ref _StartPosition, value);
  }

  private Int32? _StartPosition;

  /// <summary>
  /// The ending opacity of the reflection, specified as a percentage, controlling the transparency at the end of the reflection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Reflection.EndingOpacity))]
  public Int32? EndingOpacity
  {
    get => GetValueProperty<int>(ref _EndingOpacity, GetBackstageElement()?.EndingOpacity);
    set => UpdateField(ref _EndingOpacity, value);
  }

  private Int32? _EndingOpacity;

  /// <summary>
  /// The end position of the reflection, indicating where the reflection effect ends relative to the object.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Reflection.EndPosition))]
  public Int32? EndPosition
  {
    get => GetValueProperty<int>(ref _EndPosition, GetBackstageElement()?.EndPosition);
    set => UpdateField(ref _EndPosition, value);
  }

  private Int32? _EndPosition;

  /// <summary>
  /// The distance from the text or object to the start of the reflection, specified in EMUs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Reflection.DistanceFromText))]
  public Int64? DistanceFromText
  {
    get => GetValueProperty<Int64>(ref _DistanceFromText, GetBackstageElement()?.DistanceFromText);
    set => UpdateField(ref _DistanceFromText, value);
  }

  private Int64? _DistanceFromText;

  /// <summary>
  /// The direction angle of the reflection, specified in degrees, determining the orientation of the reflection effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Reflection.DirectionAngle))]
  public Int32? DirectionAngle
  {
    get => GetValueProperty<int>(ref _DirectionAngle, GetBackstageElement()?.DirectionAngle);
    set => UpdateField(ref _DirectionAngle, value);
  }

  private Int32? _DirectionAngle;

  /// <summary>
  /// The fade direction of the reflection, specifying the direction in which the reflection fades out.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Reflection.FadeDirection))]
  public Int32? FadeDirection
  {
    get => GetValueProperty<int>(ref _FadeDirection, GetBackstageElement()?.FadeDirection);
    set => UpdateField(ref _FadeDirection, value);
  }

  private Int32? _FadeDirection;

  /// <summary>
  /// The horizontal scaling factor for the reflection, controlling the width of the reflected image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Reflection.HorizontalScalingFactor))]
  public Int32? HorizontalScalingFactor
  {
    get => GetValueProperty<int>(ref _HorizontalScalingFactor, GetBackstageElement()?.HorizontalScalingFactor);
    set => UpdateField(ref _HorizontalScalingFactor, value);
  }

  private Int32? _HorizontalScalingFactor;

  /// <summary>
  /// The vertical scaling factor for the reflection, controlling the height of the reflected image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Reflection.VerticalScalingFactor))]
  public Int32? VerticalScalingFactor
  {
    get => GetValueProperty<int>(ref _VerticalScalingFactor, GetBackstageElement()?.VerticalScalingFactor);
    set => UpdateField(ref _VerticalScalingFactor, value);
  }

  private Int32? _VerticalScalingFactor;

  /// <summary>
  /// The horizontal skew angle for the reflection, specified in degrees, distorting the reflection horizontally.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Reflection.HorizontalSkewAngle))]
  public Int32? HorizontalSkewAngle
  {
    get => GetValueProperty<int>(ref _HorizontalSkewAngle, GetBackstageElement()?.HorizontalSkewAngle);
    set => UpdateField(ref _HorizontalSkewAngle, value);
  }

  private Int32? _HorizontalSkewAngle;

  /// <summary>
  /// The vertical skew angle for the reflection, specified in degrees, distorting the reflection vertically.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Reflection.VerticalSkewAngle))]
  public Int32? VerticalSkewAngle
  {
    get => GetValueProperty<int>(ref _VerticalSkewAngle, GetBackstageElement()?.VerticalSkewAngle);
    set => UpdateField(ref _VerticalSkewAngle, value);
  }

  private Int32? _VerticalSkewAngle;

  /// <summary>
  /// The alignment of the reflection within the bounding rectangle, specifying how the reflection is positioned relative to the object.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Reflection.Alignment))]
  public RectangleAlignment? Alignment
  {
    get => GetValueProperty<RectangleAlignment>(ref _Alignment, GetBackstageElement()?.Alignment);
    set => UpdateField(ref _Alignment, value);
  }

  private RectangleAlignment? _Alignment;
}