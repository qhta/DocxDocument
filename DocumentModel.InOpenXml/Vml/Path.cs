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
    get => GetProperty(ref _Id, GetBackstageElement()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private string? _Id;

  /// <summary>
  ///   Path Definition
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.Value))]
  public string? Value
  {
    get => GetProperty(ref _Value, GetBackstageElement()?.Value);
    set => SetProperty(ref _Value, value);
  }
  private string? _Value;

  /// <summary>
  ///   Limo Stretch Point
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.Limo))]
  public string? Limo
  {
    get => GetProperty(ref _Limo, GetBackstageElement()?.Limo);
    set => SetProperty(ref _Limo, value);
  }
  private string? _Limo;

  /// <summary>
  ///   Text Box Bounding Box
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.TextboxRectangle))]
  public string? TextboxRectangle
  {
    get => GetProperty(ref _TextboxRectangle, GetBackstageElement()?.TextboxRectangle);
    set => SetProperty(ref _TextboxRectangle, value);
  }
  private string? _TextboxRectangle;

  /// <summary>
  ///   Shape Fill Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.AllowFill))]
  public bool? AllowFill
  {
    get => GetProperty<bool>(ref _AllowFill, GetBackstageElement()?.AllowFill);
    set => SetProperty(ref _AllowFill, value);
  }
  private bool? _AllowFill;

  /// <summary>
  ///   Stroke Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.AllowStroke))]
  public bool? AllowStroke
  {
    get => GetProperty<bool>(ref _AllowStroke, GetBackstageElement()?.AllowStroke);
    set => SetProperty(ref _AllowStroke, value);
  }
  private bool? _AllowStroke;

  /// <summary>
  ///   Shadow Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.AllowShading))]
  public bool? AllowShading
  {
    get => GetProperty<bool>(ref _AllowShading, GetBackstageElement()?.AllowShading);
    set => SetProperty(ref _AllowShading, value);
  }
  private bool? _AllowShading;

  /// <summary>
  ///   Arrowhead Display Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.ShowArrowhead))]
  public bool? ShowArrowhead
  {
    get => GetProperty<bool>(ref _ShowArrowhead, GetBackstageElement()?.ShowArrowhead);
    set => SetProperty(ref _ShowArrowhead, value);
  }
  private bool? _ShowArrowhead;

  /// <summary>
  ///   Gradient Shape Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.AllowGradientShape))]
  public bool? AllowGradientShape
  {
    get => GetProperty<bool>(ref _AllowGradientShape, GetBackstageElement()?.AllowGradientShape);
    set => SetProperty(ref _AllowGradientShape, value);
  }
  private bool? _AllowGradientShape;

  /// <summary>
  ///   Text Path Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.AllowTextPath))]
  public bool? AllowTextPath
  {
    get => GetProperty<bool>(ref _AllowTextPath, GetBackstageElement()?.AllowTextPath);
    set => SetProperty(ref _AllowTextPath, value);
  }
  private bool? _AllowTextPath;

  /// <summary>
  ///   Inset Stroke From Path Flag
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.AllowInsetPen))]
  public bool? AllowInsetPen
  {
    get => GetProperty<bool>(ref _AllowInsetPen, GetBackstageElement()?.AllowInsetPen);
    set => SetProperty(ref _AllowInsetPen, value);
  }
  private bool? _AllowInsetPen;

  /// <summary>
  ///   Connection Point Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.ConnectionPointType))]
  public ConnectType? ConnectionPointType
  {
    get => GetProperty<ConnectType>(ref _ConnectionPointType, GetBackstageElement()?.ConnectionPointType);
    set => SetProperty(ref _ConnectionPointType, value);
  }
  private ConnectType? _ConnectionPointType;

  /// <summary>
  ///   Connection Points
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.ConnectionPoints))]
  public string? ConnectionPoints
  {
    get => GetProperty(ref _ConnectionPoints, GetBackstageElement()?.ConnectionPoints);
    set => SetProperty(ref _ConnectionPoints, value);
  }
  private string? _ConnectionPoints;

  /// <summary>
  ///   Connection Point Connect Angles
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.ConnectAngles))]
  public string? ConnectAngles
  {
    get => GetProperty(ref _ConnectAngles, GetBackstageElement()?.ConnectAngles);
    set => SetProperty(ref _ConnectAngles, value);
  }
  private string? _ConnectAngles;

  /// <summary>
  ///   Extrusion Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.Path.AllowExtrusion))]
  public bool? AllowExtrusion
  {
    get => GetProperty<bool>(ref _AllowExtrusion, GetBackstageElement()?.AllowExtrusion);
    set => SetProperty(ref _AllowExtrusion, value);
  }
  private bool? _AllowExtrusion;
}