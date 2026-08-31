namespace DocumentModel.Vml;

/// <summary>
///   Shape Reference.
/// </summary>
[OpenXmlType(typeof(DXVO.Proxy))]
[DataContract]
[XmlRoot("Proxy", Namespace = "DocumentModel.Vml")]
public partial class Proxy: ModelElement<DXVO.Proxy>
{
  /// <summary>
  ///   Start Point Connection Flag
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Proxy.Start))]
  public bool? Start
  {
    get => _Start ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.Start);
    set => UpdateField(ref _Start, value, nameof(Start));
  }

  private bool? _Start;

  /// <summary>
  ///   End Point Connection Flag
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Proxy.End))]
  public bool? End
  {
    get => _End ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.End);
    set => UpdateField(ref _End, value, nameof(End));
  }

  private bool? _End;

  /// <summary>
  ///   Proxy Shape Reference
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Proxy.ShapeReference))]
  public string? ShapeReference
  {
    get => _ShapeReference ??= (string?)GetProperty<string?>(GetBackstageElement()?.ShapeReference);
    set => UpdateField(ref _ShapeReference, value, nameof(ShapeReference));
  }

  private string? _ShapeReference;

  /// <summary>
  ///   Connection Location
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Proxy.ConnectionLocation))]
  public Int32? ConnectionLocation
  {
    get => _ConnectionLocation ??= (Int32?)GetProperty<Int32?>(GetBackstageElement()?.ConnectionLocation);
    set => UpdateField(ref _ConnectionLocation, value, nameof(ConnectionLocation));
  }

  private Int32? _ConnectionLocation;
}