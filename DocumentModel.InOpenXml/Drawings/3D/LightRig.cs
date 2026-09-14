namespace DocumentModel.Drawings;

/// <summary>
///   Represents a light rig configuration, including preset, direction, and rotation for 3D scenes or objects.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Rotation</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.LightRig))]
[DataContract]
[XmlRoot("LightRig", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(DMD.Diagrams.Scene3D))]
[ChildOf(typeof(HiddenScene3D))]
[ChildOf(typeof(Scene3DType))]
public partial class LightRig: ModelElement<DXD.LightRig>
{
  /// <summary>
  ///   Preset type of the light rig.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.LightRig.Rig))]
  public LightRigType? Rig
  {
    get => GetProperty<LightRigType>(ref _Rig, GetBackstageObject()?.Rig);
    set => SetProperty(ref _Rig, value);
  }
  private LightRigType? _Rig;

  /// <summary>
  ///   Direction of the light rig.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.LightRig.Direction))]
  public LightRigDirection? Direction
  {
    get => GetProperty<LightRigDirection>(ref _Direction, GetBackstageObject()?.Direction);
    set => SetProperty(ref _Direction, value);
  }
  private LightRigDirection? _Direction;

  /// <summary>
  ///   Rotation settings for the light rig.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.LightRig.Rotation))]
  public Rotation? Rotation
  {
    get => GetProperty<Rotation>(ref _Rotation, GetBackstageObject()?.Rotation);
    set => SetProperty(ref _Rotation, value);
  }
  private Rotation? _Rotation;
}
