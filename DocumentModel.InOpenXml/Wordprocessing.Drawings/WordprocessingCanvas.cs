namespace DocumentModel.Wordprocessing.Drawings;
/// <summary>
/// Represents a canvas element in a Wordprocessing document for grouping and organizing graphical content.
/// This class provides access to background formatting, whole formatting, shapes, pictures, groups, graphic frames, and extension data, enabling advanced layout and rendering of graphical objects within the document.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Pictures.Picture</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.BackgroundFormatting</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.ContentPart</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.GraphicFrameType</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.WholeFormatting</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.WordprocessingGroup</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.WordprocessingShape</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO10WDC.WordprocessingCanvas))]
[DataContract]
[XmlRoot("WordprocessingCanvas", Namespace = "DocumentModel.Wordprocessing.Drawings")]
[ChildOf(typeof(DMD.GraphicData))]
public partial class WordprocessingCanvas : ModelElementWithItems<DXO10WDC.WordprocessingCanvas>
{
  ///// <summary>
  ///// Background formatting settings for the canvas, specifying fill, effects, and other background properties.
  ///// </summary>
  //[DataMember]
  //[OpenXmlProperty(nameof(DXO10WDC.WordprocessingCanvas.BackgroundFormatting))]
  //public BackgroundFormatting? BackgroundFormatting
  //{
  //  get => GetProperty(ref _BackgroundFormatting, GetBackstageObject()?.BackgroundFormatting);
  //  set => SetProperty(ref _BackgroundFormatting, value);
  //}
  //private BackgroundFormatting? _BackgroundFormatting;

  ///// <summary>
  ///// Whole formatting settings for the canvas, specifying outline and effects applied to the entire canvas.
  ///// </summary>
  //[DataMember]
  //[OpenXmlProperty(nameof(DXO10WDC.WordprocessingCanvas.WholeFormatting))]
  //public WholeFormatting? WholeFormatting
  //{
  //  get => GetProperty(ref _WholeFormatting, GetBackstageObject()?.WholeFormatting);
  //  set => SetProperty(ref _WholeFormatting, value);
  //}
  //private WholeFormatting? _WholeFormatting;

  /// <summary>
  /// List of OfficeArt extensions associated with the canvas, allowing for additional metadata or custom features.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXOD.OfficeArtExtensionList))]
  public DMD.OfficeArtExtensionList? OfficeArtExtensionList
  {
    get => GetElement(ref _OfficeArtExtensionList, GetBackstageObject(), typeof(DXOD.OfficeArtExtensionList));
    set => SetProperty(ref _OfficeArtExtensionList, value);
  }
  private DMD.OfficeArtExtensionList? _OfficeArtExtensionList;
}
