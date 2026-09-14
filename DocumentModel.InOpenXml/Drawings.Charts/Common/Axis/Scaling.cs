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
    get => GetElement<Double?, DXDC.LogBase>(ref _LogBase, GetBackstageObject());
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
    get => GetElement<Orientation?, DXDC.Orientation>(ref _Orientation, GetBackstageObject());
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
    get => GetElement<Double?, DXDC.MaxAxisValue>(ref _MaxAxisValue, GetBackstageObject());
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
    get => GetElement<Double?, DXDC.MinAxisValue>(ref _MinAxisValue, GetBackstageObject());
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
    get => GetElement<IExtensionList, DXDC.ExtensionList>(ref _ExtensionList, GetBackstageObject());
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}