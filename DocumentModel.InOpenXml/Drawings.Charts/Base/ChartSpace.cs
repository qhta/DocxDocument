namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Chart Space.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.Chart</description></item>
/// <item><description>DocumentModel.Drawings.Charts.ChartSpaceExtensionList</description></item>
/// <item><description>DocumentModel.Drawings.Charts.ColorMapOverride</description></item>
/// <item><description>DocumentModel.Drawings.Charts.ExternalData</description></item>
/// <item><description>DocumentModel.Drawings.Charts.PivotSource</description></item>
/// <item><description>DocumentModel.Drawings.Charts.PrintSettings</description></item>
/// <item><description>DocumentModel.Drawings.Charts.Protection</description></item>
/// <item><description>DocumentModel.Drawings.Charts.ShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.Charts.TextProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.ChartSpace))]
[DataContract]
[XmlRoot("ChartSpace", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(DMD.GraphicData))]
public partial class ChartSpace: ModelElement<DXDC.ChartSpace>
{
  /// <summary>
  ///   Date1904.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ChartSpace.Date1904))]
  public bool? Date1904
  {
    get => GetProperty(ref _Date1904);
    set => SetProperty(ref _Date1904, value);
  }
  private bool? _Date1904;

  /// <summary>
  ///   EditingLanguage.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ChartSpace.EditingLanguage))]
  public string? EditingLanguage
  {
    get => GetProperty(ref _EditingLanguage);
    set => SetProperty(ref _EditingLanguage, value);
  }
  private string? _EditingLanguage;

  /// <summary>
  ///   RoundedCorners.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ChartSpace.RoundedCorners))]
  public bool? RoundedCorners
  {
    get => GetProperty(ref _RoundedCorners);
    set => SetProperty(ref _RoundedCorners, value);
  }
  private bool? _RoundedCorners;

  /// <summary>
  ///   GroupStyle.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Style))]
  public Byte? Style
  {
    get => GetProperty(ref _Style);
    set => SetProperty(ref _Style, value);
  }
  private Byte? _Style;

  /// <summary>
  ///   Color Map Override.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ColorMapOverride))]
  public ColorMapOverride? ColorMapOverride
  {
    get => GetProperty(ref _ColorMapOverride);
    set => SetProperty(ref _ColorMapOverride, value);
  }
  private ColorMapOverride? _ColorMapOverride;

  /// <summary>
  ///   Pivot Source.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.PivotSource))]
  public PivotSource? PivotSource
  {
    get => GetProperty(ref _PivotSource);
    set => SetProperty(ref _PivotSource, value);
  }
  private PivotSource? _PivotSource;

  /// <summary>
  ///   Protection.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Protection))]
  public Protection? Protection
  {
    get => GetProperty(ref _Protection);
    set => SetProperty(ref _Protection, value);
  }
  private Protection? _Protection;

  /// <summary>
  ///   Chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Chart))]
  public Chart? Chart
  {
    get => GetProperty(ref _Chart);
    set => SetProperty(ref _Chart, value);
  }
  private Chart? _Chart;

  /// <summary>
  ///   Shape Properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => GetProperty(ref _ShapeProperties);
    set => SetProperty(ref _ShapeProperties, value);
  }
  private ShapeProperties? _ShapeProperties;

  /// <summary>
  ///   Text Properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.TextProperties))]
  public TextProperties? TextProperties
  {
    get => GetProperty(ref _TextProperties);
    set => SetProperty(ref _TextProperties, value);
  }
  private TextProperties? _TextProperties;

  /// <summary>
  ///   External Data.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ExternalData))]
  public ExternalData? ExternalData
  {
    get => GetProperty(ref _ExternalData);
    set => SetProperty(ref _ExternalData, value);
  }
  private ExternalData? _ExternalData;

  /// <summary>
  ///   Print Settings.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.PrintSettings))]
  public PrintSettings? PrintSettings
  {
    get => GetProperty(ref _PrintSettings);
    set => SetProperty(ref _PrintSettings, value);
  }
  private PrintSettings? _PrintSettings;

  /// <summary>
  ///   User Shapes Reference.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.UserShapesReference))]
  public RelationshipIdType? UserShapesReference
  {
    get => GetProperty(ref _UserShapesReference);
    set => SetProperty(ref _UserShapesReference, value);
  }
  private RelationshipIdType? _UserShapesReference;

  /// <summary>
  ///   Chart Space Extension List.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ChartSpaceExtensionList))]
  public ChartSpaceExtensionList? ChartSpaceExtensionList
  {
    get => GetProperty(ref _ChartSpaceExtensionList);
    set => SetProperty(ref _ChartSpaceExtensionList, value);
  }
  private ChartSpaceExtensionList? _ChartSpaceExtensionList;
}

