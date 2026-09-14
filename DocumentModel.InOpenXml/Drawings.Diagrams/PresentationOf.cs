namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Presentation Of.
/// </summary>
[OpenXmlType(typeof(DXDD.PresentationOf))]
[DataContract]
[XmlRoot("PresentationOf", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(DiagramChooseElse))]
[ChildOf(typeof(DiagramChooseIf))]
[ChildOf(typeof(ForEach))]
[ChildOf(typeof(LayoutNode))]
public partial class PresentationOf: ModelElement<DXDD.PresentationOf>
{
  /// <summary>
  ///   Axis
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PresentationOf.Axis))]
  public AxisType? Axis
  {
    get => GetProperty<AxisType>(ref _Axis, GetBackstageObject()?.Axis);
    set => SetProperty(ref _Axis, value);
  }
  private AxisType? _Axis;

  /// <summary>
  ///   Data Point Type
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PresentationOf.PointType))]
  public ElementType? PointType
  {
    get => GetProperty<ElementType>(ref _PointType, GetBackstageObject()?.PointType);
    set => SetProperty(ref _PointType, value);
  }
  private ElementType? _PointType;

  /// <summary>
  ///   Hide Last Transition
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PresentationOf.HideLastTrans))]
  public Boolean? HideLastTrans
  {
    get => GetProperty<bool>(ref _HideLastTrans, GetBackstageObject()?.HideLastTrans);
    set => SetProperty(ref _HideLastTrans, value);
  }
  private Boolean? _HideLastTrans;

  /// <summary>
  ///   Start
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PresentationOf.Start))]
  public Int32? Start
  {
    get => GetProperty<int>(ref _Start, GetBackstageObject()?.Start);
    set => SetProperty(ref _Start, value);
  }
  private Int32? _Start;

  /// <summary>
  ///   Count
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PresentationOf.Count))]
  public UInt32? Count
  {
    get => GetProperty<uint>(ref _Count, GetBackstageObject()?.Count);
    set => SetProperty(ref _Count, value);
  }
  private UInt32? _Count;

  /// <summary>
  ///   Step
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PresentationOf.Step))]
  public Int32? Step
  {
    get => GetProperty<int>(ref _Step, GetBackstageObject()?.Step);
    set => SetProperty(ref _Step, value);
  }
  private Int32? _Step;

  /// <summary>
  ///   ExtensionList.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.PresentationOf.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}