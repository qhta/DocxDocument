namespace DocumentModel.Drawings.Pictures;
/// <summary>
///   Non-Visual Picture Properties.
/// </summary>
[OpenXmlType(typeof(DXDP.NonVisualDrawingProperties))]
[DataContract]
[XmlRoot("NonVisualPictureProperties", Namespace = "DocumentModel.Drawings.Pictures")]
public partial class NonVisualPictureProperties : ModelElement<DXDP.NonVisualDrawingProperties>
{
  /// <summary>
  ///   Non-Visual Drawing Properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDP.NonVisualDrawingProperties))]
  public NonVisualDrawingProperties? NonVisualDrawingProperties { get => _NonVisualDrawingProperties; set => UpdateField(ref _NonVisualDrawingProperties, value); }
  private NonVisualDrawingProperties? _NonVisualDrawingProperties;

  /// <summary>
  ///   Non-Visual Picture Drawing Properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXDP.NonVisualPictureDrawingProperties))]
  public NonVisualPictureDrawingProperties? NonVisualPictureDrawingProperties { get => _NonVisualPictureDrawingProperties; set => UpdateField(ref _NonVisualPictureDrawingProperties, value); }
  private NonVisualPictureDrawingProperties? _NonVisualPictureDrawingProperties;
}