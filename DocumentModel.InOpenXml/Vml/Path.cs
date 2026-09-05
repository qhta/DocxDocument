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
    get => GetStringProperty(ref _Id, GetBackstageElement()?.Id);
    set => UpdateStringField(ref _Id, value);
  }

  private string? _Id;

  /// <summary>
  ///   Path Definition
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.Value))]
  public string? Value
  {
    get => GetStringProperty(ref _Value, GetBackstageElement()?.Value);
    set => UpdateStringField(ref _Value, value);
  }

  private string? _Value;

  /// <summary>
  ///   Limo Stretch Point
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.Limo))]
  public string? Limo
  {
    get => GetStringProperty(ref _Limo, GetBackstageElement()?.Limo);
    set => UpdateStringField(ref _Limo, value);
  }

  private string? _Limo;

  /// <summary>
  ///   Text Box Bounding Box
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.TextboxRectangle))]
  public string? TextboxRectangle
  {
    get => GetStringProperty(ref _TextboxRectangle, GetBackstageElement()?.TextboxRectangle);
    set => UpdateStringField(ref _TextboxRectangle, value);
  }

  private string? _TextboxRectangle;

  /// <summary>
  ///   Shape Fill Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.AllowFill))]
  public bool? AllowFill
  {
    get => GetValueProperty<bool>(ref _AllowFill, GetBackstageElement()?.AllowFill);
    set => UpdateField(ref _AllowFill, value);
  }

  private bool? _AllowFill;

  /// <summary>
  ///   Stroke Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.AllowStroke))]
  public bool? AllowStroke
  {
    get => GetValueProperty<bool>(ref _AllowStroke, GetBackstageElement()?.AllowStroke);
    set => UpdateField(ref _AllowStroke, value);
  }

  private bool? _AllowStroke;

  /// <summary>
  ///   Shadow Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.AllowShading))]
  public bool? AllowShading
  {
    get => GetValueProperty<bool>(ref _AllowShading, GetBackstageElement()?.AllowShading);
    set => UpdateField(ref _AllowShading, value);
  }

  private bool? _AllowShading;

  /// <summary>
  ///   Arrowhead Display Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.ShowArrowhead))]
  public bool? ShowArrowhead
  {
    get => GetValueProperty<bool>(ref _ShowArrowhead, GetBackstageElement()?.ShowArrowhead);
    set => UpdateField(ref _ShowArrowhead, value);
  }

  private bool? _ShowArrowhead;

  /// <summary>
  ///   Gradient Shape Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.AllowGradientShape))]
  public bool? AllowGradientShape
  {
    get => GetValueProperty<bool>(ref _AllowGradientShape, GetBackstageElement()?.AllowGradientShape);
    set => UpdateField(ref _AllowGradientShape, value);
  }

  private bool? _AllowGradientShape;

  /// <summary>
  ///   Text Path Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.AllowTextPath))]
  public bool? AllowTextPath
  {
    get => GetValueProperty<bool>(ref _AllowTextPath, GetBackstageElement()?.AllowTextPath);
    set => UpdateField(ref _AllowTextPath, value);
  }

  private bool? _AllowTextPath;

  /// <summary>
  ///   Inset Stroke From Path Flag
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.AllowInsetPen))]
  public bool? AllowInsetPen
  {
    get => GetValueProperty<bool>(ref _AllowInsetPen, GetBackstageElement()?.AllowInsetPen);
    set => UpdateField(ref _AllowInsetPen, value);
  }

  private bool? _AllowInsetPen;

  /// <summary>
  ///   Connection Point Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.ConnectionPointType))]
  public ConnectType? ConnectionPointType
  {
    get => GetValueProperty<ConnectType>(ref _ConnectionPointType, GetBackstageElement()?.ConnectionPointType);
    set => UpdateField(ref _ConnectionPointType, value);
  }

  private ConnectType? _ConnectionPointType;

  /// <summary>
  ///   Connection Points
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.ConnectionPoints))]
  public string? ConnectionPoints
  {
    get => GetStringProperty(ref _ConnectionPoints, GetBackstageElement()?.ConnectionPoints);
    set => UpdateStringField(ref _ConnectionPoints, value);
  }

  private string? _ConnectionPoints;

  /// <summary>
  ///   Connection Point Connect Angles
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.ConnectAngles))]
  public string? ConnectAngles
  {
    get => GetStringProperty(ref _ConnectAngles, GetBackstageElement()?.ConnectAngles);
    set => UpdateStringField(ref _ConnectAngles, value);
  }

  private string? _ConnectAngles;

  /// <summary>
  ///   Extrusion Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.AllowExtrusion))]
  public bool? AllowExtrusion
  {
    get => GetValueProperty<bool>(ref _AllowExtrusion, GetBackstageElement()?.AllowExtrusion);
    set => UpdateField(ref _AllowExtrusion, value);
  }

  private bool? _AllowExtrusion;
}