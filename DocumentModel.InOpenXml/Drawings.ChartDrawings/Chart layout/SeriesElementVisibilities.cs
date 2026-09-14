namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the SeriesElementVisibilities Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.SeriesElementVisibilities))]
[DataContract]
[XmlRoot("SeriesElementVisibilities", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(SeriesLayoutProperties))]
public partial class SeriesElementVisibilities: ModelElement<DXO16DCD.SeriesElementVisibilities>
{
  /// <summary>
  /// Specifies the connector lines.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.SeriesElementVisibilities.ConnectorLines))]
  public bool? ConnectorLines
  {
    get => GetProperty<bool>(ref _ConnectorLines, GetBackstageObject()?.ConnectorLines);
    set => SetProperty(ref _ConnectorLines, value);
  }
  private bool? _ConnectorLines;

  /// <summary>
  /// Specifies the mean line.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.SeriesElementVisibilities.MeanLine))]
  public bool? MeanLine
  {
    get => GetProperty<bool>(ref _MeanLine, GetBackstageObject()?.MeanLine);
    set => SetProperty(ref _MeanLine, value);
  }
  private bool? _MeanLine;

  /// <summary>
  /// Specifies the mean marker.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.SeriesElementVisibilities.MeanMarker))]
  public bool? MeanMarker
  {
    get => GetProperty<bool>(ref _MeanMarker, GetBackstageObject()?.MeanMarker);
    set => SetProperty(ref _MeanMarker, value);
  }
  private bool? _MeanMarker;

  /// <summary>
  /// Specifies the nonoutliers.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.SeriesElementVisibilities.Nonoutliers))]
  public bool? Nonoutliers
  {
    get => GetProperty<bool>(ref _Nonoutliers, GetBackstageObject()?.Nonoutliers);
    set => SetProperty(ref _Nonoutliers, value);
  }
  private bool? _Nonoutliers;

  /// <summary>
  /// Specifies the outliers.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.SeriesElementVisibilities.Outliers))]
  public bool? Outliers
  {
    get => GetProperty<bool>(ref _Outliers, GetBackstageObject()?.Outliers);
    set => SetProperty(ref _Outliers, value);
  }
  private bool? _Outliers;
}