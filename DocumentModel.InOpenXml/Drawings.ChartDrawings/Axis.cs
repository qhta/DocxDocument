namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Represents an axis in a chart drawing that defines the scale and appearance of data dimensions.
/// </summary>
/// <remarks>
///   This class defines a chart axis that provides the framework
///   for displaying and measuring data values in chart visualizations. Axes can be category axes (for discrete
///   data like labels or dates) or value axes (for continuous numeric data), each with their own scaling properties.
///   The axis includes comprehensive formatting options including title, units, gridlines (major and minor),
///   tick marks, tick labels, number formatting, visual styling, and text properties. Axes can be hidden while
///   still providing the underlying data structure, and support extensibility through custom extensions.
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.Axis))]
[DataContract]
[XmlRoot("Axis", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class Axis: ModelElement<DXO16DCD.Axis>
{
  /// <summary>
  /// Specifies the unique identifier of the element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Axis.Id))]
  public UInt32? Id
  {
    get => GetProperty<uint>(ref _Id, GetBackstageElement()?.Id);
    set => UpdateField(ref _Id, value);
  }

  private UInt32? _Id;

  /// <summary>
  /// Specifies the hidden.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Axis.Hidden))]
  public bool? Hidden
  {
    get => GetProperty<bool>(ref _Hidden, GetBackstageElement()?.Hidden);
    set => UpdateField(ref _Hidden, value);
  }

  private bool? _Hidden;

  /// <summary>
  /// Specifies the category axis scaling.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.CategoryAxisScaling))]
  public CategoryAxisScaling? CategoryAxisScaling
  {
    get => _CategoryAxisScaling;
    set => UpdateField(ref _CategoryAxisScaling, value);
  }

  private CategoryAxisScaling? _CategoryAxisScaling;

  /// <summary>
  /// Specifies the value axis scaling.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.ValueAxisScaling))]
  public ValueAxisScaling? ValueAxisScaling
  {
    get => _ValueAxisScaling;
    set => UpdateField(ref _ValueAxisScaling, value);
  }

  private ValueAxisScaling? _ValueAxisScaling;

  /// <summary>
  /// Specifies the axis title.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.AxisTitle))]
  public AxisTitle? AxisTitle { get => _AxisTitle; set => UpdateField(ref _AxisTitle, value); }

  private AxisTitle? _AxisTitle;

  /// <summary>
  /// Specifies the axis units.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.AxisUnits))]
  public AxisUnits? AxisUnits { get => _AxisUnits; set => UpdateField(ref _AxisUnits, value); }

  private AxisUnits? _AxisUnits;

  /// <summary>
  /// Specifies the major gridlines gridlines.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.MajorGridlinesGridlines))]
  public MajorGridlinesGridlines? MajorGridlinesGridlines
  {
    get => _MajorGridlinesGridlines;
    set => UpdateField(ref _MajorGridlinesGridlines, value);
  }

  private MajorGridlinesGridlines? _MajorGridlinesGridlines;

  /// <summary>
  /// Specifies the minor gridlines gridlines.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.MinorGridlinesGridlines))]
  public MinorGridlinesGridlines? MinorGridlinesGridlines
  {
    get => _MinorGridlinesGridlines;
    set => UpdateField(ref _MinorGridlinesGridlines, value);
  }

  private MinorGridlinesGridlines? _MinorGridlinesGridlines;

  /// <summary>
  /// Specifies the major tick marks tick marks.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.MajorTickMarksTickMarks))]
  public MajorTickMarksTickMarks? MajorTickMarksTickMarks
  {
    get => _MajorTickMarksTickMarks;
    set => UpdateField(ref _MajorTickMarksTickMarks, value);
  }

  private MajorTickMarksTickMarks? _MajorTickMarksTickMarks;

  /// <summary>
  /// Specifies the minor tick marks tick marks.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.MinorTickMarksTickMarks))]
  public MinorTickMarksTickMarks? MinorTickMarksTickMarks
  {
    get => _MinorTickMarksTickMarks;
    set => UpdateField(ref _MinorTickMarksTickMarks, value);
  }

  private MinorTickMarksTickMarks? _MinorTickMarksTickMarks;

  /// <summary>
  /// Specifies the tick labels.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.TickLabels))]
  public TickLabels? TickLabels { get => _TickLabels; set => UpdateField(ref _TickLabels, value); }

  private TickLabels? _TickLabels;

  /// <summary>
  /// Specifies the number format.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.NumberFormat))]
  public NumberFormat? NumberFormat
  {
    get => _NumberFormat;
    set => UpdateField(ref _NumberFormat, value);
  }

  private NumberFormat? _NumberFormat;

  /// <summary>
  /// Specifies the shape properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => _ShapeProperties;
    set => UpdateField(ref _ShapeProperties, value);
  }

  private ShapeProperties? _ShapeProperties;

  /// <summary>
  /// Specifies the tx pr text body.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.TxPrTextBody))]
  public TxPrTextBody? TxPrTextBody
  {
    get => _TxPrTextBody;
    set => UpdateField(ref _TxPrTextBody, value);
  }

  private TxPrTextBody? _TxPrTextBody;

  /// <summary>
  /// Specifies the extension list.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => _ExtensionList;
    set => UpdateField(ref _ExtensionList, value);
  }

  private ExtensionList? _ExtensionList;
}