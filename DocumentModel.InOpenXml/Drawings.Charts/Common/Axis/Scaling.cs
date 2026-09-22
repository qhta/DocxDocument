namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Scaling.
/// </summary>
[OpenXmlType(typeof(DXDC.Scaling))]
[DataContract]
[XmlRoot("Scaling", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(CategoryAxis))]
[ChildOf(typeof(DateAxis))]
[ChildOf(typeof(SeriesAxis))]
[ChildOf(typeof(ValueAxis))]
public partial class Scaling: ModelElement<DXDC.Scaling>
{
  /// <summary>
  ///   Logarithmic Base.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.LogBase))]
  public Double? LogBase
  {
    get => GetProperty(ref _LogBase);
    set => SetProperty(ref _LogBase, value);
  }
  private Double? _LogBase;

  /// <summary>
  ///   Axis Orientation.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Orientation))]
  public Orientation? Orientation
  {
    get => GetProperty(ref _Orientation);
    set => SetProperty(ref _Orientation, value);
  }
  private Orientation? _Orientation;

  /// <summary>
  ///   Maximum.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.MaxAxisValue))]
  public Double? MaxAxisValue
  {
    get => GetProperty(ref _MaxAxisValue);
    set => SetProperty(ref _MaxAxisValue, value);
  }
  private Double? _MaxAxisValue;

  /// <summary>
  ///   Minimum.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.MinAxisValue))]
  public Double? MinAxisValue
  {
    get => GetProperty(ref _MinAxisValue);
    set => SetProperty(ref _MinAxisValue, value);
  }
  private Double? _MinAxisValue;

  /// <summary>
  ///   Chart Extensibility.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty(ref _ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}