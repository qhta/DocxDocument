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
    get => _Date1904 ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.Date1904);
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
    get => _EditingLanguage ??= (string?)GetProperty<string?>(GetBackstageElement()?.EditingLanguage);
    set => UpdateField(ref _EditingLanguage, value, nameof(EditingLanguage));
  }

  private string? _EditingLanguage;

  /// <summary>
  ///   RoundedCorners.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ChartSpace.RoundedCorners))]
  public bool? RoundedCorners
  {
    get => _RoundedCorners ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.RoundedCorners);
    set => UpdateField(ref _RoundedCorners, value, nameof(RoundedCorners));
  }

  private bool? _RoundedCorners;

  /// <summary>
  ///   Style.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Style))]
  public Byte? Style
  {
    get => _Style ??= GetElement<Byte, DXDC.Style>(GetBackstageElement());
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
    get => _ColorMapOverride ??= GetElement<ColorMapOverride, DXDC.ColorMapOverride>(GetBackstageElement());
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
    get => _PivotSource ??= GetElement<PivotSource, DXDC.PivotSource>(GetBackstageElement());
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
    get => _Protection ??= GetElement<Protection, DXDC.Protection>(GetBackstageElement());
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
    get => _Chart ??= GetElement<Chart, DXDC.Chart>(GetBackstageElement());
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
    get => _ShapeProperties ??= GetElement<ShapeProperties, DXDC.ShapeProperties>(GetBackstageElement());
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
    get => _TextProperties ??= GetElement<TextProperties, DXDC.TextProperties>(GetBackstageElement());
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
    get => _ExternalData ??= GetElement<ExternalData, DXDC.ExternalData>(GetBackstageElement());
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
    get => _PrintSettings ??= GetElement<PrintSettings, DXDC.PrintSettings>(GetBackstageElement());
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
    get => _UserShapesReference ??= GetElement<RelationshipIdType, DXDC.UserShapesReference>(GetBackstageElement());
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
    get => _ChartSpaceExtensionList ??=
      GetElement<ChartSpaceExtensionList, DXDC.ChartSpaceExtensionList>(GetBackstageElement());
    set => UpdateField(ref _ChartSpaceExtensionList, value, nameof(ChartSpaceExtensionList));
  }

  private ChartSpaceExtensionList? _ChartSpaceExtensionList;
}