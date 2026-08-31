namespace DocumentModel.Drawings;

/// <summary>
///   Represents a light rig configuration, including preset, direction, and rotation for 3D scenes or objects.
/// </summary>
[OpenXmlType(typeof(DXD.LightRig))]
[DataContract]
[XmlRoot("LightRig", Namespace = "DocumentModel.Drawings")]
public partial class LightRig: ModelElement<DXD.LightRig>
{
  /// <summary>
  ///   Preset type of the light rig.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.LightRig.Rig))]
  public LightRigType? Rig
  {
    get => _Rig ??= (LightRigType?)GetProperty<LightRigType?>(GetBackstageElement()?.Rig);
    set => UpdateField(ref _Rig, value, nameof(Rig));
  }

  private LightRigType? _Rig;

  /// <summary>
  ///   Direction of the light rig.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.LightRig.Direction))]
  public LightRigDirection? Direction
  {
    get => _Direction ??= (LightRigDirection?)GetProperty<LightRigDirection?>(GetBackstageElement()?.Direction);
    set => UpdateField(ref _Direction, value, nameof(Direction));
  }

  private LightRigDirection? _Direction;

  /// <summary>
  ///   Rotation settings for the light rig.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.LightRig.Rotation))]
  public Rotation? Rotation
  {
    get => _Rotation ??= (Rotation?)GetProperty<Rotation?>(GetBackstageElement()?.Rotation);
    set => UpdateField(ref _Rotation, value, nameof(Rotation));
  }

  private Rotation? _Rotation;
}