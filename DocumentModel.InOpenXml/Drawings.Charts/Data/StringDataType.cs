namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents base data for a string data source type.
/// </summary>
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
    get => _PointCount ??= (UInt32?)GetProperty<UInt32?>(GetBackstageElement()?.PointCount);
    set => UpdateField(ref _PointCount, value, nameof(PointCount));
  }

  private UInt32? _PointCount;
}