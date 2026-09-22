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
    get => GetProperty(ref _RotateX);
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
    get => GetProperty(ref _HeightPercent);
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
    get => GetProperty(ref _RotateY);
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
    get => GetProperty(ref _DepthPercent);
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
    get => GetProperty(ref _RightAngleAxes);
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
    get => GetProperty(ref _Perspective);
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
    get => GetProperty(ref _ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}
