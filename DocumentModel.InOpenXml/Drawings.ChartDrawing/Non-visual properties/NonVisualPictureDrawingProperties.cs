namespace DocumentModel.Drawings.ChartDrawing;

/// <summary>
///   Describes non-visual properties for a picture in chart drawings, including resizing preferences, locking options, and extension data.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.NonVisualPicturePropertiesExtensionList</description></item>
/// <item><description>DocumentModel.Drawings.PictureLocks</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDCD.NonVisualPictureDrawingProperties))]
[DataContract]
[XmlRoot("NonVisualPictureDrawingProperties", Namespace = "DocumentModel.Drawings.ChartDrawing")]
[ChildOf(typeof(NonVisualPictureProperties))]
public partial class NonVisualPictureDrawingProperties: ModelElement<DXDCD.NonVisualPictureDrawingProperties>
{
  /// <summary>
  ///   Indicates whether the picture should prefer relative resizing when scaled within its container.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.NonVisualPictureDrawingProperties.PreferRelativeResize))]
  public bool? PreferRelativeResize
  {
    get => GetProperty<bool>(ref _PreferRelativeResize, GetBackstageObject()?.PreferRelativeResize);
    set => SetProperty(ref _PreferRelativeResize, value);
  }
  private bool? _PreferRelativeResize;

  /// <summary>
  ///   Specifies locking options that restrict editing or manipulation of the picture.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.NonVisualPictureDrawingProperties.PictureLocks))]
  public PictureLocks? PictureLocks
  {
    get => GetProperty<PictureLocks>(ref _PictureLocks, GetBackstageObject()?.PictureLocks);
    set => SetProperty(ref _PictureLocks, value);
  }
  private PictureLocks? _PictureLocks;

  /// <summary>
  ///   Extension list for additional or future non-visual picture properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.NonVisualPictureDrawingProperties.NonVisualPicturePropertiesExtensionList))]
  public NonVisualPicturePropertiesExtensionList? NonVisualPicturePropertiesExtensionList
  {
    get => GetProperty<NonVisualPicturePropertiesExtensionList>(ref _NonVisualPicturePropertiesExtensionList, GetBackstageObject()
        ?.NonVisualPicturePropertiesExtensionList);
    set => SetProperty(ref _NonVisualPicturePropertiesExtensionList, value);
  }
  private NonVisualPicturePropertiesExtensionList? _NonVisualPicturePropertiesExtensionList;
}
