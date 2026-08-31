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
    get => _Index ??= (UInt32?)GetProperty<UInt32?>(GetBackstageElement()?.Index);
    set => UpdateField(ref _Index, value, nameof(Index));
  }
  private UInt32? _Index;

  /// <summary>
  ///   Value
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Adjust.Val))]
  public Double? Val
  {
    get => _Val ??= (Double?)GetProperty<Double?>(GetBackstageElement()?.Val);
    set => UpdateField(ref _Val, value, nameof(Val));
  }
  private Double? _Val;
}