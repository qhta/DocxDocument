namespace DocumentModel.Drawings.Pictures;
/// <summary>
///   Non-Visual Picture Drawing Properties.
/// </summary>
[OpenXmlType(typeof(DXDP.NonVisualDrawingProperties))]
[DataContract]
[XmlRoot("NonVisualPictureDrawingProperties", Namespace = "DocumentModel.Drawings.Pictures")]
public partial class NonVisualPictureDrawingProperties : ModelElement<DXDP.NonVisualDrawingProperties>
{

  /// <summary>
  ///   PictureLocks.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.PictureLocks))]
  public PictureLocks? PictureLocks { get => _PictureLocks; set => UpdateField(ref _PictureLocks, value); }
  private PictureLocks? _PictureLocks;

  /// <summary>
  ///   NonVisualPicturePropertiesExtensionList.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.NonVisualPicturePropertiesExtensionList))]
  public NonVisualPicturePropertiesExtensionList? NonVisualPicturePropertiesExtensionList { get => _NonVisualPicturePropertiesExtensionList; set => UpdateField(ref _NonVisualPicturePropertiesExtensionList, value); }
  private NonVisualPicturePropertiesExtensionList? _NonVisualPicturePropertiesExtensionList;
}