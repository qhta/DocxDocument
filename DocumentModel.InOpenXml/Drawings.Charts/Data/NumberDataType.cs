namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents base data for a numeric data source type.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.NumericPoints</description></item>
/// </list>
/// </remarks>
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
    get => GetProperty(ref _FormatCode, GetBackstageObject()?.FormatCode);
    set => SetProperty(ref _FormatCode, value);
  }
  private string? _FormatCode;

  /// <summary>
  ///   Number of points in the data set.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.NumberDataType.PointCount))]
  public UInt32? PointCount
  {
    get => GetProperty<uint>(ref _PointCount, GetBackstageObject()?.PointCount);
    set => SetProperty(ref _PointCount, value);
  }
  private UInt32? _PointCount;
}
