namespace DocumentModel.Vml;

/// <summary>
///   Defines the fill properties of a shape.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Vml.FillExtendedProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXV.Fill))]
[ChildOf(typeof(DMD.GraphicData))]
[ChildOf(typeof(Arc))]
[ChildOf(typeof(Background))]
[ChildOf(typeof(Curve))]
[ChildOf(typeof(ImageFile))]
[ChildOf(typeof(Line))]
[ChildOf(typeof(Oval))]
[ChildOf(typeof(PolyLine))]
[ChildOf(typeof(Rectangle))]
[ChildOf(typeof(RoundRectangle))]
[ChildOf(typeof(Shape))]
[ChildOf(typeof(ShapeDefaults))]
[ChildOf(typeof(ShapeType))]
public partial class Fill: ModelElement<DXV.Fill>
{
  /// <summary>
  ///   Unique Identifier
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Id))]
  public string? Id
  {
    get => GetProperty(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private string? _Id;

  /// <summary>
  ///   Fill Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Type))]
  public FillType? Type
  {
    get => GetProperty<FillType>(ref _Type, GetBackstageObject()?.Type);
    set => SetProperty(ref _Type, value);
  }
  private FillType? _Type;

  /// <summary>
  ///   Fill Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.On))]
  public bool? On
  {
    get => GetProperty<bool>(ref _On, GetBackstageObject()?.On);
    set => SetProperty(ref _On, value);
  }
  private bool? _On;

  /// <summary>
  ///   Primary Color
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Color))]
  public DMV.VmlColor? Color
  {
    get => GetProperty<DMV.VmlColor>(ref _Color, GetBackstageObject()?.Color);
    set => SetProperty(ref _Color, value);
  }
  private DMV.VmlColor? _Color;

  /// <summary>
  ///   Primary Color Opacity
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Opacity))]
  public string? Opacity
  {
    get => GetProperty(ref _Opacity, GetBackstageObject()?.Opacity);
    set => SetProperty(ref _Opacity, value);
  }
  private string? _Opacity;

  /// <summary>
  ///   Secondary Color
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Color2))]
  public string? Color2
  {
    get => GetProperty(ref _Color2, GetBackstageObject()?.Color2);
    set => SetProperty(ref _Color2, value);
  }
  private string? _Color2;

  /// <summary>
  ///   Fill Image Source
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Source))]
  public string? Source
  {
    get => GetProperty(ref _Source, GetBackstageObject()?.Source);
    set => SetProperty(ref _Source, value);
  }
  private string? _Source;

  /// <summary>
  ///   IHyperlink Target
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Href))]
  public string? Href
  {
    get => GetProperty(ref _Href, GetBackstageObject()?.Href);
    set => SetProperty(ref _Href, value);
  }
  private string? _Href;

  /// <summary>
  ///   Alternate Image Reference Location
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.AlternateImageReference))]
  public string? AlternateImageReference
  {
    get => GetProperty(ref _AlternateImageReference, GetBackstageObject()?.AlternateImageReference);
    set => SetProperty(ref _AlternateImageReference, value);
  }
  private string? _AlternateImageReference;

  /// <summary>
  ///   Fill Image Size
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Size))]
  public string? Size
  {
    get => GetProperty(ref _Size, GetBackstageObject()?.Size);
    set => SetProperty(ref _Size, value);
  }
  private string? _Size;

  /// <summary>
  ///   Fill Image Origin
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Origin))]
  public string? Origin
  {
    get => GetProperty(ref _Origin, GetBackstageObject()?.Origin);
    set => SetProperty(ref _Origin, value);
  }
  private string? _Origin;

  /// <summary>
  ///   Fill Image Position
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Position))]
  public string? Position
  {
    get => GetProperty(ref _Position, GetBackstageObject()?.Position);
    set => SetProperty(ref _Position, value);
  }
  private string? _Position;

  /// <summary>
  ///   Image Aspect Ratio
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Aspect))]
  public ImageAspectType? Aspect
  {
    get => GetProperty<ImageAspectType>(ref _Aspect, GetBackstageObject()?.Aspect);
    set => SetProperty(ref _Aspect, value);
  }
  private ImageAspectType? _Aspect;

  /// <summary>
  ///   Intermediate Colors
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Colors))]
  public string? Colors
  {
    get => GetProperty(ref _Colors, GetBackstageObject()?.Colors);
    set => SetProperty(ref _Colors, value);
  }
  private string? _Colors;

  /// <summary>
  ///   Gradient Angle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Angle))]
  public Decimal? Angle
  {
    get => GetProperty<Decimal>(ref _Angle, GetBackstageObject()?.Angle);
    set => SetProperty(ref _Angle, value);
  }
  private Decimal? _Angle;

  /// <summary>
  ///   Align Image With Shape
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.AlignShape))]
  public bool? AlignShape
  {
    get => GetProperty<bool>(ref _AlignShape, GetBackstageObject()?.AlignShape);
    set => SetProperty(ref _AlignShape, value);
  }
  private bool? _AlignShape;

  /// <summary>
  ///   Gradient Center
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Focus))]
  public string? Focus
  {
    get => GetProperty(ref _Focus, GetBackstageObject()?.Focus);
    set => SetProperty(ref _Focus, value);
  }
  private string? _Focus;

  /// <summary>
  ///   Radial Gradient Size
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.FocusSize))]
  public string? FocusSize
  {
    get => GetProperty(ref _FocusSize, GetBackstageObject()?.FocusSize);
    set => SetProperty(ref _FocusSize, value);
  }
  private string? _FocusSize;

  /// <summary>
  ///   Radial Gradient Center
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.FocusPosition))]
  public string? FocusPosition
  {
    get => GetProperty(ref _FocusPosition, GetBackstageObject()?.FocusPosition);
    set => SetProperty(ref _FocusPosition, value);
  }
  private string? _FocusPosition;

  /// <summary>
  ///   Gradient Fill Method
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Method))]
  public FillMethod? Method
  {
    get => GetProperty<FillMethod>(ref _Method, GetBackstageObject()?.Method);
    set => SetProperty(ref _Method, value);
  }
  private FillMethod? _Method;

  /// <summary>
  ///   Detect Mouse Click
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.DetectMouseClick))]
  public bool? DetectMouseClick
  {
    get => GetProperty<bool>(ref _DetectMouseClick, GetBackstageObject()?.DetectMouseClick);
    set => SetProperty(ref _DetectMouseClick, value);
  }
  private bool? _DetectMouseClick;

  /// <summary>
  ///   Title
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Title))]
  public string? Title
  {
    get => GetProperty(ref _Title, GetBackstageObject()?.Title);
    set => SetProperty(ref _Title, value);
  }
  private string? _Title;

  /// <summary>
  ///   Secondary Color Opacity
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Opacity2))]
  public string? Opacity2
  {
    get => GetProperty(ref _Opacity2, GetBackstageObject()?.Opacity2);
    set => SetProperty(ref _Opacity2, value);
  }
  private string? _Opacity2;

  /// <summary>
  ///   Recolor Fill as Picture
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Recolor))]
  public bool? Recolor
  {
    get => GetProperty<bool>(ref _Recolor, GetBackstageObject()?.Recolor);
    set => SetProperty(ref _Recolor, value);
  }
  private bool? _Recolor;

  /// <summary>
  ///   Rotate Fill with Shape
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Rotate))]
  public bool? Rotate
  {
    get => GetProperty<bool>(ref _Rotate, GetBackstageObject()?.Rotate);
    set => SetProperty(ref _Rotate, value);
  }
  private bool? _Rotate;

  /// <summary>
  ///   Relationship to Part
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.RelationshipId))]
  public string? RelationshipId
  {
    get => GetProperty(ref _RelationshipId, GetBackstageObject()?.RelationshipId);
    set => SetProperty(ref _RelationshipId, value);
  }
  private string? _RelationshipId;

  /// <summary>
  ///   FillExtendedProperties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.FillExtendedProperties))]
  public FillExtendedProperties? FillExtendedProperties
  {
    get => GetProperty<FillExtendedProperties>(ref _FillExtendedProperties, GetBackstageObject()?.FillExtendedProperties);
    set => SetProperty(ref _FillExtendedProperties, value);
  }
  private FillExtendedProperties? _FillExtendedProperties;
}
