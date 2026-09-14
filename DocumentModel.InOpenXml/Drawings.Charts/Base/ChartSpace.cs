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
    get => GetProperty<bool>(ref _Date1904, GetBackstageObject()?.Date1904);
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
    get => GetProperty(ref _EditingLanguage, GetBackstageObject()?.EditingLanguage);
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
    get => GetProperty<bool>(ref _RoundedCorners, GetBackstageObject()?.RoundedCorners);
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
    get => GetElement<Byte?, DXDC.Style>(ref _Style, GetBackstageObject());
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
    get => GetElement<ColorMapOverride?, DXDC.ColorMapOverride>(ref _ColorMapOverride, GetBackstageObject());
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
    get => GetElement<PivotSource?, DXDC.PivotSource>(ref _PivotSource, GetBackstageObject());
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
    get => GetElement<Protection?, DXDC.Protection>(ref _Protection, GetBackstageObject());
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
    get => GetElement<Chart?, DXDC.Chart>(ref _Chart, GetBackstageObject());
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
    get => GetElement<ShapeProperties?, DXDC.ShapeProperties>(ref _ShapeProperties, GetBackstageObject());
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
    get => GetElement<TextProperties?, DXDC.TextProperties>(ref _TextProperties, GetBackstageObject());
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
    get => GetElement<ExternalData?, DXDC.ExternalData>(ref _ExternalData, GetBackstageObject());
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
    get => GetElement<PrintSettings?, DXDC.PrintSettings>(ref _PrintSettings, GetBackstageObject());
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
    get => GetElement<RelationshipIdType?, DXDC.UserShapesReference>(ref _UserShapesReference, GetBackstageObject());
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
    get => GetElement<ChartSpaceExtensionList?, DXDC.ChartSpaceExtensionList>(
      ref _ChartSpaceExtensionList, GetBackstageObject());
    set => SetProperty(ref _ChartSpaceExtensionList, value);
  }
  private ChartSpaceExtensionList? _ChartSpaceExtensionList;
}
