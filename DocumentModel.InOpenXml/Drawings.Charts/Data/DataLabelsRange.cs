namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a range of data labels in a chart, defined by a formula and an associated cache.
///   This class allows referencing a cell range for data labels and storing cached values for efficient access and rendering.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.DataLabelsRangeCache</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO13DC.DataLabelsRange))]
[DataContract]
[XmlRoot("DataLabelsRange", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(AreaSerExtension))]
[ChildOf(typeof(BarSerExtension))]
[ChildOf(typeof(BubbleSerExtension))]
[ChildOf(typeof(LineSerExtension))]
[ChildOf(typeof(PieSerExtension))]
[ChildOf(typeof(RadarSerExtension))]
[ChildOf(typeof(ScatterSerExtension))]
[ChildOf(typeof(DMD.GraphicData))]
public partial class DataLabelsRange: ModelElement<DXO13DC.DataLabelsRange>
{
  /// <summary>
  ///   Formula that defines the cell range used for the data labels.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DC.DataLabelsRange.Formula))]
  public string? Formula
  {
    get => GetProperty(ref _Formula, GetBackstageObject()?.Formula);
    set => SetProperty(ref _Formula, value);
  }
  private string? _Formula;

  /// <summary>
  ///   Cache containing the values and metadata for the data labels range.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO13DC.DataLabelsRangeChache))]
  public DataLabelsRangeCache? DataLabelsRangeCache
  {
    get => GetElement<DataLabelsRangeCache, DXO13DC.DataLabelsRangeChache>(ref _DataLabelsRangeCache, GetBackstageObject());
    set => SetProperty(ref _DataLabelsRangeCache, value);
  }
  private DataLabelsRangeCache? _DataLabelsRangeCache;
}
