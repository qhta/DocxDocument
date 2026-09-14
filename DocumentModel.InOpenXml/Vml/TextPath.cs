namespace DocumentModel.Vml;

/// <summary>
///   Defines the TextPath Class.
/// </summary>
[OpenXmlType(typeof(DXV.TextPath))]
[DataContract]
[XmlRoot("TextPath", Namespace = "DocumentModel.Vml")]
[ChildOf(typeof(DMD.GraphicData))]
[ChildOf(typeof(Arc))]
[ChildOf(typeof(Curve))]
[ChildOf(typeof(ImageFile))]
[ChildOf(typeof(Line))]
[ChildOf(typeof(Oval))]
[ChildOf(typeof(PolyLine))]
[ChildOf(typeof(Rectangle))]
[ChildOf(typeof(RoundRectangle))]
[ChildOf(typeof(Shape))]
[ChildOf(typeof(ShapeType))]
public partial class TextPath: ModelElement<DXV.TextPath>
{
  /// <summary>
  ///   Unique Identifier
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.TextPath.Id))]
  public string? Id
  {
    get => GetProperty(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private string? _Id;

  /// <summary>
  ///   Shape Styling Properties
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.TextPath.Style))]
  public string? Style
  {
    get => GetProperty(ref _Style, GetBackstageObject()?.Style);
    set => SetProperty(ref _Style, value);
  }
  private string? _Style;

  /// <summary>
  ///   Text Path Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.TextPath.On))]
  public bool? On
  {
    get => GetProperty<bool>(ref _On, GetBackstageObject()?.On);
    set => SetProperty(ref _On, value);
  }
  private bool? _On;

  /// <summary>
  ///   Shape Fit Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.TextPath.FitShape))]
  public bool? FitShape
  {
    get => GetProperty<bool>(ref _FitShape, GetBackstageObject()?.FitShape);
    set => SetProperty(ref _FitShape, value);
  }
  private bool? _FitShape;

  /// <summary>
  ///   Path Fit Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.TextPath.FitPath))]
  public bool? FitPath
  {
    get => GetProperty<bool>(ref _FitPath, GetBackstageObject()?.FitPath);
    set => SetProperty(ref _FitPath, value);
  }
  private bool? _FitPath;

  /// <summary>
  ///   Text Path Trim Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.TextPath.Trim))]
  public bool? Trim
  {
    get => GetProperty<bool>(ref _Trim, GetBackstageObject()?.Trim);
    set => SetProperty(ref _Trim, value);
  }
  private bool? _Trim;

  /// <summary>
  ///   Text X-Scaling
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.TextPath.XScale))]
  public bool? XScale
  {
    get => GetProperty<bool>(ref _XScale, GetBackstageObject()?.XScale);
    set => SetProperty(ref _XScale, value);
  }
  private bool? _XScale;

  /// <summary>
  ///   Text Path Text
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.TextPath.String))]
  public string? String
  {
    get => GetProperty(ref _String, GetBackstageObject()?.String);
    set => SetProperty(ref _String, value);
  }
  private string? _String;
}