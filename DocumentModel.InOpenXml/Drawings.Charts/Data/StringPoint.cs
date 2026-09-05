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
    get => GetValueProperty<uint>(ref _Index, GetBackstageElement()?.Index);
    set => UpdateField(ref _Index, value);
  }

  private UInt32? _Index;

  /// <summary>
  ///   Text value of the string point.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.StringPoint.NumericValue))]
  public string? NumericValue
  {
    get => GetStringProperty(ref _NumericValue, GetBackstageElement()?.NumericValue);
    set => UpdateStringField(ref _NumericValue, value);
  }

  private string? _NumericValue;
}