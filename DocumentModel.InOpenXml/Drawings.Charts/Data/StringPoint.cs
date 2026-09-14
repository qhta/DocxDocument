namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a single string data point in a chart.
/// </summary>
[OpenXmlType(typeof(DXDC.StringPoint))]
[DataContract]
[XmlRoot("StringPoint", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(DataLabelFieldTableCache))]
[ChildOf(typeof(DataLabelsRangeCache))]
[ChildOf(typeof(Level))]
[ChildOf(typeof(StringCache))]
[ChildOf(typeof(StringDataType))]
[ChildOf(typeof(StringLiteral))]
public partial class StringPoint: ModelElement<DXDC.StringPoint>
{
  /// <summary>
  ///   Index of the string point within the collection.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.StringPoint.Index))]
  public UInt32? Index
  {
    get => GetProperty<uint>(ref _Index, GetBackstageObject()?.Index);
    set => SetProperty(ref _Index, value);
  }
  private UInt32? _Index;

  /// <summary>
  ///   Text value of the string point.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.StringPoint.NumericValue))]
  public string? NumericValue
  {
    get => GetProperty(ref _NumericValue, GetBackstageObject()?.NumericValue);
    set => SetProperty(ref _NumericValue, value);
  }
  private string? _NumericValue;
}