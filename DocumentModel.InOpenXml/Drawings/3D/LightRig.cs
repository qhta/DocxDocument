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
    get => GetValueProperty<LightRigType>(ref _Rig, GetBackstageElement()?.Rig);
    set => UpdateField(ref _Rig, value);
  }

  private LightRigType? _Rig;

  /// <summary>
  ///   Direction of the light rig.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.LightRig.Direction))]
  public LightRigDirection? Direction
  {
    get => GetValueProperty<LightRigDirection>(ref _Direction, GetBackstageElement()?.Direction);
    set => UpdateField(ref _Direction, value);
  }

  private LightRigDirection? _Direction;

  /// <summary>
  ///   Rotation settings for the light rig.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.LightRig.Rotation))]
  public Rotation? Rotation
  {
    get => GetProperty<Rotation>(ref _Rotation, GetBackstageElement()?.Rotation);
    set => UpdateField(ref _Rotation, value);
  }

  private Rotation? _Rotation;
}