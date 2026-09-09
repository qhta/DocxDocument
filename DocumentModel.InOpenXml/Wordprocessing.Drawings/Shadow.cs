namespace DocumentModel.Wordprocessing.Drawings;
/// <summary>
///   Represents the Office 2010+ advanced shadow effect for text runs in WordprocessingML documents.
///   This class provides comprehensive shadow effect capabilities, including blur, distance, direction, scaling, skewing, alignment, and color options, enabling sophisticated shadow rendering for text.
/// </summary>
[OpenXmlType(typeof(DXO10W.Shadow))]
[DataContract]
[XmlRoot("Shadow", Namespace = "DocumentModel.Wordprocessing.Drawings")]
public partial class Shadow : ModelElement<DXO10W.Shadow>
{
  /// <summary>
  ///   Blur radius for the shadow effect, specified in EMUs. Larger values create a softer shadow edge.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Shadow.BlurRadius))]
  public long? BlurRadius
  {
    get => GetProperty(ref _BlurRadius, GetBackstageElement()?.BlurRadius);
    set => SetProperty(ref _BlurRadius, value);
  }
  private long? _BlurRadius;

  /// <summary>
  ///   Distance of the shadow from the text, specified in EMUs. Creates the perception of depth or elevation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Shadow.DistanceFromText))]
  public long? DistanceFromText
  {
    get => GetProperty(ref _DistanceFromText, GetBackstageElement()?.DistanceFromText);
    set => SetProperty(ref _DistanceFromText, value);
  }
  private long? _DistanceFromText;

  /// <summary>
  ///   Direction angle of the shadow, measured in 60,000ths of a degree. Determines the direction from the text to the shadow.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Shadow.DirectionAngle))]
  public int? DirectionAngle
  {
    get => GetProperty(ref _DirectionAngle, GetBackstageElement()?.DirectionAngle);
    set => SetProperty(ref _DirectionAngle, value);
  }
  private int? _DirectionAngle;

  /// <summary>
  ///   Horizontal scaling factor for the shadow, as a percentage in thousands. Affects the shadow's width relative to the text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Shadow.HorizontalScalingFactor))]
  public int? HorizontalScalingFactor
  {
    get => GetProperty(ref _HorizontalScalingFactor, GetBackstageElement()?.HorizontalScalingFactor);
    set => SetProperty(ref _HorizontalScalingFactor, value);
  }
  private int? _HorizontalScalingFactor;

  /// <summary>
  ///   Vertical scaling factor for the shadow, as a percentage in thousands. Affects the shadow's height relative to the text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Shadow.VerticalScalingFactor))]
  public int? VerticalScalingFactor
  {
    get => GetProperty(ref _VerticalScalingFactor, GetBackstageElement()?.VerticalScalingFactor);
    set => SetProperty(ref _VerticalScalingFactor, value);
  }
  private int? _VerticalScalingFactor;

  /// <summary>
  ///   Horizontal skew angle for the shadow, in 60,000ths of a degree. Positive values skew right, negative skew left.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Shadow.HorizontalSkewAngle))]
  public int? HorizontalSkewAngle
  {
    get => GetProperty(ref _HorizontalSkewAngle, GetBackstageElement()?.HorizontalSkewAngle);
    set => SetProperty(ref _HorizontalSkewAngle, value);
  }
  private int? _HorizontalSkewAngle;

  /// <summary>
  ///   Vertical skew angle for the shadow, in 60,000ths of a degree. Positive values skew upward, negative downward.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Shadow.VerticalSkewAngle))]
  public int? VerticalSkewAngle
  {
    get => GetProperty(ref _VerticalSkewAngle, GetBackstageElement()?.VerticalSkewAngle);
    set => SetProperty(ref _VerticalSkewAngle, value);
  }
  private int? _VerticalSkewAngle;

  /// <summary>
  ///   Alignment of the shadow relative to the text bounds. Determines the anchor point for shadow transformations.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Shadow.Alignment))]
  public DMD.RectangleAlignment? Alignment
  {
    get => GetProperty(ref _Alignment, GetBackstageElement()?.Alignment);
    set => SetProperty(ref _Alignment, value);
  }
  private DMD.RectangleAlignment? _Alignment;

  /// <summary>
  ///   Shadow color using RGB hexadecimal notation (e.g., "000000" for black). Mutually exclusive with SchemeColor.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.RgbColorModelHex))]
  public RgbColorHex? RgbColor
  {
    get => GetElement<RgbColorHex?, DXD.RgbColorModelHex>(ref _RgbColor, GetBackstageElement());
    set => SetProperty(ref _RgbColor, value);
  }
  private RgbColorHex? _RgbColor;

  /// <summary>
  ///   Shadow color using a theme color scheme. Mutually exclusive with RgbColor.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Shadow.SchemeColor))]
  public SchemeColor? SchemeColor
  {
    get => GetProperty(ref _SchemeColor, GetBackstageElement()?.SchemeColor);
    set => SetProperty(ref _SchemeColor, value);
  }
  private SchemeColor? _SchemeColor;
}