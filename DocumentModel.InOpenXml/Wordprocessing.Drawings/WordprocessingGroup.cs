namespace DocumentModel.Wordprocessing.Drawings;

/// <summary>
/// Represents a group of drawing elements within a Wordprocessing document.
/// This class provides access to non-visual properties, group properties, child shapes, graphic frames, pictures, and extension data, enabling hierarchical organization and advanced layout of graphical content.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Pictures.Picture</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.ContentPart</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.GroupShape</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.NonVisualGroupDrawingShapeProperties</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.WordprocessingShape</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO10WDG.WordprocessingGroup))]
[DataContract]
[XmlRoot("WordprocessingGroup", Namespace = "DocumentModel.Wordprocessing.Drawings")]
[ChildOf(typeof(DMD.GraphicData))]
[ChildOf(typeof(WordprocessingCanvas))]
public partial class WordprocessingGroup: WordprocessingGroupType<DXO10WDG.WordprocessingGroup>
{
  /// <summary>
  /// List of OfficeArt extensions associated with the group, allowing for additional metadata or custom features.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXOD.OfficeArtExtensionList))]
  public DMD.OfficeArtExtensionList? OfficeArtExtensionList
  {
    get => GetProperty(ref _OfficeArtExtensionList);
    set => SetProperty(ref _OfficeArtExtensionList, value);
  }

  private DMD.OfficeArtExtensionList? _OfficeArtExtensionList;

  ///// <summary>
  ///// Non-visual properties for the group type, including identifiers, names, and descriptive information.
  ///// </summary>
  //[DataMember]
  //[OpenXmlProperty(nameof(DXO10WDG.WordprocessingGroupType.NonVisualDrawingProperties))]
  //public NonVisualDrawingProperties? NonVisualDrawingProperties
  //{
  //  get => GetProperty(ref _NonVisualDrawingProperties);
  //  set => SetProperty(ref _NonVisualDrawingProperties, value);
  //}
  //private NonVisualDrawingProperties? _NonVisualDrawingProperties;

  ///// <summary>
  ///// Non-visual properties specific to group drawing shapes, such as locking and extension settings.
  ///// </summary>
  //[DataMember]
  //[OpenXmlProperty(nameof(DXO10WDG.WordprocessingGroupType.NonVisualGroupDrawingShapeProperties))]
  //public NonVisualGroupDrawingShapeProperties? NonVisualGroupDrawingShapeProperties
  //{
  //  get => GetProperty(ref _NonVisualGroupDrawingShapeProperties);
  //  set => SetProperty(ref _NonVisualGroupDrawingShapeProperties, value);
  //}
  //private NonVisualGroupDrawingShapeProperties? _NonVisualGroupDrawingShapeProperties;

  ///// <summary>
  ///// Properties for the group shape, including layout, transformation, and grouping behavior.
  ///// </summary>
  //[DataMember]
  //[OpenXmlProperty(nameof(DXO10WDG.WordprocessingGroupType.GroupShapeProperties))]
  //public GroupShapeProperties? GroupShapeProperties
  //{
  //  get => GetProperty(ref _GroupShapeProperties);
  //  set => SetProperty(ref _GroupShapeProperties, value);
  //}
  //private GroupShapeProperties? _GroupShapeProperties;
}
