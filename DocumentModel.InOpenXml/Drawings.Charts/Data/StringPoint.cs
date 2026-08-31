namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a single string data point in a chart.
/// </summary>
[OpenXmlType(typeof(DXDC.StringPoint))]
[DataContract]
[XmlRoot("StringPoint", Namespace = "DocumentModel.Drawings.Charts")]
public partial class StringPoint: ModelElement<DXDC.StringPoint>
{
  /// <summary>
  ///   Index of the string point within the collection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.StringPoint.Index))]
  public UInt32? Index
  {
    get => _Index ??= (UInt32?)GetProperty<UInt32?>(GetBackstageElement()?.Index);
    set => UpdateField(ref _Index, value, nameof(Index));
  }

  private UInt32? _Index;

  /// <summary>
  ///   Text value of the string point.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.StringPoint.NumericValue))]
  public string? NumericValue
  {
    get => _NumericValue ??= (string?)GetProperty<string?>(GetBackstageElement()?.NumericValue);
    set => UpdateField(ref _NumericValue, value, nameof(NumericValue));
  }

  private string? _NumericValue;
}