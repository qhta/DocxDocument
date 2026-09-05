namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Shape Adjust.
/// </summary>
[OpenXmlType(typeof(DXDD.Adjust))]
[DataContract]
[XmlRoot("Adjust", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class Adjust: ModelElement<DXDD.Adjust>
{
  /// <summary>
  ///   Adjust Handle Index
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Adjust.Index))]
  public UInt32? Index
  {
    get => GetValueProperty<uint>(ref _Index, GetBackstageElement()?.Index);
    set => UpdateField(ref _Index, value);
  }
  private UInt32? _Index;

  /// <summary>
  ///   Value
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Adjust.Val))]
  public Double? Val
  {
    get => GetValueProperty<Double>(ref _Val, GetBackstageElement()?.Val);
    set => UpdateField(ref _Val, value);
  }
  private Double? _Val;
}