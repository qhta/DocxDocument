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
    get => _RotateX ??= (SByte?)GetProperty<SByte?>(GetBackstageElement()?.RotateX);
    set => UpdateField(ref _RotateX, value, nameof(RotateX));
  }

  private SByte? _RotateX;

  /// <summary>
  ///   Height Percent.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.View3D.HeightPercent))]
  public UInt16? HeightPercent
  {
    get => _HeightPercent ??= (UInt16?)GetProperty<UInt16?>(GetBackstageElement()?.HeightPercent);
    set => UpdateField(ref _HeightPercent, value, nameof(HeightPercent));
  }

  private UInt16? _HeightPercent;

  /// <summary>
  ///   Y Rotation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.View3D.RotateY))]
  public UInt16? RotateY
  {
    get => _RotateY ??= (UInt16?)GetProperty<UInt16?>(GetBackstageElement()?.RotateY);
    set => UpdateField(ref _RotateY, value, nameof(RotateY));
  }

  private UInt16? _RotateY;

  /// <summary>
  ///   Depth Percent.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.View3D.DepthPercent))]
  public UInt16? DepthPercent
  {
    get => _DepthPercent ??= (UInt16?)GetProperty<UInt16?>(GetBackstageElement()?.DepthPercent);
    set => UpdateField(ref _DepthPercent, value, nameof(DepthPercent));
  }

  private UInt16? _DepthPercent;

  /// <summary>
  ///   Right Angle Axes.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.View3D.RightAngleAxes))]
  public bool? RightAngleAxes
  {
    get => _RightAngleAxes ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.RightAngleAxes);
    set => UpdateField(ref _RightAngleAxes, value, nameof(RightAngleAxes));
  }

  private bool? _RightAngleAxes;

  /// <summary>
  ///   Perspective.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.View3D.Perspective))]
  public Byte? Perspective
  {
    get => _Perspective ??= (Byte?)GetProperty<Byte?>(GetBackstageElement()?.Perspective);
    set => UpdateField(ref _Perspective, value, nameof(Perspective));
  }

  private Byte? _Perspective;

  /// <summary>
  ///   Chart Extensibility.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.View3D.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => _ExtensionList ??= (IExtensionList?)GetProperty<IExtensionList?>(GetBackstageElement()?.ExtensionList);
    set => UpdateField(ref _ExtensionList, value, nameof(ExtensionList));
  }

  private IExtensionList? _ExtensionList;
}