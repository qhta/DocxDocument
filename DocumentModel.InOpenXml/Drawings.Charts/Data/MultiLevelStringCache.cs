namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a cache of multi-level string values for a chart.
/// </summary>
[OpenXmlType(typeof(DXDC.MultiLevelStringCache))]
[DataContract]
[XmlRoot("MultiLevelStringCache", Namespace = "DocumentModel.Drawings.Charts")]
public partial class MultiLevelStringCache: ModelElement<DXDC.MultiLevelStringCache>
{
  /// <summary>
  ///   Number of points in the cache.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.MultiLevelStringCache.PointCount))]
  public UInt32? PointCount
  {
    get => _PointCount ??= GetValueProperty<uint>(GetBackstageElement()?.PointCount);
    set => UpdateField(ref _PointCount, value, nameof(PointCount));
  }

  private UInt32? _PointCount;

  /// <summary>
  ///   Collection of levels defining the hierarchical string data.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Level))]
  public Levels? Levels
  {
    get => GetElement<Levels, DXDC.Level>(ref _Levels, GetBackstageElement());
    set => UpdateField(ref _Levels, value, nameof(Levels));
  }

  private Levels? _Levels;

  /// <summary>
  ///   Collection of extension elements for additional cache customization.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetElement<IExtensionList, DXDC.ExtensionList>(ref _ExtensionList, GetBackstageElement());
    set => UpdateField(ref _ExtensionList, value, nameof(ExtensionList));
  }

  private IExtensionList? _ExtensionList;
}