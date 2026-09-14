namespace DocumentModel.Drawings.Diagrams;
/// <summary>
///   Represents a 3-D scene, including camera, lighting, backdrop, and extension information.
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
[OpenXmlType(typeof(DXDD.Scene3D))]
[DataContract]
[XmlRoot("Scene3D", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(StyleDefinition))]
[ChildOf(typeof(StyleLabel))]
public partial class Scene3D : ModelElement<DXDD.Scene3D>
{
  /// <summary>
  ///   Camera settings for the 3-D scene.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Scene3D.Camera))]
  public Camera? Camera
  {
    get => GetProperty(ref _Camera, GetBackstageObject()?.Camera);
    set => SetProperty(ref _Camera, value);
  }
  private Camera? _Camera;

  /// <summary>
  ///   Light rig configuration for the 3-D scene.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Scene3D.LightRig))]
  public LightRig? LightRig
  {
    get => GetProperty(ref _LightRig, GetBackstageObject()?.LightRig);
    set => SetProperty(ref _LightRig, value);
  }
  private LightRig? _LightRig;

  /// <summary>
  ///   Backdrop plane for the 3-D scene.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(typeof(DXDD.Scene3D), nameof(DXDD.Scene3D.Backdrop))]
  public Backdrop? Backdrop
  {
    get => _Backdrop;
    set => SetProperty(ref _Backdrop, value);
  }
  private Backdrop? _Backdrop;

  /// <summary>
  /// List of extension elements.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(typeof(DXDD.Scene3D), nameof(DXDD.Scene3D.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => _ExtensionList;
    set => SetProperty(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}
