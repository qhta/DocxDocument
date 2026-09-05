namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the NumericValue Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.NumericValue))]
[DataContract]
[XmlRoot("NumericValue", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class NumericValue: ModelElement<DXO16DCD.NumericValue>
{
  /// <summary>
  /// Specifies the idx.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.NumericValue.Idx))]
  public UInt32? Idx
  {
    get => GetValueProperty<uint>(ref _Idx, GetBackstageElement()?.Idx);
    set => UpdateField(ref _Idx, value);
  }

  private UInt32? _Idx;
}