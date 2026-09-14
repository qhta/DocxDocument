namespace DocumentModel.Drawings;

/// <summary>
///   Represents the set of locks that can be applied to a content part in DrawingML, restricting user actions such as grouping, selection, rotation, resizing, and editing.
///   Enables fine-grained control over user interaction with content parts in Office drawings.
/// </summary>
[OpenXmlType(typeof(DXO10D.ContentPartLocks))]
[DataContract]
[XmlRoot("ContentPartLocks", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(DMD.ChartDrawings.NonVisualInkContentPartProperties))]
[ChildOf(typeof(DMWD.NonVisualInkContentPartProperties))]
public partial class ContentPartLocks: ModelElement<DXO10D.ContentPartLocks>, IOfficeArtExtendableElement
{
  /// <summary>
  ///   Prevents grouping of the content part with other shapes or objects.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ContentPartLocks.NoGrouping))]
  public bool? NoGrouping
  {
    get => GetProperty<bool>(ref _NoGrouping, GetBackstageObject()?.NoGrouping);
    set => SetProperty(ref _NoGrouping, value);
  }
  private bool? _NoGrouping;

  /// <summary>
  ///   Prevents selection of the content part in the user interface.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ContentPartLocks.NoSelection))]
  public bool? NoSelection
  {
    get => GetProperty<bool>(ref _NoSelection, GetBackstageObject()?.NoSelection);
    set => SetProperty(ref _NoSelection, value);
  }
  private bool? _NoSelection;

  /// <summary>
  ///   Prevents rotation of the content part.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ContentPartLocks.NoRotation))]
  public bool? NoRotation
  {
    get => GetProperty<bool>(ref _NoRotation, GetBackstageObject()?.NoRotation);
    set => SetProperty(ref _NoRotation, value);
  }
  private bool? _NoRotation;

  /// <summary>
  ///   Prevents changing the aspect ratio of the content part.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ContentPartLocks.NoChangeAspect))]
  public bool? NoChangeAspect
  {
    get => GetProperty<bool>(ref _NoChangeAspect, GetBackstageObject()?.NoChangeAspect);
    set => SetProperty(ref _NoChangeAspect, value);
  }
  private bool? _NoChangeAspect;

  /// <summary>
  ///   Prevents moving the content part to a different location.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ContentPartLocks.NoMove))]
  public bool? NoMove
  {
    get => GetProperty<bool>(ref _NoMove, GetBackstageObject()?.NoMove);
    set => SetProperty(ref _NoMove, value);
  }
  private bool? _NoMove;

  /// <summary>
  ///   Prevents resizing the content part.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ContentPartLocks.NoResize))]
  public bool? NoResize
  {
    get => GetProperty<bool>(ref _NoResize, GetBackstageObject()?.NoResize);
    set => SetProperty(ref _NoResize, value);
  }
  private bool? _NoResize;

  /// <summary>
  ///   Prevents editing the points of the content part (e.g., for freeform shapes).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ContentPartLocks.NoEditPoints))]
  public bool? NoEditPoints
  {
    get => GetProperty<bool>(ref _NoEditPoints, GetBackstageObject()?.NoEditPoints);
    set => SetProperty(ref _NoEditPoints, value);
  }
  private bool? _NoEditPoints;

  /// <summary>
  ///   Prevents showing adjustment handles on the content part.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ContentPartLocks.NoAdjustHandles))]
  public bool? NoAdjustHandles
  {
    get => GetProperty<bool>(ref _NoAdjustHandles, GetBackstageObject()?.NoAdjustHandles);
    set => SetProperty(ref _NoAdjustHandles, value);
  }
  private bool? _NoAdjustHandles;

  /// <summary>
  ///   Prevents changing arrowheads on the content part (for lines or connectors).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ContentPartLocks.NoChangeArrowheads))]
  public bool? NoChangeArrowheads
  {
    get => GetProperty<bool>(ref _NoChangeArrowheads, GetBackstageObject()?.NoChangeArrowheads);
    set => SetProperty(ref _NoChangeArrowheads, value);
  }
  private bool? _NoChangeArrowheads;

  /// <summary>
  ///   Prevents changing the shape type of the content part.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ContentPartLocks.NoChangeShapeType))]
  public bool? NoChangeShapeType
  {
    get => GetProperty<bool>(ref _NoChangeShapeType, GetBackstageObject()?.NoChangeShapeType);
    set => SetProperty(ref _NoChangeShapeType, value);
  }
  private bool? _NoChangeShapeType;

  /// <summary>
  ///   List of OfficeArt extension elements for the content part locks, supporting extensibility and application-specific data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10D.ContentPartLocks.OfficeArtExtensionList))]
  public OfficeArtExtensionList? OfficeArtExtensionList
  {
    get => GetProperty<OfficeArtExtensionList>(ref _OfficeArtExtensionList, GetBackstageObject()?.OfficeArtExtensionList);
    set => SetProperty(ref _OfficeArtExtensionList, value);
  }
  private OfficeArtExtensionList? _OfficeArtExtensionList;
}