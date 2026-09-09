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
    get => GetProperty<PresetCamera>(ref _Preset, GetBackstageElement()?.Preset);
    set => SetProperty(ref _Preset, value);
  }
  private PresetCamera? _Preset;

  /// <summary>
  /// Field of view.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Camera.FieldOfView))]
  public Int32? FieldOfView
  {
    get => GetProperty<int>(ref _FieldOfView, GetBackstageElement()?.FieldOfView);
    set => SetProperty(ref _FieldOfView, value);
  }
  private Int32? _FieldOfView;

  /// <summary>
  /// Zoom factor.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Camera.Zoom))]
  public Int32? Zoom
  {
    get => GetProperty<int>(ref _Zoom, GetBackstageElement()?.Zoom);
    set => SetProperty(ref _Zoom, value);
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
    set => SetProperty(ref _Rotation, value);
  }
  private Rotation? _Rotation;
}