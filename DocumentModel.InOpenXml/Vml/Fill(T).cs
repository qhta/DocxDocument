namespace DocumentModel.Vml;

/// <summary>
///   Defines the fill properties of a shape.
/// </summary>
[OpenXmlType(typeof(DXV.Fill))]
public partial class Fill: ModelElement<DXV.Fill>
{
  /// <summary>
  ///   Unique Identifier
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Id))]
  public string? Id
  {
    get => _Id ??= GetStringProperty(GetBackstageElement()?.Id);
    set => UpdateStringField(ref _Id, value, nameof(Id));
  }

  private string? _Id;

  /// <summary>
  ///   Fill Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Type))]
  public FillType? Type
  {
    get => _Type ??= GetValueProperty<FillType>(GetBackstageElement()?.Type);
    set => UpdateField(ref _Type, value, nameof(Type));
  }

  private FillType? _Type;

  /// <summary>
  ///   Fill Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.On))]
  public bool? On
  {
    get => _On ??= GetValueProperty<bool>(GetBackstageElement()?.On);
    set => UpdateField(ref _On, value, nameof(On));
  }

  private bool? _On;

  /// <summary>
  ///   Primary Color
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Color))]
  public DMV.VmlColor? Color
  {
    get => GetProperty<DMV.VmlColor>(ref _Color, GetBackstageElement()?.Color);
    set => UpdateField(ref _Color, value, nameof(Color));
  }

  private DMV.VmlColor? _Color;

  /// <summary>
  ///   Primary Color Opacity
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Opacity))]
  public string? Opacity
  {
    get => _Opacity ??= GetStringProperty(GetBackstageElement()?.Opacity);
    set => UpdateStringField(ref _Opacity, value, nameof(Opacity));
  }

  private string? _Opacity;

  /// <summary>
  ///   Secondary Color
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Color2))]
  public string? Color2
  {
    get => _Color2 ??= GetStringProperty(GetBackstageElement()?.Color2);
    set => UpdateStringField(ref _Color2, value, nameof(Color2));
  }

  private string? _Color2;

  /// <summary>
  ///   Fill Image Source
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Source))]
  public string? Source
  {
    get => _Source ??= GetStringProperty(GetBackstageElement()?.Source);
    set => UpdateStringField(ref _Source, value, nameof(Source));
  }

  private string? _Source;

  /// <summary>
  ///   IHyperlink Target
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Href))]
  public string? Href
  {
    get => _Href ??= GetStringProperty(GetBackstageElement()?.Href);
    set => UpdateStringField(ref _Href, value, nameof(Href));
  }

  private string? _Href;

  /// <summary>
  ///   Alternate Image Reference Location
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.AlternateImageReference))]
  public string? AlternateImageReference
  {
    get => _AlternateImageReference ??= GetStringProperty(GetBackstageElement()?.AlternateImageReference);
    set => UpdateStringField(ref _AlternateImageReference, value, nameof(AlternateImageReference));
  }

  private string? _AlternateImageReference;

  /// <summary>
  ///   Fill Image Size
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Size))]
  public string? Size
  {
    get => _Size ??= GetStringProperty(GetBackstageElement()?.Size);
    set => UpdateStringField(ref _Size, value, nameof(Size));
  }

  private string? _Size;

  /// <summary>
  ///   Fill Image Origin
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Origin))]
  public string? Origin
  {
    get => _Origin ??= GetStringProperty(GetBackstageElement()?.Origin);
    set => UpdateStringField(ref _Origin, value, nameof(Origin));
  }

  private string? _Origin;

  /// <summary>
  ///   Fill Image Position
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Position))]
  public string? Position
  {
    get => _Position ??= GetStringProperty(GetBackstageElement()?.Position);
    set => UpdateStringField(ref _Position, value, nameof(Position));
  }

  private string? _Position;

  /// <summary>
  ///   Image Aspect Ratio
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Aspect))]
  public ImageAspectType? Aspect
  {
    get => _Aspect ??= GetValueProperty<ImageAspectType>(GetBackstageElement()?.Aspect);
    set => UpdateField(ref _Aspect, value, nameof(Aspect));
  }

  private ImageAspectType? _Aspect;

  /// <summary>
  ///   Intermediate Colors
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Colors))]
  public string? Colors
  {
    get => _Colors ??= GetStringProperty(GetBackstageElement()?.Colors);
    set => UpdateStringField(ref _Colors, value, nameof(Colors));
  }

  private string? _Colors;

  /// <summary>
  ///   Gradient Angle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Angle))]
  public Decimal? Angle
  {
    get => _Angle ??= GetValueProperty<Decimal>(GetBackstageElement()?.Angle);
    set => UpdateField(ref _Angle, value, nameof(Angle));
  }

  private Decimal? _Angle;

  /// <summary>
  ///   Align Image With Shape
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.AlignShape))]
  public bool? AlignShape
  {
    get => _AlignShape ??= GetValueProperty<bool>(GetBackstageElement()?.AlignShape);
    set => UpdateField(ref _AlignShape, value, nameof(AlignShape));
  }

  private bool? _AlignShape;

  /// <summary>
  ///   Gradient Center
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Focus))]
  public string? Focus
  {
    get => _Focus ??= GetStringProperty(GetBackstageElement()?.Focus);
    set => UpdateStringField(ref _Focus, value, nameof(Focus));
  }

  private string? _Focus;

  /// <summary>
  ///   Radial Gradient Size
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.FocusSize))]
  public string? FocusSize
  {
    get => _FocusSize ??= GetStringProperty(GetBackstageElement()?.FocusSize);
    set => UpdateStringField(ref _FocusSize, value, nameof(FocusSize));
  }

  private string? _FocusSize;

  /// <summary>
  ///   Radial Gradient Center
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.FocusPosition))]
  public string? FocusPosition
  {
    get => _FocusPosition ??= GetStringProperty(GetBackstageElement()?.FocusPosition);
    set => UpdateStringField(ref _FocusPosition, value, nameof(FocusPosition));
  }

  private string? _FocusPosition;

  /// <summary>
  ///   Gradient Fill Method
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Method))]
  public FillMethod? Method
  {
    get => _Method ??= GetValueProperty<FillMethod>(GetBackstageElement()?.Method);
    set => UpdateField(ref _Method, value, nameof(Method));
  }

  private FillMethod? _Method;

  /// <summary>
  ///   Detect Mouse Click
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.DetectMouseClick))]
  public bool? DetectMouseClick
  {
    get => _DetectMouseClick ??= GetValueProperty<bool>(GetBackstageElement()?.DetectMouseClick);
    set => UpdateField(ref _DetectMouseClick, value, nameof(DetectMouseClick));
  }

  private bool? _DetectMouseClick;

  /// <summary>
  ///   Title
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Title))]
  public string? Title
  {
    get => _Title ??= GetStringProperty(GetBackstageElement()?.Title);
    set => UpdateStringField(ref _Title, value, nameof(Title));
  }

  private string? _Title;

  /// <summary>
  ///   Secondary Color Opacity
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Opacity2))]
  public string? Opacity2
  {
    get => _Opacity2 ??= GetStringProperty(GetBackstageElement()?.Opacity2);
    set => UpdateStringField(ref _Opacity2, value, nameof(Opacity2));
  }

  private string? _Opacity2;

  /// <summary>
  ///   Recolor Fill as Picture
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Recolor))]
  public bool? Recolor
  {
    get => _Recolor ??= GetValueProperty<bool>(GetBackstageElement()?.Recolor);
    set => UpdateField(ref _Recolor, value, nameof(Recolor));
  }

  private bool? _Recolor;

  /// <summary>
  ///   Rotate Fill with Shape
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Rotate))]
  public bool? Rotate
  {
    get => _Rotate ??= GetValueProperty<bool>(GetBackstageElement()?.Rotate);
    set => UpdateField(ref _Rotate, value, nameof(Rotate));
  }

  private bool? _Rotate;

  /// <summary>
  ///   Relationship to Part
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.RelationshipId))]
  public string? RelationshipId
  {
    get => _RelationshipId ??= GetStringProperty(GetBackstageElement()?.RelationshipId);
    set => UpdateStringField(ref _RelationshipId, value, nameof(RelationshipId));
  }

  private string? _RelationshipId;

  /// <summary>
  ///   FillExtendedProperties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.FillExtendedProperties))]
  public FillExtendedProperties? FillExtendedProperties
  {
    get => GetProperty<FillExtendedProperties>(ref _FillExtendedProperties, GetBackstageElement()?.FillExtendedProperties);
    set => UpdateField(ref _FillExtendedProperties, value, nameof(FillExtendedProperties));
  }

  private FillExtendedProperties? _FillExtendedProperties;
}