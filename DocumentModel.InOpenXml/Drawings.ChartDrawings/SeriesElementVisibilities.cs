namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the SeriesElementVisibilities Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.SeriesElementVisibilities))]
[DataContract]
[XmlRoot("SeriesElementVisibilities", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class SeriesElementVisibilities: ModelElement<DXO16DCD.SeriesElementVisibilities>
{
  /// <summary>
  /// Specifies the connector lines.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.SeriesElementVisibilities.ConnectorLines))]
  public bool? ConnectorLines
  {
    get => GetValueProperty<bool>(ref _ConnectorLines, GetBackstageElement()?.ConnectorLines);
    set => UpdateField(ref _ConnectorLines, value);
  }

  private bool? _ConnectorLines;

  /// <summary>
  /// Specifies the mean line.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.SeriesElementVisibilities.MeanLine))]
  public bool? MeanLine
  {
    get => GetValueProperty<bool>(ref _MeanLine, GetBackstageElement()?.MeanLine);
    set => UpdateField(ref _MeanLine, value);
  }

  private bool? _MeanLine;

  /// <summary>
  /// Specifies the mean marker.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.SeriesElementVisibilities.MeanMarker))]
  public bool? MeanMarker
  {
    get => GetValueProperty<bool>(ref _MeanMarker, GetBackstageElement()?.MeanMarker);
    set => UpdateField(ref _MeanMarker, value);
  }

  private bool? _MeanMarker;

  /// <summary>
  /// Specifies the nonoutliers.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.SeriesElementVisibilities.Nonoutliers))]
  public bool? Nonoutliers
  {
    get => GetValueProperty<bool>(ref _Nonoutliers, GetBackstageElement()?.Nonoutliers);
    set => UpdateField(ref _Nonoutliers, value);
  }

  private bool? _Nonoutliers;

  /// <summary>
  /// Specifies the outliers.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.SeriesElementVisibilities.Outliers))]
  public bool? Outliers
  {
    get => GetValueProperty<bool>(ref _Outliers, GetBackstageElement()?.Outliers);
    set => UpdateField(ref _Outliers, value);
  }

  private bool? _Outliers;
}