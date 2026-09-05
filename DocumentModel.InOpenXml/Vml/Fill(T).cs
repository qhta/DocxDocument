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
    get => GetStringProperty(ref _Id, GetBackstageElement()?.Id);
    set => UpdateStringField(ref _Id, value);
  }

  private string? _Id;

  /// <summary>
  ///   Fill Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Type))]
  public FillType? Type
  {
    get => GetValueProperty<FillType>(ref _Type, GetBackstageElement()?.Type);
    set => UpdateField(ref _Type, value);
  }

  private FillType? _Type;

  /// <summary>
  ///   Fill Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.On))]
  public bool? On
  {
    get => GetValueProperty<bool>(ref _On, GetBackstageElement()?.On);
    set => UpdateField(ref _On, value);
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
    set => UpdateField(ref _Color, value);
  }

  private DMV.VmlColor? _Color;

  /// <summary>
  ///   Primary Color Opacity
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Opacity))]
  public string? Opacity
  {
    get => GetStringProperty(ref _Opacity, GetBackstageElement()?.Opacity);
    set => UpdateStringField(ref _Opacity, value);
  }

  private string? _Opacity;

  /// <summary>
  ///   Secondary Color
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Color2))]
  public string? Color2
  {
    get => GetStringProperty(ref _Color2, GetBackstageElement()?.Color2);
    set => UpdateStringField(ref _Color2, value);
  }

  private string? _Color2;

  /// <summary>
  ///   Fill Image Source
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Source))]
  public string? Source
  {
    get => GetStringProperty(ref _Source, GetBackstageElement()?.Source);
    set => UpdateStringField(ref _Source, value);
  }

  private string? _Source;

  /// <summary>
  ///   IHyperlink Target
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Href))]
  public string? Href
  {
    get => GetStringProperty(ref _Href, GetBackstageElement()?.Href);
    set => UpdateStringField(ref _Href, value);
  }

  private string? _Href;

  /// <summary>
  ///   Alternate Image Reference Location
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.AlternateImageReference))]
  public string? AlternateImageReference
  {
    get => GetStringProperty(ref _AlternateImageReference, GetBackstageElement()?.AlternateImageReference);
    set => UpdateStringField(ref _AlternateImageReference, value);
  }

  private string? _AlternateImageReference;

  /// <summary>
  ///   Fill Image Size
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Size))]
  public string? Size
  {
    get => GetStringProperty(ref _Size, GetBackstageElement()?.Size);
    set => UpdateStringField(ref _Size, value);
  }

  private string? _Size;

  /// <summary>
  ///   Fill Image Origin
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Origin))]
  public string? Origin
  {
    get => GetStringProperty(ref _Origin, GetBackstageElement()?.Origin);
    set => UpdateStringField(ref _Origin, value);
  }

  private string? _Origin;

  /// <summary>
  ///   Fill Image Position
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Position))]
  public string? Position
  {
    get => GetStringProperty(ref _Position, GetBackstageElement()?.Position);
    set => UpdateStringField(ref _Position, value);
  }

  private string? _Position;

  /// <summary>
  ///   Image Aspect Ratio
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Aspect))]
  public ImageAspectType? Aspect
  {
    get => GetValueProperty<ImageAspectType>(ref _Aspect, GetBackstageElement()?.Aspect);
    set => UpdateField(ref _Aspect, value);
  }

  private ImageAspectType? _Aspect;

  /// <summary>
  ///   Intermediate Colors
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Colors))]
  public string? Colors
  {
    get => GetStringProperty(ref _Colors, GetBackstageElement()?.Colors);
    set => UpdateStringField(ref _Colors, value);
  }

  private string? _Colors;

  /// <summary>
  ///   Gradient Angle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Angle))]
  public Decimal? Angle
  {
    get => GetValueProperty<Decimal>(ref _Angle, GetBackstageElement()?.Angle);
    set => UpdateField(ref _Angle, value);
  }

  private Decimal? _Angle;

  /// <summary>
  ///   Align Image With Shape
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.AlignShape))]
  public bool? AlignShape
  {
    get => GetValueProperty<bool>(ref _AlignShape, GetBackstageElement()?.AlignShape);
    set => UpdateField(ref _AlignShape, value);
  }

  private bool? _AlignShape;

  /// <summary>
  ///   Gradient Center
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Focus))]
  public string? Focus
  {
    get => GetStringProperty(ref _Focus, GetBackstageElement()?.Focus);
    set => UpdateStringField(ref _Focus, value);
  }

  private string? _Focus;

  /// <summary>
  ///   Radial Gradient Size
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.FocusSize))]
  public string? FocusSize
  {
    get => GetStringProperty(ref _FocusSize, GetBackstageElement()?.FocusSize);
    set => UpdateStringField(ref _FocusSize, value);
  }

  private string? _FocusSize;

  /// <summary>
  ///   Radial Gradient Center
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.FocusPosition))]
  public string? FocusPosition
  {
    get => GetStringProperty(ref _FocusPosition, GetBackstageElement()?.FocusPosition);
    set => UpdateStringField(ref _FocusPosition, value);
  }

  private string? _FocusPosition;

  /// <summary>
  ///   Gradient Fill Method
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Method))]
  public FillMethod? Method
  {
    get => GetValueProperty<FillMethod>(ref _Method, GetBackstageElement()?.Method);
    set => UpdateField(ref _Method, value);
  }

  private FillMethod? _Method;

  /// <summary>
  ///   Detect Mouse Click
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.DetectMouseClick))]
  public bool? DetectMouseClick
  {
    get => GetValueProperty<bool>(ref _DetectMouseClick, GetBackstageElement()?.DetectMouseClick);
    set => UpdateField(ref _DetectMouseClick, value);
  }

  private bool? _DetectMouseClick;

  /// <summary>
  ///   Title
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Title))]
  public string? Title
  {
    get => GetStringProperty(ref _Title, GetBackstageElement()?.Title);
    set => UpdateStringField(ref _Title, value);
  }

  private string? _Title;

  /// <summary>
  ///   Secondary Color Opacity
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Opacity2))]
  public string? Opacity2
  {
    get => GetStringProperty(ref _Opacity2, GetBackstageElement()?.Opacity2);
    set => UpdateStringField(ref _Opacity2, value);
  }

  private string? _Opacity2;

  /// <summary>
  ///   Recolor Fill as Picture
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Recolor))]
  public bool? Recolor
  {
    get => GetValueProperty<bool>(ref _Recolor, GetBackstageElement()?.Recolor);
    set => UpdateField(ref _Recolor, value);
  }

  private bool? _Recolor;

  /// <summary>
  ///   Rotate Fill with Shape
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.Rotate))]
  public bool? Rotate
  {
    get => GetValueProperty<bool>(ref _Rotate, GetBackstageElement()?.Rotate);
    set => UpdateField(ref _Rotate, value);
  }

  private bool? _Rotate;

  /// <summary>
  ///   Relationship to Part
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Fill.RelationshipId))]
  public string? RelationshipId
  {
    get => GetStringProperty(ref _RelationshipId, GetBackstageElement()?.RelationshipId);
    set => UpdateStringField(ref _RelationshipId, value);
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
    set => UpdateField(ref _FillExtendedProperties, value);
  }

  private FillExtendedProperties? _FillExtendedProperties;
}