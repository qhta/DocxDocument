namespace DocumentModel.Vml;

/// <summary>
///   Defines the StrokeChildType Class.
/// </summary>
[OpenXmlType(typeof(DXVO.StrokeChildType))]
[DataContract]
[XmlRoot("StrokeChildType", Namespace = "DocumentModel.Vml")]
public partial class StrokeChildType: ModelElement<DXVO.StrokeChildType>
{
  /// <summary>
  ///   VML Extension Handling Behavior
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.Extension))]
  public ExtensionHandlingBehavior? Extension
  {
    get => GetValueProperty<ExtensionHandlingBehavior>(ref _Extension, GetBackstageElement()?.Extension);
    set => UpdateField(ref _Extension, value);
  }

  private ExtensionHandlingBehavior? _Extension;

  /// <summary>
  ///   Stroke Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.On))]
  public bool? On
  {
    get => GetValueProperty<bool>(ref _On, GetBackstageElement()?.On);
    set => UpdateField(ref _On, value);
  }

  private bool? _On;

  /// <summary>
  ///   Stroke Weight
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.Weight))]
  public string? Weight
  {
    get => GetStringProperty(ref _Weight, GetBackstageElement()?.Weight);
    set => UpdateStringField(ref _Weight, value);
  }

  private string? _Weight;

  /// <summary>
  ///   Stroke Color
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.Color))]
  public VmlColor? Color
  {
    get => GetProperty<VmlColor>(ref _Color, GetBackstageElement()?.Color);
    set => UpdateField(ref _Color, value);
  }

  private VmlColor? _Color;

  /// <summary>
  ///   Stroke Alternate Pattern Color
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.Color2))]
  public VmlColor? Color2
  {
    get => GetProperty<VmlColor>(ref _Color2, GetBackstageElement()?.Color2);
    set => UpdateField(ref _Color2, value);
  }

  private VmlColor? _Color2;

  /// <summary>
  ///   Stroke Opacity
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.Opacity))]
  public string? Opacity
  {
    get => GetStringProperty(ref _Opacity, GetBackstageElement()?.Opacity);
    set => UpdateStringField(ref _Opacity, value);
  }

  private string? _Opacity;

  /// <summary>
  ///   Stroke Distance GroupStyle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.LineStyle))]
  public StrokeLineStyle? LineStyle
  {
    get => GetValueProperty<StrokeLineStyle>(ref _LineStyle, GetBackstageElement()?.LineStyle);
    set => UpdateField(ref _LineStyle, value);
  }

  private StrokeLineStyle? _LineStyle;

  /// <summary>
  ///   Miter Joint Limit
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.MiterLimit))]
  public Decimal? MiterLimit
  {
    get => GetValueProperty<Decimal>(ref _MiterLimit, GetBackstageElement()?.MiterLimit);
    set => UpdateField(ref _MiterLimit, value);
  }

  private Decimal? _MiterLimit;

  /// <summary>
  ///   Distance End Join GroupStyle)
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.JoinStyle))]
  public StrokeJoinStyle? JoinStyle
  {
    get => GetValueProperty<StrokeJoinStyle>(ref _JoinStyle, GetBackstageElement()?.JoinStyle);
    set => UpdateField(ref _JoinStyle, value);
  }

  private StrokeJoinStyle? _JoinStyle;

  /// <summary>
  ///   Distance End Cap
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.EndCap))]
  public StrokeEndCap? EndCap
  {
    get => GetValueProperty<StrokeEndCap>(ref _EndCap, GetBackstageElement()?.EndCap);
    set => UpdateField(ref _EndCap, value);
  }

  private StrokeEndCap? _EndCap;

  /// <summary>
  ///   Stroke Dash Pattern
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.DashStyle))]
  public string? DashStyle
  {
    get => GetStringProperty(ref _DashStyle, GetBackstageElement()?.DashStyle);
    set => UpdateStringField(ref _DashStyle, value);
  }

  private string? _DashStyle;

  /// <summary>
  ///   Inset Border From Path
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.InsetPen))]
  public bool? InsetPen
  {
    get => GetValueProperty<bool>(ref _InsetPen, GetBackstageElement()?.InsetPen);
    set => UpdateField(ref _InsetPen, value);
  }

  private bool? _InsetPen;

  /// <summary>
  ///   Stroke Image GroupStyle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.FillType))]
  public FillType? FillType
  {
    get => GetValueProperty<FillType>(ref _FillType, GetBackstageElement()?.FillType);
    set => UpdateField(ref _FillType, value);
  }

  private FillType? _FillType;

  /// <summary>
  ///   Stroke Image Location
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.Source))]
  public string? Source
  {
    get => GetStringProperty(ref _Source, GetBackstageElement()?.Source);
    set => UpdateStringField(ref _Source, value);
  }

  private string? _Source;

  /// <summary>
  ///   Stroke Image Aspect Ratio
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.ImageAspect))]
  public ImageAspectType? ImageAspect
  {
    get => GetValueProperty<ImageAspectType>(ref _ImageAspect, GetBackstageElement()?.ImageAspect);
    set => UpdateField(ref _ImageAspect, value);
  }

  private ImageAspectType? _ImageAspect;

  /// <summary>
  ///   Stroke Image Size
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.ImageSize))]
  public string? ImageSize
  {
    get => GetStringProperty(ref _ImageSize, GetBackstageElement()?.ImageSize);
    set => UpdateStringField(ref _ImageSize, value);
  }

  private string? _ImageSize;

  /// <summary>
  ///   Stoke Image Alignment
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.ImageAlignShape))]
  public bool? ImageAlignShape
  {
    get => GetValueProperty<bool>(ref _ImageAlignShape, GetBackstageElement()?.ImageAlignShape);
    set => UpdateField(ref _ImageAlignShape, value);
  }

  private bool? _ImageAlignShape;

  /// <summary>
  ///   Distance Start Arrowhead
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.StartArrow))]
  public StrokeArrowStyle? StartArrow
  {
    get => GetValueProperty<StrokeArrowStyle>(ref _StartArrow, GetBackstageElement()?.StartArrow);
    set => UpdateField(ref _StartArrow, value);
  }

  private StrokeArrowStyle? _StartArrow;

  /// <summary>
  ///   Distance Start Arrowhead Width
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.StartArrowWidth))]
  public StrokeArrowWidth? StartArrowWidth
  {
    get => GetValueProperty<StrokeArrowWidth>(ref _StartArrowWidth, GetBackstageElement()?.StartArrowWidth);
    set => UpdateField(ref _StartArrowWidth, value);
  }

  private StrokeArrowWidth? _StartArrowWidth;

  /// <summary>
  ///   Distance Start Arrowhead Length
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.StartArrowLength))]
  public StrokeArrowLength? StartArrowLength
  {
    get => GetValueProperty<StrokeArrowLength>(ref _StartArrowLength, GetBackstageElement()?.StartArrowLength);
    set => UpdateField(ref _StartArrowLength, value);
  }

  private StrokeArrowLength? _StartArrowLength;

  /// <summary>
  ///   Distance End Arrowhead
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.EndArrow))]
  public StrokeArrowStyle? EndArrow
  {
    get => GetValueProperty<StrokeArrowStyle>(ref _EndArrow, GetBackstageElement()?.EndArrow);
    set => UpdateField(ref _EndArrow, value);
  }

  private StrokeArrowStyle? _EndArrow;

  /// <summary>
  ///   Distance End Arrowhead Width
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.EndArrowWidth))]
  public StrokeArrowWidth? EndArrowWidth
  {
    get => GetValueProperty<StrokeArrowWidth>(ref _EndArrowWidth, GetBackstageElement()?.EndArrowWidth);
    set => UpdateField(ref _EndArrowWidth, value);
  }

  private StrokeArrowWidth? _EndArrowWidth;

  /// <summary>
  ///   Distance End Arrowhead Length
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.EndArrowLength))]
  public StrokeArrowLength? EndArrowLength
  {
    get => GetValueProperty<StrokeArrowLength>(ref _EndArrowLength, GetBackstageElement()?.EndArrowLength);
    set => UpdateField(ref _EndArrowLength, value);
  }

  private StrokeArrowLength? _EndArrowLength;

  /// <summary>
  ///   Original Image Reference
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.Href))]
  public string? Href
  {
    get => GetStringProperty(ref _Href, GetBackstageElement()?.Href);
    set => UpdateStringField(ref _Href, value);
  }

  private string? _Href;

  /// <summary>
  ///   Alternate Image Reference
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.AlternateImageReference))]
  public string? AlternateImageReference
  {
    get => GetStringProperty(ref _AlternateImageReference, GetBackstageElement()?.AlternateImageReference);
    set => UpdateStringField(ref _AlternateImageReference, value);
  }

  private string? _AlternateImageReference;

  /// <summary>
  ///   Stroke Title
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.Title))]
  public string? Title
  {
    get => GetStringProperty(ref _Title, GetBackstageElement()?.Title);
    set => UpdateStringField(ref _Title, value);
  }

  private string? _Title;

  /// <summary>
  ///   Force Dashed Outline
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.ForceDash))]
  public bool? ForceDash
  {
    get => GetValueProperty<bool>(ref _ForceDash, GetBackstageElement()?.ForceDash);
    set => UpdateField(ref _ForceDash, value);
  }

  private bool? _ForceDash;
}