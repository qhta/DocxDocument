namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents base data for a numeric data source type.
/// </summary>
[OpenXmlType(typeof(DXDC.NumberDataType))]
[DataContract]
[XmlRoot("NumberDataType", Namespace = "DocumentModel.Drawings.Charts")]
public partial class NumberDataType: ModelElement<DXDC.NumberDataType>
{
  /// <summary>
  ///   Format code applied to the numeric data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.NumberDataType.FormatCode))]
  public string? FormatCode
  {
    get => _FormatCode ??= (string?)GetProperty<string?>(GetBackstageElement()?.FormatCode);
    set => UpdateField(ref _FormatCode, value, nameof(FormatCode));
  }

  private string? _FormatCode;

  /// <summary>
  ///   Number of points in the data set.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.NumberDataType.PointCount))]
  public UInt32? PointCount
  {
    get => _PointCount ??= (UInt32?)GetProperty<UInt32?>(GetBackstageElement()?.PointCount);
    set => UpdateField(ref _PointCount, value, nameof(PointCount));
  }

  private UInt32? _PointCount;
}