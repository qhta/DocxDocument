namespace DocumentModel.Drawings;

/// <summary>
///   Represents hidden 3D scene properties, including camera, lighting, and backdrop configuration.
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
[OpenXmlType(typeof(DXO10D.HiddenScene3D))]
[DataContract]
[XmlRoot("HiddenScene3D", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(GraphicData))]
[ChildOf(typeof(ShapePropertiesExtension))]
public partial class HiddenScene3D: ModelElement<DXO10D.HiddenScene3D>
{
  /// <summary>
  ///   Camera settings for the hidden 3D scene.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.HiddenScene3D.Camera))]
  public Camera? Camera
  {
    get => GetProperty<Camera>(ref _Camera, GetBackstageObject()?.Camera);
    set => SetProperty(ref _Camera, value);
  }
  private Camera? _Camera;

  /// <summary>
  ///   Light rig configuration for the hidden 3D scene.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.HiddenScene3D.LightRig))]
  public LightRig? LightRig
  {
    get => GetProperty<LightRig>(ref _LightRig, GetBackstageObject()?.LightRig);
    set => SetProperty(ref _LightRig, value);
  }
  private LightRig? _LightRig;

  /// <summary>
  ///   Backdrop plane for the hidden 3D scene.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.HiddenScene3D.Backdrop))]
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
  [OpenXmlProperty(nameof(DXO10D.HiddenScene3D.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetProperty<ExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}
