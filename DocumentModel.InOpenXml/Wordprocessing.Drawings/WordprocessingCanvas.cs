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
  /// <summary>
  /// Background formatting settings for the canvas, specifying fill, effects, and other background properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10WDC.WordprocessingCanvas.BackgroundFormatting))]
  public BackgroundFormatting? BackgroundFormatting
  {
    get => GetProperty(ref _BackgroundFormatting, GetBackstageObject()?.BackgroundFormatting);
    set => SetProperty(ref _BackgroundFormatting, value);
  }
  private BackgroundFormatting? _BackgroundFormatting;

  /// <summary>
  /// Whole formatting settings for the canvas, specifying outline and effects applied to the entire canvas.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10WDC.WordprocessingCanvas.WholeFormatting))]
  public WholeFormatting? WholeFormatting
  {
    get => GetProperty(ref _WholeFormatting, GetBackstageObject()?.WholeFormatting);
    set => SetProperty(ref _WholeFormatting, value);
  }
  private WholeFormatting? _WholeFormatting;

  ///// <summary>
  ///// A shape element contained within the canvas, representing an individual graphical object.
  ///// </summary>
  //[DataMember]
  //[OpenXmlElement(typeof(DXD.Shape))]
  //public WordprocessingShape? WordprocessingShape
  //{
  //  get => GetElement<WordprocessingShape?, DXD.Shape>(ref _WordprocessingShape, GetBackstageObject());
  //  set => SetProperty(ref _WordprocessingShape, value);
  //}
  //private WordprocessingShape? _WordprocessingShape;

  ///// <summary>
  ///// A picture element contained within the canvas, representing an embedded image.
  ///// </summary>
  //[DataMember]
  //[OpenXmlElement(typeof(DXD.Picture))]
  //public DocumentModel.Drawings.Pictures.Picture? Picture
  //{
  //  get => GetElement<DocumentModel.Drawings.Pictures.Picture?, DXD.Picture>(ref _Picture, GetBackstageObject());
  //  set => SetProperty(ref _Picture, value);
  //}
  //private DocumentModel.Drawings.Pictures.Picture? _Picture;

  ///// <summary>
  ///// A group of drawing elements contained within the canvas, enabling hierarchical organization of graphical content.
  ///// </summary>
  //[DataMember]
  //[OpenXmlElement(typeof(DXO10WDG.WordprocessingGroup))]
  //public WordprocessingGroup? WordprocessingGroup
  //{
  //  get => GetElement<WordprocessingGroup?, DXO10WDG.WordprocessingGroup>(ref _WordprocessingGroup, GetBackstageObject());
  //  set => SetProperty(ref _WordprocessingGroup, value);
  //}
  //private WordprocessingGroup? _WordprocessingGroup;

  ///// <summary>
  ///// A graphic frame type element contained within the canvas, used for advanced graphical content such as images, charts, or diagrams.
  ///// </summary>
  //[DataMember]
  //[OpenXmlElement(typeof(DXO10WDC.GraphicFrameType))]
  //public GraphicFrameType? GraphicFrameType
  //{
  //  get => GetElement<GraphicFrameType?, DXO10WDC.GraphicFrameType>(ref _GraphicFrameType, GetBackstageObject());
  //  set => SetProperty(ref _GraphicFrameType, value);
  //}
  //private GraphicFrameType? _GraphicFrameType;

  /// <summary>
  /// List of OfficeArt extensions associated with the canvas, allowing for additional metadata or custom features.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXOD.OfficeArtExtensionList))]
  public DMD.OfficeArtExtensionList? OfficeArtExtensionList
  {
    get => GetElement<DMD.OfficeArtExtensionList?, DXOD.OfficeArtExtensionList>(ref _OfficeArtExtensionList, GetBackstageObject());
    set => SetProperty(ref _OfficeArtExtensionList, value);
  }
  private DMD.OfficeArtExtensionList? _OfficeArtExtensionList;
}
