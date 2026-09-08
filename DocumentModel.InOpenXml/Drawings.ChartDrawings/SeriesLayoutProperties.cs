using DocumentModel.Drawings.Charts;

namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the SeriesLayoutProperties Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.SeriesLayoutProperties))]
[DataContract]
[XmlRoot("SeriesLayoutProperties", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class SeriesLayoutProperties: ModelElement<DXO16DCD.SeriesLayoutProperties>
{
  /// <summary>
  /// Specifies the parent label layout.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.SeriesLayoutProperties.ParentLabelLayout))]
  public ParentLabelLayout? ParentLabelLayout
  {
    get => GetProperty<ParentLabelLayout>(ref _ParentLabelLayout, GetBackstageElement()?.ParentLabelLayout);
    set => UpdateField(ref _ParentLabelLayout, value);
  }
  private ParentLabelLayout? _ParentLabelLayout;

  /// <summary>
  /// Specifies the region label layout.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.SeriesLayoutProperties.RegionLabelLayout))]
  public RegionLabelLayoutEnum? RegionLabelLayout
  {
    get => GetProperty<RegionLabelLayoutEnum>(ref _RegionLabelLayout, GetBackstageElement()?.RegionLabelLayout);
    set => UpdateField(ref _RegionLabelLayout, value);
  }
  private RegionLabelLayoutEnum? _RegionLabelLayout;

  /// <summary>
  /// Specifies the series element visibilities.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.SeriesLayoutProperties.SeriesElementVisibilities))]
  public SeriesElementVisibilities? SeriesElementVisibilities
  {
    get => GetProperty<SeriesElementVisibilities>(ref _SeriesElementVisibilities, GetBackstageElement()?.SeriesElementVisibilities);
    set => UpdateField(ref _SeriesElementVisibilities, value);
  }
  private SeriesElementVisibilities? _SeriesElementVisibilities;

  /// <summary>
  /// Specifies the aggregation.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.Aggregation))]
  public bool? Aggregation
  {
    get => GetElement<bool?, DXO16DCD.Aggregation>(ref _Aggregation, GetBackstageElement());
    set => UpdateField(ref _Aggregation, value);
  }
  private bool? _Aggregation;

  /// <summary>
  /// Specifies the binning.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.Binning))]
  public Binning? Binning
  {
    get => GetElement<Binning?, DXO16DCD.Binning>(ref _Binning, GetBackstageElement());
    set => UpdateField(ref _Binning, value);
  }
  private Binning? _Binning;

  /// <summary>
  /// Specifies the geography.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.Geography))]
  public Geography? Geography
  {
    get => GetElement<Geography?, DXO16DCD.Geography>(ref _Geography, GetBackstageElement());
    set => UpdateField(ref _Geography, value);
  }
  private Geography? _Geography;

  /// <summary>
  /// Specifies the statistics.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.Statistics))]
  public Statistics? Statistics
  {
    get => GetElement<Statistics?, DXO16DCD.Statistics>(ref _Statistics, GetBackstageElement());
    set => UpdateField(ref _Statistics, value);
  }
  private Statistics? _Statistics;

  /// <summary>
  /// Specifies the subtotals.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.Subtotals))]
  public Subtotals? Subtotals
  {
    get => GetElement<Subtotals?, DXO16DCD.Subtotals>(ref _Subtotals, GetBackstageElement());
    set => UpdateField(ref _Subtotals, value);
  }
  private Subtotals? _Subtotals;

  /// <summary>
  /// Specifies the extension list.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetElement<ExtensionList?, DXO16DCD.ExtensionList>(ref _ExtensionList, GetBackstageElement());
    set => UpdateField(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}