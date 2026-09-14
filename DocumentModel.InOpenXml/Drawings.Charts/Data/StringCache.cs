namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a cache of string values for a chart data source.
///   This class stores the number of points, the actual string points, and any extension data associated with the string cache.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.StringPoint</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.StringCache))]
[DataContract]
[XmlRoot("StringCache", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(StringReference))]
public partial class StringCache: ModelElement<DXDC.StringCache>
{
  /// <summary>
  ///   Number of string points stored in the cache.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.StringCache.PointCount))]
  public UInt32? PointCount
  {
    get => GetProperty<uint>(ref _PointCount, GetBackstageObject()?.PointCount);
    set => SetProperty(ref _PointCount, value);
  }
  private UInt32? _PointCount;

  /// <summary>
  ///   Collection of string points containing the cached values.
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
  ///   Extension elements for additional string data properties.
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
