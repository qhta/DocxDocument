namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a numeric data point in a chart.
/// </summary>
[OpenXmlType(typeof(DXDC.NumericPoint))]
[DataContract]
[XmlRoot("NumericPoints", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(NumberDataType))]
[ChildOf(typeof(NumberingCache))]
[ChildOf(typeof(NumberLiteral))]
public partial class NumericPoints: ModelElement<DXDC.NumericPoint>
{
  /// <summary>
  ///   Index of the numeric point.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.NumericPoint.Index))]
  public UInt32? Index
  {
    get => GetProperty<uint>(ref _Index, GetBackstageObject()?.Index);
    set => SetProperty(ref _Index, value);
  }
  private UInt32? _Index;

  /// <summary>
  ///   Format code for the numeric value.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.NumericPoint.FormatCode))]
  public string? FormatCode
  {
    get => GetProperty(ref _FormatCode, GetBackstageObject()?.FormatCode);
    set => SetProperty(ref _FormatCode, value);
  }
  private string? _FormatCode;

  /// <summary>
  ///   Numeric value of the point.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.NumericPoint.NumericValue))]
  public string? NumericValue
  {
    get => GetProperty(ref _NumericValue, GetBackstageObject()?.NumericValue);
    set => SetProperty(ref _NumericValue, value);
  }
  private string? _NumericValue;
}