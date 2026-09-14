namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Parameter.
/// </summary>
[OpenXmlType(typeof(DXDD.Parameter))]
[DataContract]
[XmlRoot("Parameter", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(Algorithm))]
public partial class Parameter: ModelElement<DXDD.Parameter>
{
  /// <summary>
  ///   Parameter Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Parameter.Type))]
  public ParameterId? Type
  {
    get => GetProperty<ParameterId>(ref _Type, GetBackstageObject()?.Type);
    set => SetProperty(ref _Type, value);
  }
  private ParameterId? _Type;

  /// <summary>
  ///   Value
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Parameter.Val))]
  public string? Val
  {
    get => GetProperty(ref _Val, GetBackstageObject()?.Val);
    set => SetProperty(ref _Val, value);
  }
  private string? _Val;
}