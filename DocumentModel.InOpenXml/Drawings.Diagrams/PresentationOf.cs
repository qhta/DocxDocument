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
    get => GetValueProperty<AxisType>(ref _Axis, GetBackstageElement()?.Axis);
    set => UpdateField(ref _Axis, value);
  }

  private AxisType? _Axis;

  /// <summary>
  ///   Data Point Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PresentationOf.PointType))]
  public ElementType? PointType
  {
    get => GetValueProperty<ElementType>(ref _PointType, GetBackstageElement()?.PointType);
    set => UpdateField(ref _PointType, value);
  }

  private ElementType? _PointType;

  /// <summary>
  ///   Hide Last Transition
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PresentationOf.HideLastTrans))]
  public Boolean? HideLastTrans
  {
    get => GetValueProperty<bool>(ref _HideLastTrans, GetBackstageElement()?.HideLastTrans);
    set => UpdateField(ref _HideLastTrans, value);
  }

  private Boolean? _HideLastTrans;

  /// <summary>
  ///   Start
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PresentationOf.Start))]
  public Int32? Start
  {
    get => GetValueProperty<int>(ref _Start, GetBackstageElement()?.Start);
    set => UpdateField(ref _Start, value);
  }

  private Int32? _Start;

  /// <summary>
  ///   Count
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PresentationOf.Count))]
  public UInt32? Count
  {
    get => GetValueProperty<uint>(ref _Count, GetBackstageElement()?.Count);
    set => UpdateField(ref _Count, value);
  }

  private UInt32? _Count;

  /// <summary>
  ///   Step
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PresentationOf.Step))]
  public Int32? Step
  {
    get => GetValueProperty<int>(ref _Step, GetBackstageElement()?.Step);
    set => UpdateField(ref _Step, value);
  }

  private Int32? _Step;

  /// <summary>
  ///   ExtensionList.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PresentationOf.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageElement()?.ExtensionList);
    set => UpdateField(ref _ExtensionList, value);
  }

  private IExtensionList? _ExtensionList;
}