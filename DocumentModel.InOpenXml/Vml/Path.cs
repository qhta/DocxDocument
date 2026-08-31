namespace DocumentModel.Vml;

/// <summary>
///   Defines the Path Class.
/// </summary>
[OpenXmlType(typeof(DXV.Path))]
[DataContract]
[XmlRoot("Path", Namespace = "DocumentModel.Vml")]
public partial class Path: ModelElement<DXV.Path>
{
  /// <summary>
  ///   Unique Identifier
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.Id))]
  public string? Id
  {
    get => _Id ??= (string?)GetProperty<string?>(GetBackstageElement()?.Id);
    set => UpdateField(ref _Id, value, nameof(Id));
  }

  private string? _Id;

  /// <summary>
  ///   Path Definition
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.Value))]
  public string? Value
  {
    get => _Value ??= (string?)GetProperty<string?>(GetBackstageElement()?.Value);
    set => UpdateField(ref _Value, value, nameof(Value));
  }

  private string? _Value;

  /// <summary>
  ///   Limo Stretch Point
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.Limo))]
  public string? Limo
  {
    get => _Limo ??= (string?)GetProperty<string?>(GetBackstageElement()?.Limo);
    set => UpdateField(ref _Limo, value, nameof(Limo));
  }

  private string? _Limo;

  /// <summary>
  ///   Text Box Bounding Box
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.TextboxRectangle))]
  public string? TextboxRectangle
  {
    get => _TextboxRectangle ??= (string?)GetProperty<string?>(GetBackstageElement()?.TextboxRectangle);
    set => UpdateField(ref _TextboxRectangle, value, nameof(TextboxRectangle));
  }

  private string? _TextboxRectangle;

  /// <summary>
  ///   Shape Fill Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.AllowFill))]
  public bool? AllowFill
  {
    get => _AllowFill ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.AllowFill);
    set => UpdateField(ref _AllowFill, value, nameof(AllowFill));
  }

  private bool? _AllowFill;

  /// <summary>
  ///   Stroke Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.AllowStroke))]
  public bool? AllowStroke
  {
    get => _AllowStroke ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.AllowStroke);
    set => UpdateField(ref _AllowStroke, value, nameof(AllowStroke));
  }

  private bool? _AllowStroke;

  /// <summary>
  ///   Shadow Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.AllowShading))]
  public bool? AllowShading
  {
    get => _AllowShading ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.AllowShading);
    set => UpdateField(ref _AllowShading, value, nameof(AllowShading));
  }

  private bool? _AllowShading;

  /// <summary>
  ///   Arrowhead Display Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.ShowArrowhead))]
  public bool? ShowArrowhead
  {
    get => _ShowArrowhead ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.ShowArrowhead);
    set => UpdateField(ref _ShowArrowhead, value, nameof(ShowArrowhead));
  }

  private bool? _ShowArrowhead;

  /// <summary>
  ///   Gradient Shape Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.AllowGradientShape))]
  public bool? AllowGradientShape
  {
    get => _AllowGradientShape ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.AllowGradientShape);
    set => UpdateField(ref _AllowGradientShape, value, nameof(AllowGradientShape));
  }

  private bool? _AllowGradientShape;

  /// <summary>
  ///   Text Path Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.AllowTextPath))]
  public bool? AllowTextPath
  {
    get => _AllowTextPath ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.AllowTextPath);
    set => UpdateField(ref _AllowTextPath, value, nameof(AllowTextPath));
  }

  private bool? _AllowTextPath;

  /// <summary>
  ///   Inset Stroke From Path Flag
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.AllowInsetPen))]
  public bool? AllowInsetPen
  {
    get => _AllowInsetPen ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.AllowInsetPen);
    set => UpdateField(ref _AllowInsetPen, value, nameof(AllowInsetPen));
  }

  private bool? _AllowInsetPen;

  /// <summary>
  ///   Connection Point Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.ConnectionPointType))]
  public ConnectType? ConnectionPointType
  {
    get => _ConnectionPointType ??= (ConnectType?)GetProperty<ConnectType?>(GetBackstageElement()?.ConnectionPointType);
    set => UpdateField(ref _ConnectionPointType, value, nameof(ConnectionPointType));
  }

  private ConnectType? _ConnectionPointType;

  /// <summary>
  ///   Connection Points
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.ConnectionPoints))]
  public string? ConnectionPoints
  {
    get => _ConnectionPoints ??= (string?)GetProperty<string?>(GetBackstageElement()?.ConnectionPoints);
    set => UpdateField(ref _ConnectionPoints, value, nameof(ConnectionPoints));
  }

  private string? _ConnectionPoints;

  /// <summary>
  ///   Connection Point Connect Angles
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.ConnectAngles))]
  public string? ConnectAngles
  {
    get => _ConnectAngles ??= (string?)GetProperty<string?>(GetBackstageElement()?.ConnectAngles);
    set => UpdateField(ref _ConnectAngles, value, nameof(ConnectAngles));
  }

  private string? _ConnectAngles;

  /// <summary>
  ///   Extrusion Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.AllowExtrusion))]
  public bool? AllowExtrusion
  {
    get => _AllowExtrusion ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.AllowExtrusion);
    set => UpdateField(ref _AllowExtrusion, value, nameof(AllowExtrusion));
  }

  private bool? _AllowExtrusion;
}