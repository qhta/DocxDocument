namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a cache of string values for a chart data source.
///   This class stores the number of points, the actual string points, and any extension data associated with the string cache.
/// </summary>
[OpenXmlType(typeof(DXDC.StringCache))]
[DataContract]
[XmlRoot("StringCache", Namespace = "DocumentModel.Drawings.Charts")]
public partial class StringCache: ModelElement<DXDC.StringCache>
{
  /// <summary>
  ///   Number of string points stored in the cache.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.StringCache.PointCount))]
  public UInt32? PointCount
  {
    get => _PointCount ??= (UInt32?)GetProperty<UInt32?>(GetBackstageElement()?.PointCount);
    set => UpdateField(ref _PointCount, value, nameof(PointCount));
  }

  private UInt32? _PointCount;

  /// <summary>
  ///   Collection of string points containing the cached values.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.StringPoint))]
  public StringPoints? StringPoints
  {
    get => _StringPoints ??= GetElement<StringPoints, DXDC.StringPoint>(GetBackstageElement());
    set => UpdateField(ref _StringPoints, value, nameof(StringPoints));
  }

  private StringPoints? _StringPoints;

  /// <summary>
  ///   Extension elements for additional string data properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.StrDataExtensionList))]
  public StrDataExtension? StrDataExtension
  {
    get => _StrDataExtension ??= GetElement<StrDataExtension, DXDC.StrDataExtensionList>(GetBackstageElement());
    set => UpdateField(ref _StrDataExtension, value, nameof(StrDataExtension));
  }

  private StrDataExtension? _StrDataExtension;
}