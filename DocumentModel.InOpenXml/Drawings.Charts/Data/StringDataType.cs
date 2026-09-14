namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents base data for a string data source type.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.StringPoint</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.StringDataType))]
[DataContract]
[XmlRoot("StringDataType", Namespace = "DocumentModel.Drawings.Charts")]
public partial class StringDataType: ModelElement<DXDC.StringDataType>
{
  /// <summary>
  ///   Number of points in the string data set.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.StringDataType.PointCount))]
  public UInt32? PointCount
  {
    get => GetProperty<uint>(ref _PointCount, GetBackstageObject()?.PointCount);
    set => SetProperty(ref _PointCount, value);
  }
  private UInt32? _PointCount;
}
