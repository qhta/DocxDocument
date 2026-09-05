namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Parameter.
/// </summary>
[OpenXmlType(typeof(DXDD.Parameter))]
[DataContract]
[XmlRoot("Parameter", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class Parameter: ModelElement<DXDD.Parameter>
{
  /// <summary>
  ///   Parameter Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Parameter.Type))]
  public ParameterId? Type
  {
    get => GetValueProperty<ParameterId>(ref _Type, GetBackstageElement()?.Type);
    set => UpdateField(ref _Type, value);
  }

  private ParameterId? _Type;

  /// <summary>
  ///   Value
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Parameter.Val))]
  public string? Val
  {
    get => GetStringProperty(ref _Val, GetBackstageElement()?.Val);
    set => UpdateStringField(ref _Val, value);
  }

  private string? _Val;
}