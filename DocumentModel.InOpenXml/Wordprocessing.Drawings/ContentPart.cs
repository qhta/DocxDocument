using DocumentModel.Drawings;

namespace DocumentModel.Wordprocessing.Drawings;

/// <summary>
///   Represents a content part in a WordprocessingML document, providing properties for visual and non-visual shape properties, transformation, and extension data.
///   Enables advanced configuration and management of embedded or linked content parts, supporting black-and-white rendering, relationship references, and OfficeArt extensions.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.Drawings.Transform2D</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.WordNonVisualContentPartShapeProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO10W.ContentPart))]
[DataContract]
[XmlRoot("ContentPart", Namespace = "DocumentModel.Wordprocessing.Drawings")]
[ChildOf(typeof(DMD.GraphicData))]
[ChildOf(typeof(GroupShape))]
[ChildOf(typeof(WordprocessingCanvas))]
[ChildOf(typeof(WordprocessingGroup))]
[ChildOf(typeof(WordprocessingGroupType<>))]
public partial class ContentPart: ModelElement<DXO10W.ContentPart>, IOfficeArtExtendableElement
{
  /// <summary>
  ///   Black-and-white rendering mode for the content part, controlling how the part is displayed in monochrome or grayscale output.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.ContentPart.BlackWhiteMode))]
  public BlackWhiteMode? BlackWhiteMode
  {
    get => GetProperty<BlackWhiteMode>(ref _BlackWhiteMode, GetBackstageObject()?.BlackWhiteMode);
    set => SetProperty(ref _BlackWhiteMode, value);
  }
  private BlackWhiteMode? _BlackWhiteMode;

  /// <summary>
  ///   Relationship ID referencing the associated content part, linking this shape to an embedded or external resource.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.ContentPart.RelationshipId))]
  public string? RelationshipId
  {
    get => GetProperty(ref _RelationshipId, GetBackstageObject()?.RelationshipId);
    set => SetProperty(ref _RelationshipId, value);
  }
  private string? _RelationshipId;

  /// <summary>
  ///   Non-visual shape properties for the content part, specifying metadata and configuration not directly affecting rendering (e.g., IDs, names, or locks).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.ContentPart.WordNonVisualContentPartShapeProperties))]
  public WordNonVisualContentPartShapeProperties? WordNonVisualContentPartShapeProperties
  {
    get => GetProperty<WordNonVisualContentPartShapeProperties>(ref _WordNonVisualContentPartShapeProperties, GetBackstageObject()
        ?.WordNonVisualContentPartShapeProperties);
    set => SetProperty(ref _WordNonVisualContentPartShapeProperties, value);
  }
  private WordNonVisualContentPartShapeProperties? _WordNonVisualContentPartShapeProperties;

  /// <summary>
  ///   2D transformation properties for the content part, specifying scaling, rotation, and translation for layout and positioning.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.ContentPart.Transform2D))]
  public Transform2D? Transform2D
  {
    get => GetProperty<Transform2D>(ref _Transform2D, GetBackstageObject()?.Transform2D);
    set => SetProperty(ref _Transform2D, value);
  }
  private Transform2D? _Transform2D;

  /// <summary>
  ///   List of OfficeArt extension elements for the content part, allowing for future extensibility and application-specific data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.ContentPart.OfficeArtExtensionList))]
  public OfficeArtExtensionList? OfficeArtExtensionList
  {
    get => GetProperty<OfficeArtExtensionList>(ref _OfficeArtExtensionList, GetBackstageObject()?.OfficeArtExtensionList);
    set => SetProperty(ref _OfficeArtExtensionList, value);
  }
  private OfficeArtExtensionList? _OfficeArtExtensionList;
}
