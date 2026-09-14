namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a cache of numeric values for a chart data source.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.NumericPoints</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.NumberingCache))]
[DataContract]
[XmlRoot("NumberingCache", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(NumberReference))]
public partial class NumberingCache: ModelElement<DXDC.NumberingCache>
{
  /// <summary>
  ///   Format code applied to the cached numeric values.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.NumberingCache.FormatCode))]
  public string? FormatCode
  {
    get => GetProperty(ref _FormatCode, GetBackstageObject()?.FormatCode);
    set => SetProperty(ref _FormatCode, value);
  }
  private string? _FormatCode;

  /// <summary>
  ///   Number of numeric points in the cache.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.NumberingCache.PointCount))]
  public UInt32? PointCount
  {
    get => GetProperty<uint>(ref _PointCount, GetBackstageObject()?.PointCount);
    set => SetProperty(ref _PointCount, value);
  }
  private UInt32? _PointCount;

  /// <summary>
  ///   Collection of numeric points stored in the cache.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.NumericPoint))]
  public NumericPoints? NumericPoints
  {
    get => GetElement<NumericPoints, DXDC.NumericPoint>(ref _NumericPoints, GetBackstageObject());
    set => SetProperty(ref _NumericPoints, value);
  }
  private NumericPoints? _NumericPoints;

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
