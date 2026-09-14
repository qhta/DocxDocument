using DocumentModel.Drawings;

namespace DocumentModel.Wordprocessing.Drawings;

/// <summary>
/// Represents the reflection effect applied to a drawing element in a Wordprocessing document.
/// This class provides properties for configuring blur radius, opacity, position, distance, direction, scaling, skew, and alignment, enabling advanced visual effects for graphical objects.
/// </summary>
[OpenXmlType(typeof(DXO10W.Reflection))]
[DataContract]
[XmlRoot("Reflection", Namespace = "DocumentModel.Wordprocessing.Drawings")]
[ChildOf(typeof(DMW.ParagraphMarkRunProperties))]
[ChildOf(typeof(DMW.PreviousParagraphMarkRunProperties))]
[ChildOf(typeof(DMW.PreviousRunProperties))]
[ChildOf(typeof(DMW.RunProperties))]
[ChildOf(typeof(DMW.TableStyleRunProperties))]
public partial class Reflection: ModelElement<DXO10W.Reflection>, IDrawingProperty
{
  /// <summary>
  /// The blur radius of the reflection, specified in EMUs (English Metric Units), determining the softness of the reflected image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Reflection.BlurRadius))]
  public Int64? BlurRadius
  {
    get => GetProperty<Int64>(ref _BlurRadius, GetBackstageObject()?.BlurRadius);
    set => SetProperty(ref _BlurRadius, value);
  }
  private Int64? _BlurRadius;

  /// <summary>
  /// The starting opacity of the reflection, specified as a percentage, controlling the transparency at the beginning of the reflection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Reflection.StartingOpacity))]
  public Int32? StartingOpacity
  {
    get => GetProperty<int>(ref _StartingOpacity, GetBackstageObject()?.StartingOpacity);
    set => SetProperty(ref _StartingOpacity, value);
  }
  private Int32? _StartingOpacity;

  /// <summary>
  /// The start position of the reflection, indicating where the reflection effect begins relative to the object.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Reflection.StartPosition))]
  public Int32? StartPosition
  {
    get => GetProperty<int>(ref _StartPosition, GetBackstageObject()?.StartPosition);
    set => SetProperty(ref _StartPosition, value);
  }
  private Int32? _StartPosition;

  /// <summary>
  /// The ending opacity of the reflection, specified as a percentage, controlling the transparency at the end of the reflection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Reflection.EndingOpacity))]
  public Int32? EndingOpacity
  {
    get => GetProperty<int>(ref _EndingOpacity, GetBackstageObject()?.EndingOpacity);
    set => SetProperty(ref _EndingOpacity, value);
  }
  private Int32? _EndingOpacity;

  /// <summary>
  /// The end position of the reflection, indicating where the reflection effect ends relative to the object.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Reflection.EndPosition))]
  public Int32? EndPosition
  {
    get => GetProperty<int>(ref _EndPosition, GetBackstageObject()?.EndPosition);
    set => SetProperty(ref _EndPosition, value);
  }
  private Int32? _EndPosition;

  /// <summary>
  /// The distance from the text or object to the start of the reflection, specified in EMUs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Reflection.DistanceFromText))]
  public Int64? DistanceFromText
  {
    get => GetProperty<Int64>(ref _DistanceFromText, GetBackstageObject()?.DistanceFromText);
    set => SetProperty(ref _DistanceFromText, value);
  }
  private Int64? _DistanceFromText;

  /// <summary>
  /// The direction angle of the reflection, specified in degrees, determining the orientation of the reflection effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Reflection.DirectionAngle))]
  public Int32? DirectionAngle
  {
    get => GetProperty<int>(ref _DirectionAngle, GetBackstageObject()?.DirectionAngle);
    set => SetProperty(ref _DirectionAngle, value);
  }
  private Int32? _DirectionAngle;

  /// <summary>
  /// The fade direction of the reflection, specifying the direction in which the reflection fades out.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Reflection.FadeDirection))]
  public Int32? FadeDirection
  {
    get => GetProperty<int>(ref _FadeDirection, GetBackstageObject()?.FadeDirection);
    set => SetProperty(ref _FadeDirection, value);
  }
  private Int32? _FadeDirection;

  /// <summary>
  /// The horizontal scaling factor for the reflection, controlling the width of the reflected image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Reflection.HorizontalScalingFactor))]
  public Int32? HorizontalScalingFactor
  {
    get => GetProperty<int>(ref _HorizontalScalingFactor, GetBackstageObject()?.HorizontalScalingFactor);
    set => SetProperty(ref _HorizontalScalingFactor, value);
  }
  private Int32? _HorizontalScalingFactor;

  /// <summary>
  /// The vertical scaling factor for the reflection, controlling the height of the reflected image.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Reflection.VerticalScalingFactor))]
  public Int32? VerticalScalingFactor
  {
    get => GetProperty<int>(ref _VerticalScalingFactor, GetBackstageObject()?.VerticalScalingFactor);
    set => SetProperty(ref _VerticalScalingFactor, value);
  }
  private Int32? _VerticalScalingFactor;

  /// <summary>
  /// The horizontal skew angle for the reflection, specified in degrees, distorting the reflection horizontally.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Reflection.HorizontalSkewAngle))]
  public Int32? HorizontalSkewAngle
  {
    get => GetProperty<int>(ref _HorizontalSkewAngle, GetBackstageObject()?.HorizontalSkewAngle);
    set => SetProperty(ref _HorizontalSkewAngle, value);
  }
  private Int32? _HorizontalSkewAngle;

  /// <summary>
  /// The vertical skew angle for the reflection, specified in degrees, distorting the reflection vertically.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Reflection.VerticalSkewAngle))]
  public Int32? VerticalSkewAngle
  {
    get => GetProperty<int>(ref _VerticalSkewAngle, GetBackstageObject()?.VerticalSkewAngle);
    set => SetProperty(ref _VerticalSkewAngle, value);
  }
  private Int32? _VerticalSkewAngle;

  /// <summary>
  /// The alignment of the reflection within the bounding rectangle, specifying how the reflection is positioned relative to the object.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Reflection.Alignment))]
  public RectangleAlignment? Alignment
  {
    get => GetProperty<RectangleAlignment>(ref _Alignment, GetBackstageObject()?.Alignment);
    set => SetProperty(ref _Alignment, value);
  }
  private RectangleAlignment? _Alignment;
}