namespace DocumentModel.Drawings.Charts;

/// <summary>
///   3D view settings.
/// </summary>
[OpenXmlType(typeof(DXDC.View3D))]
[DataContract]
[XmlRoot("View3D", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(Chart))]
public partial class View3D: ModelElement<DXDC.View3D>
{
  /// <summary>
  ///   X Rotation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.View3D.RotateX))]
  public SByte? RotateX
  {
    get => GetProperty<SByte>(ref _RotateX, GetBackstageObject()?.RotateX);
    set => SetProperty(ref _RotateX, value);
  }
  private SByte? _RotateX;

  /// <summary>
  ///   Height Percent.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.View3D.HeightPercent))]
  public UInt16? HeightPercent
  {
    get => GetProperty<UInt16>(ref _HeightPercent, GetBackstageObject()?.HeightPercent);
    set => SetProperty(ref _HeightPercent, value);
  }
  private UInt16? _HeightPercent;

  /// <summary>
  ///   Y Rotation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.View3D.RotateY))]
  public UInt16? RotateY
  {
    get => GetProperty<UInt16>(ref _RotateY, GetBackstageObject()?.RotateY);
    set => SetProperty(ref _RotateY, value);
  }
  private UInt16? _RotateY;

  /// <summary>
  ///   Depth Percent.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.View3D.DepthPercent))]
  public UInt16? DepthPercent
  {
    get => GetProperty<UInt16>(ref _DepthPercent, GetBackstageObject()?.DepthPercent);
    set => SetProperty(ref _DepthPercent, value);
  }
  private UInt16? _DepthPercent;

  /// <summary>
  ///   Right Angle Axes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.View3D.RightAngleAxes))]
  public bool? RightAngleAxes
  {
    get => GetProperty<bool>(ref _RightAngleAxes, GetBackstageObject()?.RightAngleAxes);
    set => SetProperty(ref _RightAngleAxes, value);
  }
  private bool? _RightAngleAxes;

  /// <summary>
  ///   Perspective.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.View3D.Perspective))]
  public Byte? Perspective
  {
    get => GetProperty<Byte>(ref _Perspective, GetBackstageObject()?.Perspective);
    set => SetProperty(ref _Perspective, value);
  }
  private Byte? _Perspective;

  /// <summary>
  ///   Chart Extensibility.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.View3D.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}