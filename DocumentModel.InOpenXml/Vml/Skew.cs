namespace DocumentModel.Vml;

/// <summary>
///   Skew Transform.
/// </summary>
[OpenXmlType(typeof(DXVO.Skew))]
[DataContract]
[XmlRoot("Skew", Namespace = "DocumentModel.Vml")]
public partial class Skew: ModelElement<DXVO.Skew>
{
  /// <summary>
  ///   VML Extension Handling Behavior
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Skew.Extension))]
  public ExtensionHandlingBehavior? Extension
  {
    get => _Extension ??= GetValueProperty<ExtensionHandlingBehavior>(GetBackstageElement()?.Extension);
    set => UpdateField(ref _Extension, value, nameof(Extension));
  }

  private ExtensionHandlingBehavior? _Extension;

  /// <summary>
  ///   Skew ID
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Skew.Id))]
  public string? Id
  {
    get => _Id ??= GetStringProperty(GetBackstageElement()?.Id);
    set => UpdateStringField(ref _Id, value, nameof(Id));
  }

  private string? _Id;

  /// <summary>
  ///   Skew Toggle
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Skew.On))]
  public bool? On
  {
    get => _On ??= GetValueProperty<bool>(GetBackstageElement()?.On);
    set => UpdateField(ref _On, value, nameof(On));
  }

  private bool? _On;

  /// <summary>
  ///   Skew Offset
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Skew.Offset))]
  public string? Offset
  {
    get => _Offset ??= GetStringProperty(GetBackstageElement()?.Offset);
    set => UpdateStringField(ref _Offset, value, nameof(Offset));
  }

  private string? _Offset;

  /// <summary>
  ///   Skew Origin
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Skew.Origin))]
  public string? Origin
  {
    get => _Origin ??= GetStringProperty(GetBackstageElement()?.Origin);
    set => UpdateStringField(ref _Origin, value, nameof(Origin));
  }

  private string? _Origin;

  /// <summary>
  ///   Skew Perspective Matrix
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Skew.Matrix))]
  public string? Matrix
  {
    get => _Matrix ??= GetStringProperty(GetBackstageElement()?.Matrix);
    set => UpdateStringField(ref _Matrix, value, nameof(Matrix));
  }

  private string? _Matrix;
}