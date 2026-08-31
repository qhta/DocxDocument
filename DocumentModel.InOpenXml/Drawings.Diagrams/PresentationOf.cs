namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Presentation Of.
/// </summary>
[OpenXmlType(typeof(DXDD.PresentationOf))]
[DataContract]
[XmlRoot("PresentationOf", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class PresentationOf: ModelElement<DXDD.PresentationOf>
{
  /// <summary>
  ///   Axis
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PresentationOf.Axis))]
  public AxisType? Axis
  {
    get => _Axis ??= (AxisType?)GetProperty<AxisType?>(GetBackstageElement()?.Axis);
    set => UpdateField(ref _Axis, value, nameof(Axis));
  }

  private AxisType? _Axis;

  /// <summary>
  ///   Data Point Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PresentationOf.PointType))]
  public ElementType? PointType
  {
    get => _PointType ??= (ElementType?)GetProperty<ElementType?>(GetBackstageElement()?.PointType);
    set => UpdateField(ref _PointType, value, nameof(PointType));
  }

  private ElementType? _PointType;

  /// <summary>
  ///   Hide Last Transition
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PresentationOf.HideLastTrans))]
  public Boolean? HideLastTrans
  {
    get => _HideLastTrans ??= (Boolean?)GetProperty<Boolean?>(GetBackstageElement()?.HideLastTrans);
    set => UpdateField(ref _HideLastTrans, value, nameof(HideLastTrans));
  }

  private Boolean? _HideLastTrans;

  /// <summary>
  ///   Start
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PresentationOf.Start))]
  public Int32? Start
  {
    get => _Start ??= (Int32?)GetProperty<Int32?>(GetBackstageElement()?.Start);
    set => UpdateField(ref _Start, value, nameof(Start));
  }

  private Int32? _Start;

  /// <summary>
  ///   Count
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PresentationOf.Count))]
  public UInt32? Count
  {
    get => _Count ??= (UInt32?)GetProperty<UInt32?>(GetBackstageElement()?.Count);
    set => UpdateField(ref _Count, value, nameof(Count));
  }

  private UInt32? _Count;

  /// <summary>
  ///   Step
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PresentationOf.Step))]
  public Int32? Step
  {
    get => _Step ??= (Int32?)GetProperty<Int32?>(GetBackstageElement()?.Step);
    set => UpdateField(ref _Step, value, nameof(Step));
  }

  private Int32? _Step;

  /// <summary>
  ///   ExtensionList.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PresentationOf.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => _ExtensionList ??= (IExtensionList?)GetProperty<IExtensionList?>(GetBackstageElement()?.ExtensionList);
    set => UpdateField(ref _ExtensionList, value, nameof(ExtensionList));
  }

  private IExtensionList? _ExtensionList;
}