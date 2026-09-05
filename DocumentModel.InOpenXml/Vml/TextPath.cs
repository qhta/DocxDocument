namespace DocumentModel.Vml;

/// <summary>
///   Defines the TextPath Class.
/// </summary>
[OpenXmlType(typeof(DXV.TextPath))]
[DataContract]
[XmlRoot("TextPath", Namespace = "DocumentModel.Vml")]
public partial class TextPath: ModelElement<DXV.TextPath>
{
  /// <summary>
  ///   Unique Identifier
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.TextPath.Id))]
  public string? Id
  {
    get => _Id ??= GetStringProperty(GetBackstageElement()?.Id);
    set => UpdateStringField(ref _Id, value);
  }

  private string? _Id;

  /// <summary>
  ///   Shape Styling Properties
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.TextPath.Style))]
  public string? Style
  {
    get => _Style ??= GetStringProperty(GetBackstageElement()?.Style);
    set => UpdateStringField(ref _Style, value);
  }

  private string? _Style;

  /// <summary>
  ///   Text Path Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.TextPath.On))]
  public bool? On
  {
    get => _On ??= GetValueProperty<bool>(GetBackstageElement()?.On);
    set => UpdateField(ref _On, value);
  }

  private bool? _On;

  /// <summary>
  ///   Shape Fit Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.TextPath.FitShape))]
  public bool? FitShape
  {
    get => _FitShape ??= GetValueProperty<bool>(GetBackstageElement()?.FitShape);
    set => UpdateField(ref _FitShape, value);
  }

  private bool? _FitShape;

  /// <summary>
  ///   Path Fit Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.TextPath.FitPath))]
  public bool? FitPath
  {
    get => _FitPath ??= GetValueProperty<bool>(GetBackstageElement()?.FitPath);
    set => UpdateField(ref _FitPath, value);
  }

  private bool? _FitPath;

  /// <summary>
  ///   Text Path Trim Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.TextPath.Trim))]
  public bool? Trim
  {
    get => _Trim ??= GetValueProperty<bool>(GetBackstageElement()?.Trim);
    set => UpdateField(ref _Trim, value);
  }

  private bool? _Trim;

  /// <summary>
  ///   Text X-Scaling
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.TextPath.XScale))]
  public bool? XScale
  {
    get => _XScale ??= GetValueProperty<bool>(GetBackstageElement()?.XScale);
    set => UpdateField(ref _XScale, value);
  }

  private bool? _XScale;

  /// <summary>
  ///   Text Path Text
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.TextPath.String))]
  public string? String
  {
    get => _String ??= GetStringProperty(GetBackstageElement()?.String);
    set => UpdateStringField(ref _String, value);
  }

  private string? _String;
}