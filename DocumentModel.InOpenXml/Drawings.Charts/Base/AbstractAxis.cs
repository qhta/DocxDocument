namespace DocumentModel.Drawings.Charts;
/// <summary>
/// Abstract representation of an axis type. All specific axis types derive from this class.
/// </summary>
public abstract partial class AbstractAxis : AbstractModelElement
{
  /// <summary>
  ///   Identifier for the axis.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ValueAxis.AxisId))]
  public UInt32? AxisId
  {
    get => GetProperty(ref _AxisId);
    set => SetProperty(ref _AxisId, value);
  }
  private UInt32? _AxisId;

  /// <summary>
  ///   Scaling configuration for the axis.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ValueAxis.Scaling))]
  public Scaling? Scaling
  {
    get => GetProperty(ref _Scaling);
    set => SetProperty(ref _Scaling, value);
  }
  private Scaling? _Scaling;

  /// <summary>
  ///   Indicates whether the axis is deleted.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ValueAxis.Delete))]
  public bool? Delete
  {
    get => GetProperty(ref _Delete);
    set => SetProperty(ref _Delete, value);
  }
  private bool? _Delete;

  /// <summary>
  ///   Position of the axis on the chart.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ValueAxis.AxisPosition))]
  public AxisPosition? AxisPosition
  {
    get => GetProperty(ref _AxisPosition);
    set => SetProperty(ref _AxisPosition, value);
  }
  private AxisPosition? _AxisPosition;

  /// <summary>
  ///   Major gridlines configuration for the axis.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ValueAxis.MajorGridlines))]
  public MajorGridlines? MajorGridlines
  {
    get => GetProperty(ref _MajorGridlines);
    set => SetProperty(ref _MajorGridlines, value);
  }
  private MajorGridlines? _MajorGridlines;

  /// <summary>
  ///   Minor gridlines configuration for the axis.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ValueAxis.MinorGridlines))]
  public MinorGridlines? MinorGridlines
  {
    get => GetProperty(ref _MinorGridlines);
    set => SetProperty(ref _MinorGridlines, value);
  }
  private MinorGridlines? _MinorGridlines;

  /// <summary>
  ///   Title of the axis.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ValueAxis.Title))]
  public Title? Title
  {
    get => GetProperty(ref _Title);
    set => SetProperty(ref _Title, value);
  }
  private Title? _Title;

  /// <summary>
  ///   Number format for the axis labels.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ValueAxis.NumberingFormat))]
  public NumberingFormat? NumberingFormat
  {
    get => GetProperty(ref _NumberingFormat);
    set => SetProperty(ref _NumberingFormat, value);
  }
  private NumberingFormat? _NumberingFormat;

  /// <summary>
  ///   Major tick mark type for the axis.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ValueAxis.MajorTickMark))]
  public TickMark? MajorTickMark
  {
    get => GetProperty(ref _MajorTickMark);
    set => SetProperty(ref _MajorTickMark, value);
  }
  private TickMark? _MajorTickMark;

  /// <summary>
  ///   Minor tick mark type for the axis.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ValueAxis.MinorTickMark))]
  public TickMark? MinorTickMark
  {
    get => GetProperty(ref _MinorTickMark);
    set => SetProperty(ref _MinorTickMark, value);
  }
  private TickMark? _MinorTickMark;

  /// <summary>
  ///   Position of the tick labels on the axis.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ValueAxis.TickLabelPosition))]
  public TickLabelPosition? TickLabelPosition
  {
    get => GetProperty(ref _TickLabelPosition);
    set => SetProperty(ref _TickLabelPosition, value);
  }
  private TickLabelPosition? _TickLabelPosition;

  /// <summary>
  ///   Shape properties for the axis.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ValueAxis.ChartShapeProperties))]
  public ChartShapeProperties? ChartShapeProperties
  {
    get => GetProperty(ref _ChartShapeProperties);
    set => SetProperty(ref _ChartShapeProperties, value);
  }
  private ChartShapeProperties? _ChartShapeProperties;

  /// <summary>
  ///   Text properties for the axis.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ValueAxis.TextProperties))]
  public TextProperties? TextProperties
  {
    get => GetProperty(ref _TextProperties);
    set => SetProperty(ref _TextProperties, value);
  }
  private TextProperties? _TextProperties;

  /// <summary>
  ///   Identifier of the crossing axis.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.ValueAxis.CrossingAxis))]
  public UInt32? CrossingAxis
  {
    get => GetProperty(ref _CrossingAxis);
    set => SetProperty(ref _CrossingAxis, value);
  }
  private UInt32? _CrossingAxis;
  /// <summary>
  ///   Specifies how the axis crosses.
  /// </summary>
  public Crosses? Crosses
  {
    get => GetProperty(ref _Crosses);
    set => SetProperty(ref _Crosses, value);
  }
  private Crosses? _Crosses;
  /// <summary>
  ///   Value at which the axis crosses.
  /// </summary>
  public Double? CrossesAt
  {
    get => GetProperty(ref _CrossesAt);
    set => SetProperty(ref _CrossesAt, value);
  }
  private Double? _CrossesAt;
}


/// <summary>
/// Generic abstract axis class that provides type safety for specific OpenXml element types. This class allows for the creation of axis instances that are strongly typed to a particular OpenXml element, enabling more precise interactions with the underlying OpenXml structure.
/// </summary>
/// <typeparam name="T">The type of the underlying OpenXml element.</typeparam>
public class AbstractAxis<T>: AbstractAxis where T: DX.OpenXmlElement
{
  /// <summary>
  /// Gets the specific OpenXml element type associated with this fill formatting instance, enabling type-safe operations and interactions with the underlying OpenXml structure.
  /// </summary>
  protected override Type OpenXmlElementType => typeof(T);


  /// <summary>
  /// Gets or sets the underlying Open XML element that can be updated by this model element.
  /// It can be an OpenXmlElement or any other object that represents the data source for this model.
  /// If null, a new OpenXmlType element is created.
  /// </summary>
  public override T? GetBackstageObject([CallerMemberName] string context = "")
  {
    var openXmlElement = base.GetBackstageObject(context) as T;
    if (openXmlElement == null)
    {
      var modelItemType = this.GetType();
      var openXmlItemType = OpenXmlElementType;
      if (openXmlItemType.IsAbstract)
        return null;

      openXmlElement = Activator.CreateInstance(openXmlItemType) as T;
      base.SetBackstageObject(openXmlElement);
    }
    return openXmlElement;

  }
}