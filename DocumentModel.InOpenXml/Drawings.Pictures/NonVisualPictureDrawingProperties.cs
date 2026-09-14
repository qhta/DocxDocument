namespace DocumentModel.Drawings.Pictures;
/// <summary>
///   Non-Visual Picture Drawing Properties.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.NonVisualPicturePropertiesExtensionList</description></item>
/// <item><description>DocumentModel.Drawings.PictureLocks</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDP.NonVisualPictureDrawingProperties))]
[DataContract]
[XmlRoot("NonVisualPictureDrawingProperties", Namespace = "DocumentModel.Drawings.Pictures")]
[ChildOf(typeof(NonVisualPictureProperties))]
public partial class NonVisualPictureDrawingProperties : NonVisualDrawingProperties<DXDP.NonVisualPictureDrawingProperties>
{

  /// <summary>
  ///   PictureLocks.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.PictureLocks))]
  public PictureLocks? PictureLocks
  {
    get => GetElement<PictureLocks?, DXD.PictureLocks>(ref _PictureLocks, GetBackstageObject());
    set => SetProperty(ref _PictureLocks, value);
  }
  private PictureLocks? _PictureLocks;

  /// <summary>
  ///   NonVisualPicturePropertiesExtensionList.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.NonVisualPicturePropertiesExtensionList))]
  public NonVisualPicturePropertiesExtensionList? NonVisualPicturePropertiesExtensionList
  {
    get => GetElement<NonVisualPicturePropertiesExtensionList?, DXD.NonVisualPicturePropertiesExtensionList>(ref _NonVisualPicturePropertiesExtensionList, GetBackstageObject());
    set => SetProperty(ref _NonVisualPicturePropertiesExtensionList, value);
  }
  private NonVisualPicturePropertiesExtensionList? _NonVisualPicturePropertiesExtensionList;
}
