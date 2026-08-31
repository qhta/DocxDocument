namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a cache of values for a data labels range in a chart.
///   This class stores the number of points, the string values for each point, and any associated extension data.
///   The cache is used to optimize access to the values referenced by a data labels range formula.
/// </summary>
[OpenXmlType(typeof(DXO13DC.DataLabelsRangeChache))]
[DataContract]
[XmlRoot("DataLabelsRangeCache", Namespace = "DocumentModel.Drawings.Charts")]
public partial class DataLabelsRangeCache: ModelElement<DXO13DC.DataLabelsRangeChache>
{
  /// <summary>
  ///   Number of data points represented in the data labels range cache.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DC.DataLabelsRangeChache.PointCount))]
  public UInt32? PointCount
  {
    get => _PointCount ??= (UInt32?)GetProperty<UInt32?>(GetBackstageElement()?.PointCount);
    set => UpdateField(ref _PointCount, value, nameof(PointCount));
  }

  private UInt32? _PointCount;

  /// <summary>
  ///   Collection of string values for each data point in the cache.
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
  ///   Extension elements for additional cache customization or metadata.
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