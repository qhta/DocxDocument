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
    get => _Extension ??= (ExtensionHandlingBehavior?)GetProperty<ExtensionHandlingBehavior?>(GetBackstageElement()?.Extension);
    set => UpdateField(ref _Extension, value, nameof(Extension));
  }

  private ExtensionHandlingBehavior? _Extension;

  /// <summary>
  ///   Stroke Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.On))]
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
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.Weight))]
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
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.Color))]
  public VmlColor? Color
  {
    get => _Color ??= (VmlColor?)GetProperty<VmlColor?>(GetBackstageElement()?.Color);
    set => UpdateField(ref _Color, value, nameof(Color));
  }

  private VmlColor? _Color;

  /// <summary>
  ///   Stroke Alternate Pattern Color
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.Color2))]
  public VmlColor? Color2
  {
    get => _Color2 ??= (VmlColor?)GetProperty<VmlColor?>(GetBackstageElement()?.Color2);
    set => UpdateField(ref _Color2, value, nameof(Color2));
  }

  private VmlColor? _Color2;

  /// <summary>
  ///   Stroke Opacity
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.Opacity))]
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
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.LineStyle))]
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
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.MiterLimit))]
  public Decimal? MiterLimit
  {
    get => _MiterLimit ??= (Decimal?)GetProperty<Decimal?>(GetBackstageElement()?.MiterLimit);
    set => UpdateField(ref _MiterLimit, value, nameof(MiterLimit));
  }

  private Decimal? _MiterLimit;

  /// <summary>
  ///   Distance End Join Style)
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.JoinStyle))]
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
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.EndCap))]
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
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.DashStyle))]
  public string? DashStyle
  {
    get => _DashStyle ??= (string?)GetProperty<string?>(GetBackstageElement()?.DashStyle);
    set => UpdateField(ref _DashStyle, value, nameof(DashStyle));
  }

  private string? _DashStyle;

  /// <summary>
  ///   Inset Border From Path
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.InsetPen))]
  public bool? InsetPen
  {
    get => _InsetPen ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.InsetPen);
    set => UpdateField(ref _InsetPen, value, nameof(InsetPen));
  }

  private bool? _InsetPen;

  /// <summary>
  ///   Stroke Image Style
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.FillType))]
  public FillType? FillType
  {
    get => _FillType ??= (FillType?)GetProperty<FillType?>(GetBackstageElement()?.FillType);
    set => UpdateField(ref _FillType, value, nameof(FillType));
  }

  private FillType? _FillType;

  /// <summary>
  ///   Stroke Image Location
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.Source))]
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
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.ImageAspect))]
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
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.ImageSize))]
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
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.ImageAlignShape))]
  public bool? ImageAlignShape
  {
    get => _ImageAlignShape ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.ImageAlignShape);
    set => UpdateField(ref _ImageAlignShape, value, nameof(ImageAlignShape));
  }

  private bool? _ImageAlignShape;

  /// <summary>
  ///   Distance Start Arrowhead
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.StartArrow))]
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
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.StartArrowWidth))]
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
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.StartArrowLength))]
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
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.EndArrow))]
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
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.EndArrowWidth))]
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
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.EndArrowLength))]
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
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.Href))]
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
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.AlternateImageReference))]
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
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.Title))]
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
  [OpenXmlProperty(nameof(DXVO.StrokeChildType.ForceDash))]
  public bool? ForceDash
  {
    get => _ForceDash ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.ForceDash);
    set => UpdateField(ref _ForceDash, value, nameof(ForceDash));
  }

  private bool? _ForceDash;
}