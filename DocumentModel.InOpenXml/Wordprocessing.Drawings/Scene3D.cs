using DocumentModel.Drawings;

namespace DocumentModel.Wordprocessing.Drawings;

/// <summary>
/// Represents the 3D scene settings for a drawing element in a Wordprocessing document.
/// This class provides properties for configuring the camera and lighting rig, enabling advanced 3D rendering and visualization of graphical objects.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.Drawings.LightRig</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO10W.Scene3D))]
[DataContract]
[XmlRoot("Scene3D", Namespace = "DocumentModel.Wordprocessing.Drawings")]
[ChildOf(typeof(DMW.ParagraphMarkRunProperties))]
[ChildOf(typeof(DMW.PreviousParagraphMarkRunProperties))]
[ChildOf(typeof(DMW.PreviousRunProperties))]
[ChildOf(typeof(DMW.RunProperties))]
[ChildOf(typeof(DMW.TableStyleRunProperties))]
public partial class Scene3D: ModelElement<DXO10W.Scene3D>, IDrawingProperty
{
  /// <summary>
  /// The camera settings for the 3D scene, specifying position, orientation, and perspective for rendering.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Scene3D.Camera))]
  public Camera? Camera
  {
    get => GetProperty<Camera>(ref _Camera, GetBackstageObject()?.Camera);
    set => SetProperty(ref _Camera, value);
  }
  private Camera? _Camera;

  /// <summary>
  /// The lighting rig configuration for the 3D scene, defining the arrangement and properties of lights used for illumination.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Scene3D.LightRig))]
  public LightRig? LightRig
  {
    get => GetProperty<LightRig>(ref _LightRig, GetBackstageObject()?.LightRig);
    set => SetProperty(ref _LightRig, value);
  }
  private LightRig? _LightRig;
}
