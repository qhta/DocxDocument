using DocumentModel.Drawings.Charts;

namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the SeriesLayoutProperties Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.Binning</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.Geography</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.ParentLabelLayout</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.SeriesElementVisibilities</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.Statistics</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.SeriesLayoutProperties))]
[DataContract]
[XmlRoot("SeriesLayoutProperties", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(Series))]
public partial class SeriesLayoutProperties: ModelElement<DXO16DCD.SeriesLayoutProperties>
{
  /// <summary>
  /// Specifies the parent label layout.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.SeriesLayoutProperties.ParentLabelLayout))]
  public ParentLabelLayout? ParentLabelLayout
  {
    get => GetProperty(ref _ParentLabelLayout);
    set => SetProperty(ref _ParentLabelLayout, value);
  }
  private ParentLabelLayout? _ParentLabelLayout;

  /// <summary>
  /// Specifies the region label layout.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.SeriesLayoutProperties.RegionLabelLayout))]
  public RegionLabelLayoutEnum? RegionLabelLayout
  {
    get => GetProperty(ref _RegionLabelLayout);
    set => SetProperty(ref _RegionLabelLayout, value);
  }
  private RegionLabelLayoutEnum? _RegionLabelLayout;

  /// <summary>
  /// Specifies the series element visibilities.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.SeriesLayoutProperties.SeriesElementVisibilities))]
  public SeriesElementVisibilities? SeriesElementVisibilities
  {
    get => GetProperty(ref _SeriesElementVisibilities);
    set => SetProperty(ref _SeriesElementVisibilities, value);
  }
  private SeriesElementVisibilities? _SeriesElementVisibilities;

  /// <summary>
  /// Specifies the aggregation.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.Aggregation))]
  public bool? Aggregation
  {
    get => GetProperty(ref _Aggregation);
    set => SetProperty(ref _Aggregation, value);
  }
  private bool? _Aggregation;

  /// <summary>
  /// Specifies the binning.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.Binning))]
  public Binning? Binning
  {
    get => GetProperty(ref _Binning);
    set => SetProperty(ref _Binning, value);
  }
  private Binning? _Binning;

  /// <summary>
  /// Specifies the geography.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.Geography))]
  public Geography? Geography
  {
    get => GetProperty(ref _Geography);
    set => SetProperty(ref _Geography, value);
  }
  private Geography? _Geography;

  /// <summary>
  /// Specifies the statistics.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.Statistics))]
  public Statistics? Statistics
  {
    get => GetProperty(ref _Statistics);
    set => SetProperty(ref _Statistics, value);
  }
  private Statistics? _Statistics;

  /// <summary>
  /// Specifies the subtotals.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.Subtotals))]
  public Subtotals? Subtotals
  {
    get => GetProperty(ref _Subtotals);
    set => SetProperty(ref _Subtotals, value);
  }
  private Subtotals? _Subtotals;

  /// <summary>
  /// Specifies the extension list.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetProperty(ref _ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}

