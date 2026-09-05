namespace DocumentModel.Drawings.Charts;

/// <summary>
///   3D view settings.
/// </summary>
[OpenXmlType(typeof(DXDC.View3D))]
[DataContract]
[XmlRoot("View3D", Namespace = "DocumentModel.Drawings.Charts")]
public partial class View3D: ModelElement<DXDC.View3D>
{
  /// <summary>
  ///   X Rotation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.View3D.RotateX))]
  public SByte? RotateX
  {
    get => GetValueProperty<SByte>(ref _RotateX, GetBackstageElement()?.RotateX);
    set => UpdateField(ref _RotateX, value);
  }

  private SByte? _RotateX;

  /// <summary>
  ///   Height Percent.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.View3D.HeightPercent))]
  public UInt16? HeightPercent
  {
    get => GetValueProperty<UInt16>(ref _HeightPercent, GetBackstageElement()?.HeightPercent);
    set => UpdateField(ref _HeightPercent, value);
  }

  private UInt16? _HeightPercent;

  /// <summary>
  ///   Y Rotation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.View3D.RotateY))]
  public UInt16? RotateY
  {
    get => GetValueProperty<UInt16>(ref _RotateY, GetBackstageElement()?.RotateY);
    set => UpdateField(ref _RotateY, value);
  }

  private UInt16? _RotateY;

  /// <summary>
  ///   Depth Percent.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.View3D.DepthPercent))]
  public UInt16? DepthPercent
  {
    get => GetValueProperty<UInt16>(ref _DepthPercent, GetBackstageElement()?.DepthPercent);
    set => UpdateField(ref _DepthPercent, value);
  }

  private UInt16? _DepthPercent;

  /// <summary>
  ///   Right Angle Axes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.View3D.RightAngleAxes))]
  public bool? RightAngleAxes
  {
    get => GetValueProperty<bool>(ref _RightAngleAxes, GetBackstageElement()?.RightAngleAxes);
    set => UpdateField(ref _RightAngleAxes, value);
  }

  private bool? _RightAngleAxes;

  /// <summary>
  ///   Perspective.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.View3D.Perspective))]
  public Byte? Perspective
  {
    get => GetValueProperty<Byte>(ref _Perspective, GetBackstageElement()?.Perspective);
    set => UpdateField(ref _Perspective, value);
  }

  private Byte? _Perspective;

  /// <summary>
  ///   Chart Extensibility.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.View3D.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageElement()?.ExtensionList);
    set => UpdateField(ref _ExtensionList, value);
  }

  private IExtensionList? _ExtensionList;
}