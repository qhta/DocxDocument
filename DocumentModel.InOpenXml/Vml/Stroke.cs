namespace DocumentModel.Vml;

/// <summary>
///   Defines the Stroke Class.
/// </summary>
[OpenXmlType(typeof(DXV.Stroke))]
[DataContract]
[XmlRoot("Stroke", Namespace = "DocumentModel.Vml")]
public partial class Stroke: ModelElement<DXV.Stroke>
{
  /// <summary>
  ///   Unique Identifier
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.Id))]
  public string? Id
  {
    get => GetProperty(ref _Id, GetBackstageElement()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private string? _Id;

  /// <summary>
  ///   Stroke Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.On))]
  public bool? On
  {
    get => GetProperty<bool>(ref _On, GetBackstageElement()?.On);
    set => SetProperty(ref _On, value);
  }
  private bool? _On;

  /// <summary>
  ///   Stroke Weight
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.Weight))]
  public string? Weight
  {
    get => GetProperty(ref _Weight, GetBackstageElement()?.Weight);
    set => SetProperty(ref _Weight, value);
  }
  private string? _Weight;

  /// <summary>
  ///   Stroke Color
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.Color))]
  public VmlColor? Color
  {
    get => GetProperty<VmlColor>(ref _Color, GetBackstageElement()?.Color);
    set => SetProperty(ref _Color, value);
  }
  private VmlColor? _Color;

  /// <summary>
  ///   Stroke Opacity
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.Opacity))]
  public string? Opacity
  {
    get => GetProperty(ref _Opacity, GetBackstageElement()?.Opacity);
    set => SetProperty(ref _Opacity, value);
  }
  private string? _Opacity;

  /// <summary>
  ///   Stroke Distance GroupStyle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.LineStyle))]
  public StrokeLineStyle? LineStyle
  {
    get => GetProperty<StrokeLineStyle>(ref _LineStyle, GetBackstageElement()?.LineStyle);
    set => SetProperty(ref _LineStyle, value);
  }
  private StrokeLineStyle? _LineStyle;

  /// <summary>
  ///   Miter Joint Limit
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.Miterlimit))]
  public string? MiterLimit
  {
    get => GetProperty(ref _MiterLimit, GetBackstageElement()?.Miterlimit);
    set => SetProperty(ref _MiterLimit, value);
  }
  private string? _MiterLimit;

  /// <summary>
  ///   Distance End Join GroupStyle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.JoinStyle))]
  public StrokeJoinStyle? JoinStyle
  {
    get => GetProperty<StrokeJoinStyle>(ref _JoinStyle, GetBackstageElement()?.JoinStyle);
    set => SetProperty(ref _JoinStyle, value);
  }
  private StrokeJoinStyle? _JoinStyle;

  /// <summary>
  ///   Distance End Cap
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.EndCap))]
  public StrokeEndCap? EndCap
  {
    get => GetProperty<StrokeEndCap>(ref _EndCap, GetBackstageElement()?.EndCap);
    set => SetProperty(ref _EndCap, value);
  }
  private StrokeEndCap? _EndCap;

  /// <summary>
  ///   Stroke Dash Pattern
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.DashStyle))]
  public string? DashStyle
  {
    get => GetProperty(ref _DashStyle, GetBackstageElement()?.DashStyle);
    set => SetProperty(ref _DashStyle, value);
  }
  private string? _DashStyle;

  /// <summary>
  ///   Stroke Image GroupStyle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.FillType))]
  public StrokeFill? FillType
  {
    get => GetProperty<StrokeFill>(ref _FillType, GetBackstageElement()?.FillType);
    set => SetProperty(ref _FillType, value);
  }
  private StrokeFill? _FillType;

  /// <summary>
  ///   Stroke Image Location
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.Source))]
  public string? Source
  {
    get => GetProperty(ref _Source, GetBackstageElement()?.Source);
    set => SetProperty(ref _Source, value);
  }
  private string? _Source;

  /// <summary>
  ///   Stroke Image Aspect Ratio
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.ImageAspect))]
  public ImageAspectType? ImageAspect
  {
    get => GetProperty<ImageAspectType>(ref _ImageAspect, GetBackstageElement()?.ImageAspect);
    set => SetProperty(ref _ImageAspect, value);
  }
  private ImageAspectType? _ImageAspect;

  /// <summary>
  ///   Stroke Image Size
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.ImageSize))]
  public string? ImageSize
  {
    get => GetProperty(ref _ImageSize, GetBackstageElement()?.ImageSize);
    set => SetProperty(ref _ImageSize, value);
  }
  private string? _ImageSize;

  /// <summary>
  ///   Stoke Image Alignment
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.ImageAlignShape))]
  public bool? ImageAlignShape
  {
    get => GetProperty<bool>(ref _ImageAlignShape, GetBackstageElement()?.ImageAlignShape);
    set => SetProperty(ref _ImageAlignShape, value);
  }
  private bool? _ImageAlignShape;

  /// <summary>
  ///   Stroke Alternate Pattern Color
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.Color2))]
  public VmlColor? Color2
  {
    get => GetProperty<VmlColor>(ref _Color2, GetBackstageElement()?.Color2);
    set => SetProperty(ref _Color2, value);
  }
  private VmlColor? _Color2;

  /// <summary>
  ///   Distance Start Arrowhead
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.StartArrow))]
  public StrokeArrowStyle? StartArrow
  {
    get => GetProperty<StrokeArrowStyle>(ref _StartArrow, GetBackstageElement()?.StartArrow);
    set => SetProperty(ref _StartArrow, value);
  }
  private StrokeArrowStyle? _StartArrow;

  /// <summary>
  ///   Distance Start Arrowhead Width
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.StartArrowWidth))]
  public StrokeArrowWidth? StartArrowWidth
  {
    get => GetProperty<StrokeArrowWidth>(ref _StartArrowWidth, GetBackstageElement()?.StartArrowWidth);
    set => SetProperty(ref _StartArrowWidth, value);
  }
  private StrokeArrowWidth? _StartArrowWidth;

  /// <summary>
  ///   Distance Start Arrowhead Length
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.StartArrowLength))]
  public StrokeArrowLength? StartArrowLength
  {
    get => GetProperty<StrokeArrowLength>(ref _StartArrowLength, GetBackstageElement()?.StartArrowLength);
    set => SetProperty(ref _StartArrowLength, value);
  }
  private StrokeArrowLength? _StartArrowLength;

  /// <summary>
  ///   Distance End Arrowhead
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.EndArrow))]
  public StrokeArrowStyle? EndArrow
  {
    get => GetProperty<StrokeArrowStyle>(ref _EndArrow, GetBackstageElement()?.EndArrow);
    set => SetProperty(ref _EndArrow, value);
  }
  private StrokeArrowStyle? _EndArrow;

  /// <summary>
  ///   Distance End Arrowhead Width
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.EndArrowWidth))]
  public StrokeArrowWidth? EndArrowWidth
  {
    get => GetProperty<StrokeArrowWidth>(ref _EndArrowWidth, GetBackstageElement()?.EndArrowWidth);
    set => SetProperty(ref _EndArrowWidth, value);
  }
  private StrokeArrowWidth? _EndArrowWidth;

  /// <summary>
  ///   Distance End Arrowhead Length
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.EndArrowLength))]
  public StrokeArrowLength? EndArrowLength
  {
    get => GetProperty<StrokeArrowLength>(ref _EndArrowLength, GetBackstageElement()?.EndArrowLength);
    set => SetProperty(ref _EndArrowLength, value);
  }
  private StrokeArrowLength? _EndArrowLength;

  /// <summary>
  ///   Original Image Reference
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.Href))]
  public string? Href
  {
    get => GetProperty(ref _Href, GetBackstageElement()?.Href);
    set => SetProperty(ref _Href, value);
  }
  private string? _Href;

  /// <summary>
  ///   Alternate Image Reference
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.AlternateImageReference))]
  public string? AlternateImageReference
  {
    get => GetProperty(ref _AlternateImageReference, GetBackstageElement()?.AlternateImageReference);
    set => SetProperty(ref _AlternateImageReference, value);
  }
  private string? _AlternateImageReference;

  /// <summary>
  ///   Stroke Title
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.Title))]
  public string? Title
  {
    get => GetProperty(ref _Title, GetBackstageElement()?.Title);
    set => SetProperty(ref _Title, value);
  }
  private string? _Title;

  /// <summary>
  ///   Force Dashed Outline
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.ForceDash))]
  public bool? ForceDash
  {
    get => GetProperty<bool>(ref _ForceDash, GetBackstageElement()?.ForceDash);
    set => SetProperty(ref _ForceDash, value);
  }
  private bool? _ForceDash;

  /// <summary>
  ///   Relationship
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.RelationshipId))]
  public string? RelationshipId
  {
    get => GetProperty(ref _RelationshipId, GetBackstageElement()?.RelationshipId);
    set => SetProperty(ref _RelationshipId, value);
  }
  private string? _RelationshipId;

  /// <summary>
  ///   Inset Border From Path
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.Insetpen))]
  public bool? Insetpen
  {
    get => GetProperty<bool>(ref _Insetpen, GetBackstageElement()?.Insetpen);
    set => SetProperty(ref _Insetpen, value);
  }
  private bool? _Insetpen;

  /// <summary>
  ///   LeftStroke.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.LeftStroke))]
  public StrokeChildType? LeftStroke
  {
    get => GetProperty<StrokeChildType>(ref _LeftStroke, GetBackstageElement()?.LeftStroke);
    set => SetProperty(ref _LeftStroke, value);
  }
  private StrokeChildType? _LeftStroke;

  /// <summary>
  ///   TopStroke.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.TopStroke))]
  public StrokeChildType? TopStroke
  {
    get => GetProperty<StrokeChildType>(ref _TopStroke, GetBackstageElement()?.TopStroke);
    set => SetProperty(ref _TopStroke, value);
  }
  private StrokeChildType? _TopStroke;

  /// <summary>
  ///   RightStroke.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.RightStroke))]
  public StrokeChildType? RightStroke
  {
    get => GetProperty<StrokeChildType>(ref _RightStroke, GetBackstageElement()?.RightStroke);
    set => SetProperty(ref _RightStroke, value);
  }
  private StrokeChildType? _RightStroke;

  /// <summary>
  ///   BottomStroke.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.BottomStroke))]
  public StrokeChildType? BottomStroke
  {
    get => GetProperty<StrokeChildType>(ref _BottomStroke, GetBackstageElement()?.BottomStroke);
    set => SetProperty(ref _BottomStroke, value);
  }
  private StrokeChildType? _BottomStroke;

  /// <summary>
  ///   ColumnStroke.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.ColumnStroke))]
  public StrokeChildType? ColumnStroke
  {
    get => GetProperty<StrokeChildType>(ref _ColumnStroke, GetBackstageElement()?.ColumnStroke);
    set => SetProperty(ref _ColumnStroke, value);
  }
  private StrokeChildType? _ColumnStroke;
}