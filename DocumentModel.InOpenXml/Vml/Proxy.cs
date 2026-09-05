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
    get => GetValueProperty<bool>(ref _Start, GetBackstageElement()?.Start);
    set => UpdateField(ref _Start, value);
  }

  private bool? _Start;

  /// <summary>
  ///   End Point Connection Flag
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Proxy.End))]
  public bool? End
  {
    get => GetValueProperty<bool>(ref _End, GetBackstageElement()?.End);
    set => UpdateField(ref _End, value);
  }

  private bool? _End;

  /// <summary>
  ///   Proxy Shape Reference
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Proxy.ShapeReference))]
  public string? ShapeReference
  {
    get => GetStringProperty(ref _ShapeReference, GetBackstageElement()?.ShapeReference);
    set => UpdateStringField(ref _ShapeReference, value);
  }

  private string? _ShapeReference;

  /// <summary>
  ///   Connection Location
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Proxy.ConnectionLocation))]
  public Int32? ConnectionLocation
  {
    get => GetValueProperty<int>(ref _ConnectionLocation, GetBackstageElement()?.ConnectionLocation);
    set => UpdateField(ref _ConnectionLocation, value);
  }

  private Int32? _ConnectionLocation;
}