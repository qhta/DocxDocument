namespace DocumentModel.Vml;

/// <summary>
///   Shape Reference.
/// </summary>
[OpenXmlType(typeof(DXVO.Proxy))]
[DataContract]
[XmlRoot("Proxy", Namespace = "DocumentModel.Vml")]
[ChildOf(typeof(Rule))]
public partial class Proxy: ModelElement<DXVO.Proxy>
{
  /// <summary>
  ///   Start Point Connection Flag
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Proxy.Start))]
  public bool? Start
  {
    get => GetProperty<bool>(ref _Start, GetBackstageObject()?.Start);
    set => SetProperty(ref _Start, value);
  }
  private bool? _Start;

  /// <summary>
  ///   End Point Connection Flag
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Proxy.End))]
  public bool? End
  {
    get => GetProperty<bool>(ref _End, GetBackstageObject()?.End);
    set => SetProperty(ref _End, value);
  }
  private bool? _End;

  /// <summary>
  ///   Proxy Shape Reference
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Proxy.ShapeReference))]
  public string? ShapeReference
  {
    get => GetProperty(ref _ShapeReference, GetBackstageObject()?.ShapeReference);
    set => SetProperty(ref _ShapeReference, value);
  }
  private string? _ShapeReference;

  /// <summary>
  ///   Connection Location
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVO.Proxy.ConnectionLocation))]
  public Int32? ConnectionLocation
  {
    get => GetProperty<int>(ref _ConnectionLocation, GetBackstageObject()?.ConnectionLocation);
    set => SetProperty(ref _ConnectionLocation, value);
  }
  private Int32? _ConnectionLocation;
}