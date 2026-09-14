namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a cache of multi-level string values for a chart.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.Level</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.MultiLevelStringCache))]
[DataContract]
[XmlRoot("MultiLevelStringCache", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(MultiLevelStringReference))]
public partial class MultiLevelStringCache: ModelElement<DXDC.MultiLevelStringCache>
{
  /// <summary>
  ///   Number of points in the cache.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.MultiLevelStringCache.PointCount))]
  public UInt32? PointCount
  {
    get => GetProperty<uint>(ref _PointCount, GetBackstageObject()?.PointCount);
    set => SetProperty(ref _PointCount, value);
  }
  private UInt32? _PointCount;

  /// <summary>
  ///   Collection of levels defining the hierarchical string data.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Level))]
  public Levels? Levels
  {
    get => GetElement<Levels, DXDC.Level>(ref _Levels, GetBackstageObject());
    set => SetProperty(ref _Levels, value);
  }
  private Levels? _Levels;

  /// <summary>
  ///   Collection of extension elements for additional cache customization.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetElement<IExtensionList, DXDC.ExtensionList>(ref _ExtensionList, GetBackstageObject());
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}
