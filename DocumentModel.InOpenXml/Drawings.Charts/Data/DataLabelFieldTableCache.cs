namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a cache of data label field table values for a chart.
///   This class provides storage for the number of points, the string values for each point, and any associated extension data.
///   The cache is used to optimize access to custom data label fields and their values.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.StringPoint</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO13DC.DataLabelFieldTableCache))]
[DataContract]
[XmlRoot("DataLabelFieldTableCache", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(DataLabelFieldTableEntry))]
public partial class DataLabelFieldTableCache: ModelElement<DXO13DC.DataLabelFieldTableCache>
{
  /// <summary>
  ///   Number of data points represented in the field table cache.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DC.DataLabelFieldTableCache.PointCount))]
  public UInt32? PointCount
  {
    get => GetProperty<uint>(ref _PointCount, GetBackstageObject()?.PointCount);
    set => SetProperty(ref _PointCount, value);
  }
  private UInt32? _PointCount;

  /// <summary>
  ///   Collection of string values for each data point in the cache.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.StringPoint))]
  public StringPoints? StringPoints
  {
    get => GetElement<StringPoints, DXDC.StringPoint>(ref _StringPoints, GetBackstageObject());
    set => SetProperty(ref _StringPoints, value);
  }
  private StringPoints? _StringPoints;

  /// <summary>
  ///   Extension elements for additional cache customization or metadata.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.StrDataExtensionList))]
  public StrDataExtension? StrDataExtension
  {
    get => GetElement<StrDataExtension, DXDC.StrDataExtensionList>(ref _StrDataExtension, GetBackstageObject());
    set => SetProperty(ref _StrDataExtension, value);
  }
  private StrDataExtension? _StrDataExtension;
}
