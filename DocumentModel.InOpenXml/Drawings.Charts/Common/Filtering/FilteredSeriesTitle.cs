namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents a filtered series title for a chart, including the chart text.
/// </summary>
[OpenXmlType(typeof(DXO13DC.FilteredSeriesTitle))]
[DataContract]
[XmlRoot("FilteredSeriesTitle", Namespace = "DocumentModel.Drawings.Charts")]
public partial class FilteredSeriesTitle : ModelElement<DXO13DC.FilteredSeriesTitle>
{
  /// <summary>
  ///   Chart text associated with the filtered series title.
  /// </summary>
  [DataMember]
  [OpenXmlType(typeof(DXO13DC.ChartText))]
  [OpenXmlProperty(nameof(DXO13DC.FilteredSeriesTitle.ChartText))]
  public ChartText? ChartText
  {
    get => GetProperty(ref _ChartText, GetBackstageElement()?.ChartText);
    set => UpdateField(ref _ChartText, value);
  }
  private ChartText? _ChartText;
}