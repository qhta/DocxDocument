using DocumentModel.Drawings;

namespace DocumentModel.Wordprocessing.Drawings;

/// <summary>
/// Camera settings for 3D effects in drawing elements.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Rotation</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO10W.Camera))]
[DataContract]
[XmlRoot("Camera", Namespace = "DocumentModel.Wordprocessing.Drawings")]
[ChildOf(typeof(DMWD.Scene3D))]
public partial class Camera: ModelElement<DXO10W.Camera>
{
  /// <summary>
  /// Preset camera type.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.Camera.PresetCameraType))]
  public PresetCamera? Preset
  {
    get => GetProperty(ref _Preset);
    set => SetProperty(ref _Preset, value);
  }
  private PresetCamera? _Preset;
}

