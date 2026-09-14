namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents a filtered series title for a chart, including the chart text.
/// </summary>
[OpenXmlType(typeof(DXO13DC.FilteredSeriesTitle))]
[DataContract]
[XmlRoot("FilteredSeriesTitle", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(AreaSerExtension))]
[ChildOf(typeof(BarSerExtension))]
[ChildOf(typeof(LineSerExtension))]
[ChildOf(typeof(PieSerExtension))]
[ChildOf(typeof(RadarSerExtension))]
[ChildOf(typeof(ScatterSerExtension))]
[ChildOf(typeof(SurfaceSerExtension))]
[ChildOf(typeof(DMD.GraphicData))]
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
    get => GetProperty(ref _ChartText, GetBackstageObject()?.ChartText);
    set => SetProperty(ref _ChartText, value);
  }
  private ChartText? _ChartText;
}