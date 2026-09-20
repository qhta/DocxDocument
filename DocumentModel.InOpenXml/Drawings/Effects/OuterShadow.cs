namespace DocumentModel.Drawings;
/// <summary>
///   Represents an outer shadow effect, including blur, offset, direction, scaling, skew, alignment, rotation, and color options.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.HslColor</description></item>
/// <item><description>DocumentModel.Drawings.PresetColor</description></item>
/// <item><description>DocumentModel.Drawings.RgbColorModelHex</description></item>
/// <item><description>DocumentModel.Drawings.RgbColorModelPercentage</description></item>
/// <item><description>DocumentModel.Drawings.SchemeColor</description></item>
/// <item><description>DocumentModel.Drawings.SystemColor</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.OuterShadow))]
[DataContract]
[XmlRoot("OuterShadow", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(EffectContainer))]
[ChildOf(typeof(EffectContainerType))]
[ChildOf(typeof(EffectDag))]
[ChildOf(typeof(EffectList))]
public partial class OuterShadow : ModelElement<DXD.OuterShadow>
{
  /// <summary>
  ///   Blur radius of the shadow.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.OuterShadow.BlurRadius))]
  public Int64? BlurRadius
  {
    get => GetProperty(ref _BlurRadius, GetBackstageObject()?.BlurRadius);
    set => SetProperty(ref _BlurRadius, value);
  }
  private Int64? _BlurRadius;

  /// <summary>
  ///   Distance to offset the shadow from the object.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.OuterShadow.Distance))]
  public Int64? Distance
  {
    get => GetProperty(ref _Distance, GetBackstageObject()?.Distance);
    set => SetProperty(ref _Distance, value);
  }
  private Int64? _Distance;

  /// <summary>
  ///   Direction angle of the shadow.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.OuterShadow.Direction))]
  public Int32? Direction
  {
    get => GetProperty(ref _Direction, GetBackstageObject()?.Direction);
    set => SetProperty(ref _Direction, value);
  }
  private Int32? _Direction;

  /// <summary>
  ///   Horizontal scaling factor for the shadow.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.OuterShadow.HorizontalRatio))]
  public Int32? HorizontalRatio
  {
    get => GetProperty(ref _HorizontalRatio, GetBackstageObject()?.HorizontalRatio);
    set => SetProperty(ref _HorizontalRatio, value);
  }
  private Int32? _HorizontalRatio;

  /// <summary>
  ///   Vertical scaling factor for the shadow.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.OuterShadow.VerticalRatio))]
  public Int32? VerticalRatio
  {
    get => GetProperty(ref _VerticalRatio, GetBackstageObject()?.VerticalRatio);
    set => SetProperty(ref _VerticalRatio, value);
  }
  private Int32? _VerticalRatio;

  /// <summary>
  ///   Horizontal skew of the shadow.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.OuterShadow.HorizontalSkew))]
  public Int32? HorizontalSkew
  {
    get => GetProperty(ref _HorizontalSkew, GetBackstageObject()?.HorizontalSkew);
    set => SetProperty(ref _HorizontalSkew, value);
  }
  private Int32? _HorizontalSkew;

  /// <summary>
  ///   Vertical skew of the shadow.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.OuterShadow.VerticalSkew))]
  public Int32? VerticalSkew
  {
    get => GetProperty(ref _VerticalSkew, GetBackstageObject()?.VerticalSkew);
    set => SetProperty(ref _VerticalSkew, value);
  }
  private Int32? _VerticalSkew;

  /// <summary>
  ///   Alignment of the shadow relative to the object.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.OuterShadow.Alignment))]
  public RectangleAlignment? Alignment
  {
    get => GetProperty(ref _Alignment, GetBackstageObject()?.Alignment);
    set => SetProperty(ref _Alignment, value);
  }
  private RectangleAlignment? _Alignment;

  /// <summary>
  ///   Indicates whether the shadow rotates with the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.OuterShadow.RotateWithShape))]
  public bool? RotateWithShape
  {
    get => GetProperty(ref _RotateWithShape, GetBackstageObject()?.RotateWithShape);
    set => SetProperty(ref _RotateWithShape, value);
  }
  private bool? _RotateWithShape;

  /// <summary>
  ///   Shadow color specified using the RGB color model with percentage values.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.HslColor))]
  [OpenXmlElement(typeof(DXD.PresetColor))]
  [OpenXmlElement(typeof(DXD.RgbColorModelHex))]
  [OpenXmlElement(typeof(DXD.RgbColorModelPercentage))]
  [OpenXmlElement(typeof(DXD.SchemeColor))]
  [OpenXmlElement(typeof(DXD.SystemColor))]
  public Color? Color
  {
    get => GetElement(ref _Color, GetBackstageObject(), 
      typeof(DXD.HslColor),
      typeof(DXD.PresetColor),
      typeof(DXD.RgbColorModelHex),
      typeof(DXD.RgbColorModelPercentage),
      typeof(DXD.SchemeColor),
      typeof(DXD.SystemColor));
    set => SetProperty(ref _Color, value);
  }
  private Color? _Color;
}
