namespace DocumentModel.Drawings.Pictures;
/// <summary>
///   Non-Visual Picture Drawing Properties.
/// </summary>
[OpenXmlType(typeof(DXDP.NonVisualDrawingProperties))]
[DataContract]
[XmlRoot("NonVisualPictureDrawingProperties", Namespace = "DocumentModel.Drawings.Pictures")]
public partial class NonVisualPictureDrawingProperties : NonVisualDrawingProperties<DXDP.NonVisualDrawingProperties>
{

  ///// <summary>
  /////   PictureLocks.
  ///// </summary>
  //[DataMember]
  //[OpenXmlElement(typeof(DXD.PictureLocks))]
  //public PictureLocks? PictureLocks
  //{
  //  get => GetElement<PictureLocks?, DXD.PictureLocks>(ref _PictureLocks, GetBackstageElement());
  //  set => SetProperty(ref _PictureLocks, value);
  //}
  //private PictureLocks? _PictureLocks;

  ///// <summary>
  /////   NonVisualPicturePropertiesExtensionList.
  ///// </summary>
  //[DataMember]
  //[OpenXmlElement(typeof(DXD.NonVisualPicturePropertiesExtensionList))]
  //public NonVisualPicturePropertiesExtensionList? NonVisualPicturePropertiesExtensionList
  //{
  //  get => GetElement<NonVisualPicturePropertiesExtensionList?, DXD.NonVisualPicturePropertiesExtensionList>(ref _NonVisualPicturePropertiesExtensionList, GetBackstageElement());
  //  set => SetProperty(ref _NonVisualPicturePropertiesExtensionList, value);
  //}
  //private NonVisualPicturePropertiesExtensionList? _NonVisualPicturePropertiesExtensionList;
}