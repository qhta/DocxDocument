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
    get => _ConnectorLines ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.ConnectorLines);
    set => UpdateField(ref _ConnectorLines, value, nameof(ConnectorLines));
  }

  private bool? _ConnectorLines;

  /// <summary>
  /// Specifies the mean line.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.SeriesElementVisibilities.MeanLine))]
  public bool? MeanLine
  {
    get => _MeanLine ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.MeanLine);
    set => UpdateField(ref _MeanLine, value, nameof(MeanLine));
  }

  private bool? _MeanLine;

  /// <summary>
  /// Specifies the mean marker.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.SeriesElementVisibilities.MeanMarker))]
  public bool? MeanMarker
  {
    get => _MeanMarker ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.MeanMarker);
    set => UpdateField(ref _MeanMarker, value, nameof(MeanMarker));
  }

  private bool? _MeanMarker;

  /// <summary>
  /// Specifies the nonoutliers.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.SeriesElementVisibilities.Nonoutliers))]
  public bool? Nonoutliers
  {
    get => _Nonoutliers ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.Nonoutliers);
    set => UpdateField(ref _Nonoutliers, value, nameof(Nonoutliers));
  }

  private bool? _Nonoutliers;

  /// <summary>
  /// Specifies the outliers.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.SeriesElementVisibilities.Outliers))]
  public bool? Outliers
  {
    get => _Outliers ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.Outliers);
    set => UpdateField(ref _Outliers, value, nameof(Outliers));
  }

  private bool? _Outliers;
}