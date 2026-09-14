namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents a date axis for a chart, including text properties, labeling, time units, and extension list.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.ChartShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.Charts.DateAxExtensionList</description></item>
/// <item><description>DocumentModel.Drawings.Charts.MajorGridlines</description></item>
/// <item><description>DocumentModel.Drawings.Charts.MinorGridlines</description></item>
/// <item><description>DocumentModel.Drawings.Charts.NumberingFormat</description></item>
/// <item><description>DocumentModel.Drawings.Charts.Scaling</description></item>
/// <item><description>DocumentModel.Drawings.Charts.TextProperties</description></item>
/// <item><description>DocumentModel.Drawings.Charts.Title</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.DateAxis))]
[DataContract]
[XmlRoot("DateAxis", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(PlotArea))]
public partial class DateAxis : AbstractAxis<DXDC.DateAxis>
{
  /// <summary>
  ///   Indicates whether labels are automatically generated.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.AutoLabeled))]
  public bool? AutoLabeled
  {
    get => GetElement<bool?, DXDC.AutoLabeled>(ref _AutoLabeled, GetBackstageObject());
    set => SetProperty(ref _AutoLabeled, value);
  }
  private bool? _AutoLabeled;

  /// <summary>
  ///   Offset for the axis labels.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.LabelOffset))]
  public UInt16? LabelOffset
  {
    get => GetElement<UInt16?, DXDC.LabelOffset>(ref _LabelOffset, GetBackstageObject());
    set => SetProperty(ref _LabelOffset, value);
  }
  private UInt16? _LabelOffset;

  /// <summary>
  ///   Base time unit for the axis.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.BaseTimeUnit))]
  public TimeUnit? BaseTimeUnit
  {
    get => GetElement<TimeUnit?, DXDC.BaseTimeUnit>(ref _BaseTimeUnit, GetBackstageObject());
    set => SetProperty(ref _BaseTimeUnit, value);
  }
  private TimeUnit? _BaseTimeUnit;

  /// <summary>
  ///   Major unit value for the axis.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.MajorUnit))]
  public Double? MajorUnit
  {
    get => GetElement<Double?, DXDC.MajorUnit>(ref _MajorUnit, GetBackstageObject());
    set => SetProperty(ref _MajorUnit, value);
  }
  private Double? _MajorUnit;

  /// <summary>
  ///   Major time unit for the axis.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.MajorTimeUnit))]
  public TimeUnit? MajorTimeUnit
  {
    get => GetElement<TimeUnit?, DXDC.MajorTimeUnit>(ref _MajorTimeUnit, GetBackstageObject());
    set => SetProperty(ref _MajorTimeUnit, value);
  }
  private TimeUnit? _MajorTimeUnit;

  /// <summary>
  ///   Minor unit value for the axis.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.MinorUnit))]
  public Double? MinorUnit
  {
    get => GetElement<Double?, DXDC.MinorUnit>(ref _MinorUnit, GetBackstageObject());
    set => SetProperty(ref _MinorUnit, value);
  }
  private Double? _MinorUnit;

  /// <summary>
  ///   Minor time unit for the axis.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.MinorTimeUnit))]
  public TimeUnit? MinorTimeUnit
  {
    get => GetElement<TimeUnit?, DXDC.MinorTimeUnit>(ref _MinorTimeUnit, GetBackstageObject());
    set => SetProperty(ref _MinorTimeUnit, value);
  }
  private TimeUnit? _MinorTimeUnit;

  /// <summary>
  ///   Extension list for additional date axis properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.DateAxExtensionList))]
  public DateAxExtensionList? DateAxExtensionList
  {
    get => GetElement<DateAxExtensionList?, DXDC.DateAxExtensionList>(ref _DateAxExtensionList, GetBackstageObject());
    set => SetProperty(ref _DateAxExtensionList, value);
  }
  private DateAxExtensionList? _DateAxExtensionList;
}
