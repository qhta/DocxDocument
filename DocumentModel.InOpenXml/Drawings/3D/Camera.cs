namespace DocumentModel.Drawings;

/// <summary>
/// Camera settings for 3D effects in drawing elements.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Rotation</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.Camera))]
[DataContract]
[XmlRoot("Camera", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(DMD.Diagrams.Scene3D))]
[ChildOf(typeof(HiddenScene3D))]
[ChildOf(typeof(Scene3DType))]
public partial class Camera: ModelElement<DXD.Camera>
{
  /// <summary>
  /// Preset camera type.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.Camera.Preset))]
  public PresetCamera? Preset
  {
    get => GetProperty<PresetCamera>(ref _Preset, GetBackstageObject()?.Preset);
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
    get => GetProperty<int>(ref _FieldOfView, GetBackstageObject()?.FieldOfView);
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
    get => GetProperty<int>(ref _Zoom, GetBackstageObject()?.Zoom);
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
    get => GetProperty<Rotation>(ref _Rotation, GetBackstageObject()?.Rotation);
    set => SetProperty(ref _Rotation, value);
  }
  private Rotation? _Rotation;
}
