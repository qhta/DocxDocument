namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a range of data labels in a chart, defined by a formula and an associated cache.
///   This class allows referencing a cell range for data labels and storing cached values for efficient access and rendering.
/// </summary>
[OpenXmlType(typeof(DXO13DC.DataLabelsRange))]
[DataContract]
[XmlRoot("DataLabelsRange", Namespace = "DocumentModel.Drawings.Charts")]
public partial class DataLabelsRange: ModelElement<DXO13DC.DataLabelsRange>
{
  /// <summary>
  ///   Formula that defines the cell range used for the data labels.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DC.DataLabelsRange.Formula))]
  public string? Formula
  {
    get => _Formula ??= (string?)GetProperty<string?>(GetBackstageElement()?.Formula);
    set => UpdateField(ref _Formula, value, nameof(Formula));
  }

  private string? _Formula;

  /// <summary>
  ///   Cache containing the values and metadata for the data labels range.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO13DC.DataLabelsRangeChache))]
  public DataLabelsRangeCache? DataLabelsRangeCache
  {
    get => _DataLabelsRangeCache ??=
      GetElement<DataLabelsRangeCache, DXO13DC.DataLabelsRangeChache>(GetBackstageElement());
    set => UpdateField(ref _DataLabelsRangeCache, value, nameof(DataLabelsRangeCache));
  }

  private DataLabelsRangeCache? _DataLabelsRangeCache;
}