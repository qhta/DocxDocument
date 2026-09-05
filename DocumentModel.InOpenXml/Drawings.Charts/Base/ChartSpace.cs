namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Chart Space.
/// </summary>
[OpenXmlType(typeof(DXDC.ChartSpace))]
[DataContract]
[XmlRoot("ChartSpace", Namespace = "DocumentModel.Drawings.Charts")]
public partial class ChartSpace: ModelElement<DXDC.ChartSpace>
{
  /// <summary>
  ///   Date1904.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ChartSpace.Date1904))]
  public bool? Date1904
  {
    get => _Date1904 ??= GetValueProperty<bool>(GetBackstageElement()?.Date1904);
    set => UpdateField(ref _Date1904, value, nameof(Date1904));
  }

  private bool? _Date1904;

  /// <summary>
  ///   EditingLanguage.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ChartSpace.EditingLanguage))]
  public string? EditingLanguage
  {
    get => _EditingLanguage ??= GetStringProperty(GetBackstageElement()?.EditingLanguage);
    set => UpdateStringField(ref _EditingLanguage, value, nameof(EditingLanguage));
  }

  private string? _EditingLanguage;

  /// <summary>
  ///   RoundedCorners.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ChartSpace.RoundedCorners))]
  public bool? RoundedCorners
  {
    get => _RoundedCorners ??= GetValueProperty<bool>(GetBackstageElement()?.RoundedCorners);
    set => UpdateField(ref _RoundedCorners, value, nameof(RoundedCorners));
  }

  private bool? _RoundedCorners;

  /// <summary>
  ///   GroupStyle.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Style))]
  public Byte? Style
  {
    get => GetElement<Byte?, DXDC.Style>(ref _Style, GetBackstageElement());
    set => UpdateField(ref _Style, value, nameof(Style));
  }

  private Byte? _Style;

  /// <summary>
  ///   Color Map Override.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ColorMapOverride))]
  public ColorMapOverride? ColorMapOverride
  {
    get => GetElement<ColorMapOverride?, DXDC.ColorMapOverride>(ref _ColorMapOverride, GetBackstageElement());
    set => UpdateField(ref _ColorMapOverride, value, nameof(ColorMapOverride));
  }

  private ColorMapOverride? _ColorMapOverride;

  /// <summary>
  ///   Pivot Source.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.PivotSource))]
  public PivotSource? PivotSource
  {
    get => GetElement<PivotSource?, DXDC.PivotSource>(ref _PivotSource, GetBackstageElement());
    set => UpdateField(ref _PivotSource, value, nameof(PivotSource));
  }

  private PivotSource? _PivotSource;

  /// <summary>
  ///   Protection.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Protection))]
  public Protection? Protection
  {
    get => GetElement<Protection?, DXDC.Protection>(ref _Protection, GetBackstageElement());
    set => UpdateField(ref _Protection, value, nameof(Protection));
  }

  private Protection? _Protection;

  /// <summary>
  ///   Chart.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Chart))]
  public Chart? Chart
  {
    get => GetElement<Chart?, DXDC.Chart>(ref _Chart, GetBackstageElement());
    set => UpdateField(ref _Chart, value, nameof(Chart));
  }

  private Chart? _Chart;

  /// <summary>
  ///   Shape Properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => GetElement<ShapeProperties?, DXDC.ShapeProperties>(ref _ShapeProperties, GetBackstageElement());
    set => UpdateField(ref _ShapeProperties, value, nameof(ShapeProperties));
  }

  private ShapeProperties? _ShapeProperties;

  /// <summary>
  ///   Text Properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.TextProperties))]
  public TextProperties? TextProperties
  {
    get => GetElement<TextProperties?, DXDC.TextProperties>(ref _TextProperties, GetBackstageElement());
    set => UpdateField(ref _TextProperties, value, nameof(TextProperties));
  }

  private TextProperties? _TextProperties;

  /// <summary>
  ///   External Data.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ExternalData))]
  public ExternalData? ExternalData
  {
    get => GetElement<ExternalData?, DXDC.ExternalData>(ref _ExternalData, GetBackstageElement());
    set => UpdateField(ref _ExternalData, value, nameof(ExternalData));
  }

  private ExternalData? _ExternalData;

  /// <summary>
  ///   Print Settings.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.PrintSettings))]
  public PrintSettings? PrintSettings
  {
    get => GetElement<PrintSettings?, DXDC.PrintSettings>(ref _PrintSettings, GetBackstageElement());
    set => UpdateField(ref _PrintSettings, value, nameof(PrintSettings));
  }

  private PrintSettings? _PrintSettings;

  /// <summary>
  ///   User Shapes Reference.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.UserShapesReference))]
  public RelationshipIdType? UserShapesReference
  {
    get => GetElement<RelationshipIdType?, DXDC.UserShapesReference>(ref _UserShapesReference, GetBackstageElement());
    set => UpdateField(ref _UserShapesReference, value, nameof(UserShapesReference));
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
      ref _ChartSpaceExtensionList, GetBackstageElement());
    set => UpdateField(ref _ChartSpaceExtensionList, value, nameof(ChartSpaceExtensionList));
  }

  private ChartSpaceExtensionList? _ChartSpaceExtensionList;
}