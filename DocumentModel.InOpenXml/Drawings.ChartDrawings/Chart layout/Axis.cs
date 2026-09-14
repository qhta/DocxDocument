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
    get => GetProperty<uint>(ref _Id, GetBackstageObject()?.Id);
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
    get => GetProperty<bool>(ref _Hidden, GetBackstageObject()?.Hidden);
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
    get => GetElement<CategoryAxisScaling?, DXO16DCD.CategoryAxisScaling>(ref _CategoryAxisScaling, GetBackstageObject());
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
    get => GetElement<ValueAxisScaling?, DXO16DCD.ValueAxisScaling>(ref _ValueAxisScaling, GetBackstageObject());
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
    get => GetElement<AxisTitle?, DXO16DCD.AxisTitle>(ref _AxisTitle, GetBackstageObject());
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
    get => GetElement<AxisUnits?, DXO16DCD.AxisUnits>(ref _AxisUnits, GetBackstageObject());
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
    get => GetElement<MajorGridlinesGridlines?, DXO16DCD.MajorGridlinesGridlines>(ref _MajorGridlinesGridlines, GetBackstageObject());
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
    get => GetElement<MinorGridlinesGridlines?, DXO16DCD.MinorGridlinesGridlines>(ref _MinorGridlinesGridlines, GetBackstageObject());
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
    get => GetElement<MajorTickMarksTickMarks?, DXO16DCD.MajorTickMarksTickMarks>(ref _MajorTickMarksTickMarks, GetBackstageObject());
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
    get => GetElement<MinorTickMarksTickMarks?, DXO16DCD.MinorTickMarksTickMarks>(ref _MinorTickMarksTickMarks, GetBackstageObject());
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
    get => GetElement<TickLabels?, DXO16DCD.TickLabels>(ref _TickLabels, GetBackstageObject());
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
    get => GetElement<NumberFormat?, DXO16DCD.NumberFormat>(ref _NumberFormat, GetBackstageObject());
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
    get => GetElement<ShapeProperties?, DXO16DCD.ShapeProperties>(ref _ShapeProperties, GetBackstageObject());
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
    get => GetElement<TxPrTextBody?, DXO16DCD.TxPrTextBody>(ref _TxPrTextBody, GetBackstageObject());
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
    get => GetElement<ExtensionList?, DXO16DCD.ExtensionList>(ref _ExtensionList, GetBackstageObject());
    set => SetProperty(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}
