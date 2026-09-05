namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Scaling.
/// </summary>
[OpenXmlType(typeof(DXDC.Scaling))]
[DataContract]
[XmlRoot("Scaling", Namespace = "DocumentModel.Drawings.Charts")]
public partial class Scaling: ModelElement<DXDC.Scaling>
{
  /// <summary>
  ///   Logarithmic Base.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.LogBase))]
  public Double? LogBase
  {
    get => GetElement<Double?, DXDC.LogBase>(ref _LogBase, GetBackstageElement());
    set => UpdateField(ref _LogBase, value, nameof(LogBase));
  }

  private Double? _LogBase;

  /// <summary>
  ///   Axis Orientation.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.Orientation))]
  public Orientation? Orientation
  {
    get => GetElement<Orientation?, DXDC.Orientation>(ref _Orientation, GetBackstageElement());
    set => UpdateField(ref _Orientation, value, nameof(Orientation));
  }

  private Orientation? _Orientation;

  /// <summary>
  ///   Maximum.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.MaxAxisValue))]
  public Double? MaxAxisValue
  {
    get => GetElement<Double?, DXDC.MaxAxisValue>(ref _MaxAxisValue, GetBackstageElement());
    set => UpdateField(ref _MaxAxisValue, value, nameof(MaxAxisValue));
  }

  private Double? _MaxAxisValue;

  /// <summary>
  ///   Minimum.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.MinAxisValue))]
  public Double? MinAxisValue
  {
    get => GetElement<Double?, DXDC.MinAxisValue>(ref _MinAxisValue, GetBackstageElement());
    set => UpdateField(ref _MinAxisValue, value, nameof(MinAxisValue));
  }

  private Double? _MinAxisValue;

  /// <summary>
  ///   Chart Extensibility.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDC.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetElement<IExtensionList, DXDC.ExtensionList>(ref _ExtensionList, GetBackstageElement());
    set => UpdateField(ref _ExtensionList, value, nameof(ExtensionList));
  }

  private IExtensionList? _ExtensionList;
}