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
  /// Specifies whether the picture should be resized relative to its original dimensions or not.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDP.NonVisualPictureDrawingProperties.PreferRelativeResize))]
  public bool? PreferRelativeResize
  {
    get => GetProperty(ref _PreferRelativeResize);
    set => SetProperty(ref _PreferRelativeResize, value);
  }
  private bool? _PreferRelativeResize;

  /// <summary>
  ///   PictureLocks.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.PictureLocks))]
  public PictureLocks? PictureLocks
  {
    get => GetProperty(ref _PictureLocks);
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
    get => GetProperty(ref _NonVisualPicturePropertiesExtensionList);
    set => SetProperty(ref _NonVisualPicturePropertiesExtensionList, value);
  }
  private NonVisualPicturePropertiesExtensionList? _NonVisualPicturePropertiesExtensionList;
}
