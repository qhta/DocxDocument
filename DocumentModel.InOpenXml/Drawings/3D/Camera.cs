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
    get => _Preset ??= (PresetCamera?)GetProperty<PresetCamera?>(GetBackstageElement()?.Preset);
    set => UpdateField(ref _Preset, value, nameof(Preset));
  }
  private PresetCamera? _Preset;

  /// <summary>
  /// Field of view.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Camera.FieldOfView))]
  public Int32? FieldOfView
  {
    get => _FieldOfView ??= (Int32?)GetProperty<Int32?>(GetBackstageElement()?.FieldOfView);
    set => UpdateField(ref _FieldOfView, value, nameof(FieldOfView));
  }
  private Int32? _FieldOfView;

  /// <summary>
  /// Zoom factor.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Camera.Zoom))]
  public Int32? Zoom
  {
    get => _Zoom ??= (Int32?)GetProperty<Int32?>(GetBackstageElement()?.Zoom);
    set => UpdateField(ref _Zoom, value, nameof(Zoom));
  }
  private Int32? _Zoom;

  /// <summary>
  /// Camera rotation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Camera.Rotation))]
  public Rotation? Rotation
  {
    get => _Rotation ??= (Rotation?)GetProperty<Rotation?>(GetBackstageElement()?.Rotation);
    set => UpdateField(ref _Rotation, value, nameof(Rotation));
  }
  private Rotation? _Rotation;
}