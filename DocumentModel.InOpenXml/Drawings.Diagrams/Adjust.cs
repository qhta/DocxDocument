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
    get => GetProperty<uint>(ref _Index, GetBackstageElement()?.Index);
    set => SetProperty(ref _Index, value);
  }
  private UInt32? _Index;

  /// <summary>
  ///   Value
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Adjust.Val))]
  public Double? Val
  {
    get => GetProperty<Double>(ref _Val, GetBackstageElement()?.Val);
    set => SetProperty(ref _Val, value);
  }
  private Double? _Val;
}