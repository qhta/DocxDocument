namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Represents an axis in a chart drawing that defines the scale and appearance of data dimensions.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.AxisTitle</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.AxisUnits</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.CategoryAxisScaling</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.MajorGridlinesGridlines</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.MajorTickMarksTickMarks</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.MinorGridlinesGridlines</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.MinorTickMarksTickMarks</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.NumberFormat</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.ShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.TickLabels</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.TxPrTextBody</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.ValueAxisScaling</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.Axis))]
[DataContract]
[XmlRoot("Axis", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(PlotArea))]
public partial class Axis: ModelElement<DXO16DCD.Axis>
{
  /// <summary>
  /// Specifies the unique identifier of the element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Axis.Id))]
  public UInt32? Id
  {
    get => GetProperty(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private UInt32? _Id;

  /// <summary>
  /// Specifies the hidden.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Axis.Hidden))]
  public bool? Hidden
  {
    get => GetProperty(ref _Hidden, GetBackstageObject()?.Hidden);
    set => SetProperty(ref _Hidden, value);
  }
  private bool? _Hidden;

  /// <summary>
  /// Specifies the category axis scaling.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.CategoryAxisScaling))]
  public CategoryAxisScaling? CategoryAxisScaling
  {
    get => GetElement(ref _CategoryAxisScaling, GetBackstageObject(), typeof(DXO16DCD.CategoryAxisScaling));
    set => SetProperty(ref _CategoryAxisScaling, value);
  }
  private CategoryAxisScaling? _CategoryAxisScaling;

  /// <summary>
  /// Specifies the value axis scaling.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.ValueAxisScaling))]
  public ValueAxisScaling? ValueAxisScaling
  {
    get => GetElement(ref _ValueAxisScaling, GetBackstageObject(), typeof(DXO16DCD.ValueAxisScaling));
    set => SetProperty(ref _ValueAxisScaling, value);
  }
  private ValueAxisScaling? _ValueAxisScaling;

  /// <summary>
  /// Specifies the axis title.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.AxisTitle))]
  public AxisTitle? AxisTitle
  {
    get => GetElement(ref _AxisTitle, GetBackstageObject(), typeof(DXO16DCD.AxisTitle));
    set => SetProperty(ref _AxisTitle, value);
  }
  private AxisTitle? _AxisTitle;

  /// <summary>
  /// Specifies the axis units.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.AxisUnits))]
  public AxisUnits? AxisUnits
  {
    get => GetElement(ref _AxisUnits, GetBackstageObject(), typeof(DXO16DCD.AxisUnits));
    set => SetProperty(ref _AxisUnits, value);
  }
  private AxisUnits? _AxisUnits;

  /// <summary>
  /// Specifies the major gridlines gridlines.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.MajorGridlinesGridlines))]
  public MajorGridlinesGridlines? MajorGridlinesGridlines
  {
    get => GetElement(ref _MajorGridlinesGridlines, GetBackstageObject(), typeof(DXO16DCD.MajorGridlinesGridlines));
    set => SetProperty(ref _MajorGridlinesGridlines, value);
  }
  private MajorGridlinesGridlines? _MajorGridlinesGridlines;

  /// <summary>
  /// Specifies the minor gridlines gridlines.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.MinorGridlinesGridlines))]
  public MinorGridlinesGridlines? MinorGridlinesGridlines
  {
    get => GetElement(ref _MinorGridlinesGridlines, GetBackstageObject(), typeof(DXO16DCD.MinorGridlinesGridlines));
    set => SetProperty(ref _MinorGridlinesGridlines, value);
  }
  private MinorGridlinesGridlines? _MinorGridlinesGridlines;

  /// <summary>
  /// Specifies the major tick marks tick marks.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.MajorTickMarksTickMarks))]
  public MajorTickMarksTickMarks? MajorTickMarksTickMarks
  {
    get => GetElement(ref _MajorTickMarksTickMarks, GetBackstageObject(), typeof(DXO16DCD.MajorTickMarksTickMarks));
    set => SetProperty(ref _MajorTickMarksTickMarks, value);
  }
  private MajorTickMarksTickMarks? _MajorTickMarksTickMarks;

  /// <summary>
  /// Specifies the minor tick marks tick marks.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.MinorTickMarksTickMarks))]
  public MinorTickMarksTickMarks? MinorTickMarksTickMarks
  {
    get => GetElement(ref _MinorTickMarksTickMarks, GetBackstageObject(), typeof(DXO16DCD.MinorTickMarksTickMarks));
    set => SetProperty(ref _MinorTickMarksTickMarks, value);
  }
  private MinorTickMarksTickMarks? _MinorTickMarksTickMarks;

  /// <summary>
  /// Specifies the tick labels.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.TickLabels))]
  public TickLabels? TickLabels
  {
    get => GetElement(ref _TickLabels, GetBackstageObject(), typeof(DXO16DCD.TickLabels));
    set => SetProperty(ref _TickLabels, value);
  }
  private TickLabels? _TickLabels;

  /// <summary>
  /// Specifies the number format.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.NumberFormat))]
  public NumberFormat? NumberFormat
  {
    get => GetElement(ref _NumberFormat, GetBackstageObject(), typeof(DXO16DCD.NumberFormat));
    set => SetProperty(ref _NumberFormat, value);
  }
  private NumberFormat? _NumberFormat;

  /// <summary>
  /// Specifies the shape properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => GetElement(ref _ShapeProperties, GetBackstageObject(), typeof(DXO16DCD.ShapeProperties));
    set => SetProperty(ref _ShapeProperties, value);
  }
  private ShapeProperties? _ShapeProperties;

  /// <summary>
  /// Specifies the tx pr text body.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.TxPrTextBody))]
  public TxPrTextBody? TxPrTextBody
  {
    get => GetElement(ref _TxPrTextBody, GetBackstageObject(), typeof(DXO16DCD.TxPrTextBody));
    set => SetProperty(ref _TxPrTextBody, value);
  }
  private TxPrTextBody? _TxPrTextBody;

  /// <summary>
  /// Specifies the extension list.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetElement(ref _ExtensionList, GetBackstageObject(), typeof(DXO16DCD.ExtensionList));
    set => SetProperty(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}

