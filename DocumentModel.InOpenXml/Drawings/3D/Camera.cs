namespace DocumentModel.Drawings;

/// <summary>
/// Camera settings for 3D effects in drawing elements.
/// </summary>
[OpenXmlType(typeof(DXD.Camera))]
[DataContract]
[XmlRoot("Camera", Namespace = "DocumentModel.Drawings")]
public partial class Camera: ModelElement<DXD.Camera>
{
  /// <summary>
  /// Preset camera type.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Camera.Preset))]
  public PresetCamera? Preset
  {
    get => GetValueProperty<PresetCamera>(ref _Preset, GetBackstageElement()?.Preset);
    set => UpdateField(ref _Preset, value);
  }
  private PresetCamera? _Preset;

  /// <summary>
  /// Field of view.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Camera.FieldOfView))]
  public Int32? FieldOfView
  {
    get => GetValueProperty<int>(ref _FieldOfView, GetBackstageElement()?.FieldOfView);
    set => UpdateField(ref _FieldOfView, value);
  }
  private Int32? _FieldOfView;

  /// <summary>
  /// Zoom factor.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Camera.Zoom))]
  public Int32? Zoom
  {
    get => GetValueProperty<int>(ref _Zoom, GetBackstageElement()?.Zoom);
    set => UpdateField(ref _Zoom, value);
  }
  private Int32? _Zoom;

  /// <summary>
  /// Camera rotation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Camera.Rotation))]
  public Rotation? Rotation
  {
    get => GetProperty<Rotation>(ref _Rotation, GetBackstageElement()?.Rotation);
    set => UpdateField(ref _Rotation, value);
  }
  private Rotation? _Rotation;
}