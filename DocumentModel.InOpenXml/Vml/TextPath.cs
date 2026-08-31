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
    get => _Id ??= (string?)GetProperty<string?>(GetBackstageElement()?.Id);
    set => UpdateField(ref _Id, value, nameof(Id));
  }

  private string? _Id;

  /// <summary>
  ///   Shape Styling Properties
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.TextPath.Style))]
  public string? Style
  {
    get => _Style ??= (string?)GetProperty<string?>(GetBackstageElement()?.Style);
    set => UpdateField(ref _Style, value, nameof(Style));
  }

  private string? _Style;

  /// <summary>
  ///   Text Path Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.TextPath.On))]
  public bool? On
  {
    get => _On ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.On);
    set => UpdateField(ref _On, value, nameof(On));
  }

  private bool? _On;

  /// <summary>
  ///   Shape Fit Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.TextPath.FitShape))]
  public bool? FitShape
  {
    get => _FitShape ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.FitShape);
    set => UpdateField(ref _FitShape, value, nameof(FitShape));
  }

  private bool? _FitShape;

  /// <summary>
  ///   Path Fit Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.TextPath.FitPath))]
  public bool? FitPath
  {
    get => _FitPath ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.FitPath);
    set => UpdateField(ref _FitPath, value, nameof(FitPath));
  }

  private bool? _FitPath;

  /// <summary>
  ///   Text Path Trim Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.TextPath.Trim))]
  public bool? Trim
  {
    get => _Trim ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.Trim);
    set => UpdateField(ref _Trim, value, nameof(Trim));
  }

  private bool? _Trim;

  /// <summary>
  ///   Text X-Scaling
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.TextPath.XScale))]
  public bool? XScale
  {
    get => _XScale ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.XScale);
    set => UpdateField(ref _XScale, value, nameof(XScale));
  }

  private bool? _XScale;

  /// <summary>
  ///   Text Path Text
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXV.TextPath.String))]
  public string? String
  {
    get => _String ??= (string?)GetProperty<string?>(GetBackstageElement()?.String);
    set => UpdateField(ref _String, value, nameof(String));
  }

  private string? _String;
}