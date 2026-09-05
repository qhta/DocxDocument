namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a numeric data point in a chart.
/// </summary>
[OpenXmlType(typeof(DXDC.NumericPoint))]
[DataContract]
[XmlRoot("NumericPoints", Namespace = "DocumentModel.Drawings.Charts")]
public partial class NumericPoints: ModelElement<DXDC.NumericPoint>
{
  /// <summary>
  ///   Index of the numeric point.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.NumericPoint.Index))]
  public UInt32? Index
  {
    get => GetValueProperty<uint>(ref _Index, GetBackstageElement()?.Index);
    set => UpdateField(ref _Index, value);
  }

  private UInt32? _Index;

  /// <summary>
  ///   Format code for the numeric value.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.NumericPoint.FormatCode))]
  public string? FormatCode
  {
    get => GetStringProperty(ref _FormatCode, GetBackstageElement()?.FormatCode);
    set => UpdateStringField(ref _FormatCode, value);
  }

  private string? _FormatCode;

  /// <summary>
  ///   Numeric value of the point.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.NumericPoint.NumericValue))]
  public string? NumericValue
  {
    get => GetStringProperty(ref _NumericValue, GetBackstageElement()?.NumericValue);
    set => UpdateStringField(ref _NumericValue, value);
  }

  private string? _NumericValue;
}