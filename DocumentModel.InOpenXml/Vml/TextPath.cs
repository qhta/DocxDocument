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
    get => GetStringProperty(ref _Id, GetBackstageElement()?.Id);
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
    get => GetStringProperty(ref _Style, GetBackstageElement()?.Style);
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
    get => GetValueProperty<bool>(ref _On, GetBackstageElement()?.On);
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
    get => GetValueProperty<bool>(ref _FitShape, GetBackstageElement()?.FitShape);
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
    get => GetValueProperty<bool>(ref _FitPath, GetBackstageElement()?.FitPath);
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
    get => GetValueProperty<bool>(ref _Trim, GetBackstageElement()?.Trim);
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
    get => GetValueProperty<bool>(ref _XScale, GetBackstageElement()?.XScale);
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
    get => GetStringProperty(ref _String, GetBackstageElement()?.String);
    set => UpdateStringField(ref _String, value);
  }

  private string? _String;
}