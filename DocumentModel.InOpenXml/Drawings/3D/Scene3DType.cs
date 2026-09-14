namespace DocumentModel.Drawings;

/// <summary>
///   Defines properties for a 3D scene, including camera, lighting, and backdrop configuration.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Backdrop</description></item>
/// <item><description>DocumentModel.Drawings.Camera</description></item>
/// <item><description>DocumentModel.Drawings.ExtensionList</description></item>
/// <item><description>DocumentModel.Drawings.LightRig</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.Scene3DType))]
[DataContract]
[XmlRoot("Scene3DType", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(BodyProperties))]
[ChildOf(typeof(DMD.ChartDrawing.GroupShapeProperties))]
[ChildOf(typeof(DMD.ChartDrawing.ShapeProperties))]
[ChildOf(typeof(DMD.ChartDrawings.ShapeProperties))]
[ChildOf(typeof(DMD.Charts.ChartShapeProperties))]
[ChildOf(typeof(DMD.Charts.ShapeProperties))]
[ChildOf(typeof(DMD.ChartsStyle.ShapeProperties))]
[ChildOf(typeof(DMD.ChartsStyle.TextBodyProperties))]
[ChildOf(typeof(DMD.Diagrams.ShapeProperties))]
[ChildOf(typeof(EffectStyle))]
[ChildOf(typeof(DMDO.GroupShapeProperties))]
[ChildOf(typeof(DMDO.ShapeProperties))]
[ChildOf(typeof(DMD.Pictures.ShapeProperties))]
[ChildOf(typeof(ShapeProperties))]
[ChildOf(typeof(DMWD.GroupShapeProperties))]
[ChildOf(typeof(DMWD.TextBodyProperties))]
public partial class Scene3DType: ModelElement<DXD.Scene3DType>
{
  /// <summary>
  ///   Camera settings for the 3-D scene.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Scene3DType.Camera))]
  public Camera? Camera
  {
    get => GetProperty<Camera>(ref _Camera, GetBackstageObject()?.Camera);
    set => SetProperty(ref _Camera, value);
  }
  private Camera? _Camera;

  /// <summary>
  ///   Light rig configuration for the 3-D scene.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Scene3DType.LightRig))]
  public LightRig? LightRig
  {
    get => GetProperty<LightRig>(ref _LightRig, GetBackstageObject()?.LightRig);
    set => SetProperty(ref _LightRig, value);
  }
  private LightRig? _LightRig;

  /// <summary>
  ///   Backdrop plane for the 3-D scene.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Scene3DType.Backdrop))]
  public Backdrop? Backdrop
  {
    get => GetProperty<Backdrop>(ref _Backdrop, GetBackstageObject()?.Backdrop);
    set => SetProperty(ref _Backdrop, value);
  }
  private Backdrop? _Backdrop;

  /// <summary>
  /// List of extension elements.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Scene3DType.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetProperty<ExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}
