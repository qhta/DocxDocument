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
    get => GetStringProperty(ref _FormatCode, GetBackstageElement()?.FormatCode);
    set => UpdateStringField(ref _FormatCode, value);
  }

  private string? _FormatCode;

  /// <summary>
  ///   Number of points in the data set.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.NumberDataType.PointCount))]
  public UInt32? PointCount
  {
    get => GetValueProperty<uint>(ref _PointCount, GetBackstageElement()?.PointCount);
    set => UpdateField(ref _PointCount, value);
  }

  private UInt32? _PointCount;
}