namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents text associated with a chart series.
///   This class defines either a reference to a string data source or a direct numeric value used as text.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.StringReference</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.SeriesText))]
[DataContract]
[XmlRoot("SeriesText", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(AreaChartSeries))]
[ChildOf(typeof(BarChartSeries))]
[ChildOf(typeof(BubbleChartSeries))]
[ChildOf(typeof(LineChartSeries))]
[ChildOf(typeof(PieChartSeries))]
[ChildOf(typeof(RadarChartSeries))]
[ChildOf(typeof(ScatterChartSeries))]
[ChildOf(typeof(SurfaceChartSeries))]
public partial class SeriesText: ModelElement<DXDC.SeriesText>
{
  /// <summary>
  ///   Reference to a string data source used for the series text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.SeriesText.StringReference))]
  public StringReference? StringReference
  {
    get => GetProperty<StringReference>(ref _StringReference, GetBackstageObject()?.StringReference);
    set => SetProperty(ref _StringReference, value);
  }
  private StringReference? _StringReference;

  /// <summary>
  ///   Numeric value displayed as text for the series.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.SeriesText.NumericValue))]
  public string? NumericValue
  {
    get => GetProperty(ref _NumericValue, GetBackstageObject()?.NumericValue);
    set => SetProperty(ref _NumericValue, value);
  }
  private string? _NumericValue;
}
