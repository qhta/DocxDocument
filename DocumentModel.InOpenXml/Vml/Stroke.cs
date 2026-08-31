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
    get => _Id ??= (string?)GetProperty<string?>(GetBackstageElement()?.Id);
    set => UpdateField(ref _Id, value, nameof(Id));
  }

  private string? _Id;

  /// <summary>
  ///   Stroke Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.On))]
  public bool? On
  {
    get => _On ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.On);
    set => UpdateField(ref _On, value, nameof(On));
  }

  private bool? _On;

  /// <summary>
  ///   Stroke Weight
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.Weight))]
  public string? Weight
  {
    get => _Weight ??= (string?)GetProperty<string?>(GetBackstageElement()?.Weight);
    set => UpdateField(ref _Weight, value, nameof(Weight));
  }

  private string? _Weight;

  /// <summary>
  ///   Stroke Color
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.Color))]
  public VmlColor? Color
  {
    get => _Color ??= (VmlColor?)GetProperty<VmlColor?>(GetBackstageElement()?.Color);
    set => UpdateField(ref _Color, value, nameof(Color));
  }

  private VmlColor? _Color;

  /// <summary>
  ///   Stroke Opacity
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.Opacity))]
  public string? Opacity
  {
    get => _Opacity ??= (string?)GetProperty<string?>(GetBackstageElement()?.Opacity);
    set => UpdateField(ref _Opacity, value, nameof(Opacity));
  }

  private string? _Opacity;

  /// <summary>
  ///   Stroke Distance Style
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.LineStyle))]
  public StrokeLineStyle? LineStyle
  {
    get => _LineStyle ??= (StrokeLineStyle?)GetProperty<StrokeLineStyle?>(GetBackstageElement()?.LineStyle);
    set => UpdateField(ref _LineStyle, value, nameof(LineStyle));
  }

  private StrokeLineStyle? _LineStyle;

  /// <summary>
  ///   Miter Joint Limit
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.Miterlimit))]
  public string? MiterLimit
  {
    get => _MiterLimit ??= (string?)GetProperty<string?>(GetBackstageElement()?.Miterlimit);
    set => UpdateField(ref _MiterLimit, value, nameof(MiterLimit));
  }

  private string? _MiterLimit;

  /// <summary>
  ///   Distance End Join Style
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.JoinStyle))]
  public StrokeJoinStyle? JoinStyle
  {
    get => _JoinStyle ??= (StrokeJoinStyle?)GetProperty<StrokeJoinStyle?>(GetBackstageElement()?.JoinStyle);
    set => UpdateField(ref _JoinStyle, value, nameof(JoinStyle));
  }

  private StrokeJoinStyle? _JoinStyle;

  /// <summary>
  ///   Distance End Cap
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.EndCap))]
  public StrokeEndCap? EndCap
  {
    get => _EndCap ??= (StrokeEndCap?)GetProperty<StrokeEndCap?>(GetBackstageElement()?.EndCap);
    set => UpdateField(ref _EndCap, value, nameof(EndCap));
  }

  private StrokeEndCap? _EndCap;

  /// <summary>
  ///   Stroke Dash Pattern
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.DashStyle))]
  public string? DashStyle
  {
    get => _DashStyle ??= (string?)GetProperty<string?>(GetBackstageElement()?.DashStyle);
    set => UpdateField(ref _DashStyle, value, nameof(DashStyle));
  }

  private string? _DashStyle;

  /// <summary>
  ///   Stroke Image Style
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.FillType))]
  public StrokeFill? FillType
  {
    get => _FillType ??= (StrokeFill?)GetProperty<StrokeFill?>(GetBackstageElement()?.FillType);
    set => UpdateField(ref _FillType, value, nameof(FillType));
  }

  private StrokeFill? _FillType;

  /// <summary>
  ///   Stroke Image Location
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.Source))]
  public string? Source
  {
    get => _Source ??= (string?)GetProperty<string?>(GetBackstageElement()?.Source);
    set => UpdateField(ref _Source, value, nameof(Source));
  }

  private string? _Source;

  /// <summary>
  ///   Stroke Image Aspect Ratio
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.ImageAspect))]
  public ImageAspectType? ImageAspect
  {
    get => _ImageAspect ??= (ImageAspectType?)GetProperty<ImageAspectType?>(GetBackstageElement()?.ImageAspect);
    set => UpdateField(ref _ImageAspect, value, nameof(ImageAspect));
  }

  private ImageAspectType? _ImageAspect;

  /// <summary>
  ///   Stroke Image Size
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.ImageSize))]
  public string? ImageSize
  {
    get => _ImageSize ??= (string?)GetProperty<string?>(GetBackstageElement()?.ImageSize);
    set => UpdateField(ref _ImageSize, value, nameof(ImageSize));
  }

  private string? _ImageSize;

  /// <summary>
  ///   Stoke Image Alignment
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.ImageAlignShape))]
  public bool? ImageAlignShape
  {
    get => _ImageAlignShape ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.ImageAlignShape);
    set => UpdateField(ref _ImageAlignShape, value, nameof(ImageAlignShape));
  }

  private bool? _ImageAlignShape;

  /// <summary>
  ///   Stroke Alternate Pattern Color
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.Color2))]
  public VmlColor? Color2
  {
    get => _Color2 ??= (VmlColor?)GetProperty<VmlColor?>(GetBackstageElement()?.Color2);
    set => UpdateField(ref _Color2, value, nameof(Color2));
  }

  private VmlColor? _Color2;

  /// <summary>
  ///   Distance Start Arrowhead
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.StartArrow))]
  public StrokeArrowStyle? StartArrow
  {
    get => _StartArrow ??= (StrokeArrowStyle?)GetProperty<StrokeArrowStyle?>(GetBackstageElement()?.StartArrow);
    set => UpdateField(ref _StartArrow, value, nameof(StartArrow));
  }

  private StrokeArrowStyle? _StartArrow;

  /// <summary>
  ///   Distance Start Arrowhead Width
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.StartArrowWidth))]
  public StrokeArrowWidth? StartArrowWidth
  {
    get => _StartArrowWidth ??= (StrokeArrowWidth?)GetProperty<StrokeArrowWidth?>(GetBackstageElement()?.StartArrowWidth);
    set => UpdateField(ref _StartArrowWidth, value, nameof(StartArrowWidth));
  }

  private StrokeArrowWidth? _StartArrowWidth;

  /// <summary>
  ///   Distance Start Arrowhead Length
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.StartArrowLength))]
  public StrokeArrowLength? StartArrowLength
  {
    get => _StartArrowLength ??= (StrokeArrowLength?)GetProperty<StrokeArrowLength?>(GetBackstageElement()?.StartArrowLength);
    set => UpdateField(ref _StartArrowLength, value, nameof(StartArrowLength));
  }

  private StrokeArrowLength? _StartArrowLength;

  /// <summary>
  ///   Distance End Arrowhead
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.EndArrow))]
  public StrokeArrowStyle? EndArrow
  {
    get => _EndArrow ??= (StrokeArrowStyle?)GetProperty<StrokeArrowStyle?>(GetBackstageElement()?.EndArrow);
    set => UpdateField(ref _EndArrow, value, nameof(EndArrow));
  }

  private StrokeArrowStyle? _EndArrow;

  /// <summary>
  ///   Distance End Arrowhead Width
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.EndArrowWidth))]
  public StrokeArrowWidth? EndArrowWidth
  {
    get => _EndArrowWidth ??= (StrokeArrowWidth?)GetProperty<StrokeArrowWidth?>(GetBackstageElement()?.EndArrowWidth);
    set => UpdateField(ref _EndArrowWidth, value, nameof(EndArrowWidth));
  }

  private StrokeArrowWidth? _EndArrowWidth;

  /// <summary>
  ///   Distance End Arrowhead Length
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.EndArrowLength))]
  public StrokeArrowLength? EndArrowLength
  {
    get => _EndArrowLength ??= (StrokeArrowLength?)GetProperty<StrokeArrowLength?>(GetBackstageElement()?.EndArrowLength);
    set => UpdateField(ref _EndArrowLength, value, nameof(EndArrowLength));
  }

  private StrokeArrowLength? _EndArrowLength;

  /// <summary>
  ///   Original Image Reference
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.Href))]
  public string? Href
  {
    get => _Href ??= (string?)GetProperty<string?>(GetBackstageElement()?.Href);
    set => UpdateField(ref _Href, value, nameof(Href));
  }

  private string? _Href;

  /// <summary>
  ///   Alternate Image Reference
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.AlternateImageReference))]
  public string? AlternateImageReference
  {
    get => _AlternateImageReference ??= (string?)GetProperty<string?>(GetBackstageElement()?.AlternateImageReference);
    set => UpdateField(ref _AlternateImageReference, value, nameof(AlternateImageReference));
  }

  private string? _AlternateImageReference;

  /// <summary>
  ///   Stroke Title
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.Title))]
  public string? Title
  {
    get => _Title ??= (string?)GetProperty<string?>(GetBackstageElement()?.Title);
    set => UpdateField(ref _Title, value, nameof(Title));
  }

  private string? _Title;

  /// <summary>
  ///   Force Dashed Outline
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.ForceDash))]
  public bool? ForceDash
  {
    get => _ForceDash ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.ForceDash);
    set => UpdateField(ref _ForceDash, value, nameof(ForceDash));
  }

  private bool? _ForceDash;

  /// <summary>
  ///   Relationship
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.RelationshipId))]
  public string? RelationshipId
  {
    get => _RelationshipId ??= (string?)GetProperty<string?>(GetBackstageElement()?.RelationshipId);
    set => UpdateField(ref _RelationshipId, value, nameof(RelationshipId));
  }

  private string? _RelationshipId;

  /// <summary>
  ///   Inset Border From Path
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.Insetpen))]
  public bool? Insetpen
  {
    get => _Insetpen ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.Insetpen);
    set => UpdateField(ref _Insetpen, value, nameof(Insetpen));
  }

  private bool? _Insetpen;

  /// <summary>
  ///   LeftStroke.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.LeftStroke))]
  public StrokeChildType? LeftStroke
  {
    get => _LeftStroke ??= (StrokeChildType?)GetProperty<StrokeChildType?>(GetBackstageElement()?.LeftStroke);
    set => UpdateField(ref _LeftStroke, value, nameof(LeftStroke));
  }

  private StrokeChildType? _LeftStroke;

  /// <summary>
  ///   TopStroke.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.TopStroke))]
  public StrokeChildType? TopStroke
  {
    get => _TopStroke ??= (StrokeChildType?)GetProperty<StrokeChildType?>(GetBackstageElement()?.TopStroke);
    set => UpdateField(ref _TopStroke, value, nameof(TopStroke));
  }

  private StrokeChildType? _TopStroke;

  /// <summary>
  ///   RightStroke.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.RightStroke))]
  public StrokeChildType? RightStroke
  {
    get => _RightStroke ??= (StrokeChildType?)GetProperty<StrokeChildType?>(GetBackstageElement()?.RightStroke);
    set => UpdateField(ref _RightStroke, value, nameof(RightStroke));
  }

  private StrokeChildType? _RightStroke;

  /// <summary>
  ///   BottomStroke.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.BottomStroke))]
  public StrokeChildType? BottomStroke
  {
    get => _BottomStroke ??= (StrokeChildType?)GetProperty<StrokeChildType?>(GetBackstageElement()?.BottomStroke);
    set => UpdateField(ref _BottomStroke, value, nameof(BottomStroke));
  }

  private StrokeChildType? _BottomStroke;

  /// <summary>
  ///   ColumnStroke.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Stroke.ColumnStroke))]
  public StrokeChildType? ColumnStroke
  {
    get => _ColumnStroke ??= (StrokeChildType?)GetProperty<StrokeChildType?>(GetBackstageElement()?.ColumnStroke);
    set => UpdateField(ref _ColumnStroke, value, nameof(ColumnStroke));
  }

  private StrokeChildType? _ColumnStroke;
}