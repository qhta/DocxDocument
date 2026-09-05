namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents a date axis for a chart, including text properties, labeling, time units, and extension list.
/// </summary>
[OpenXmlType(typeof(DXDC.DateAxis))]
[DataContract]
[XmlRoot("DateAxis", Namespace = "DocumentModel.Drawings.Charts")]
public partial class DateAxis : AbstractAxis<DXDC.DateAxis>
{
  /// <summary>
  ///   Indicates whether labels are automatically generated.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.AutoLabeled))]
  public bool? AutoLabeled { get => _AutoLabeled; set => UpdateField(ref _AutoLabeled, value); }
  private bool? _AutoLabeled;

  /// <summary>
  ///   Offset for the axis labels.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.LabelOffset))]
  public UInt16? LabelOffset { get => _LabelOffset; set => UpdateField(ref _LabelOffset, value); }
  private UInt16? _LabelOffset;

  /// <summary>
  ///   Base time unit for the axis.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.BaseTimeUnit))]
  public TimeUnit? BaseTimeUnit { get => _BaseTimeUnit; set => UpdateField(ref _BaseTimeUnit, value); }
  private TimeUnit? _BaseTimeUnit;

  /// <summary>
  ///   Major unit value for the axis.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.MajorUnit))]
  public Double? MajorUnit { get => _MajorUnit; set => UpdateField(ref _MajorUnit, value); }
  private Double? _MajorUnit;

  /// <summary>
  ///   Major time unit for the axis.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.MajorTimeUnit))]
  public TimeUnit? MajorTimeUnit { get => _MajorTimeUnit; set => UpdateField(ref _MajorTimeUnit, value); }
  private TimeUnit? _MajorTimeUnit;

  /// <summary>
  ///   Minor unit value for the axis.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.MinorUnit))]
  public Double? MinorUnit { get => _MinorUnit; set => UpdateField(ref _MinorUnit, value); }
  private Double? _MinorUnit;

  /// <summary>
  ///   Minor time unit for the axis.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.MinorTimeUnit))]
  public TimeUnit? MinorTimeUnit { get => _MinorTimeUnit; set => UpdateField(ref _MinorTimeUnit, value); }
  private TimeUnit? _MinorTimeUnit;

  /// <summary>
  ///   Extension list for additional date axis properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.DateAxExtensionList))]
  public DateAxExtensionList? DateAxExtensionList { get => _DateAxExtensionList; set => UpdateField(ref _DateAxExtensionList, value); }
  private DateAxExtensionList? _DateAxExtensionList;
}