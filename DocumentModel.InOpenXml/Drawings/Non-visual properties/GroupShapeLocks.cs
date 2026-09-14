namespace DocumentModel.Drawings;

/// <summary>
///   Represents locking options for a group shape, restricting user actions such as grouping, ungrouping, selection, rotation, movement, and resizing.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ExtensionList</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.GroupShapeLocks))]
[DataContract]
[XmlRoot("GroupShapeLocks", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(DMD.ChartDrawing.NonVisualGroupShapeDrawingProperties))]
[ChildOf(typeof(NonVisualGroupDrawingShapeProperties<>))]
[ChildOf(typeof(DMDO.NonVisualGroupDrawingShapeProperties))]
[ChildOf(typeof(DMWD.NonVisualGroupDrawingShapeProperties))]
public partial class GroupShapeLocks: ModelElement<DXD.GroupShapeLocks>
{
  /// <summary>
  ///   Disallows grouping of shapes within the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GroupShapeLocks.NoGrouping))]
  public bool? NoGrouping
  {
    get => GetProperty<bool>(ref _NoGrouping, GetBackstageObject()?.NoGrouping);
    set => SetProperty(ref _NoGrouping, value);
  }
  private bool? _NoGrouping;

  /// <summary>
  ///   Disallows ungrouping of the group shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GroupShapeLocks.NoUngrouping))]
  public bool? NoUngrouping
  {
    get => GetProperty<bool>(ref _NoUngrouping, GetBackstageObject()?.NoUngrouping);
    set => SetProperty(ref _NoUngrouping, value);
  }
  private bool? _NoUngrouping;

  /// <summary>
  ///   Disallows selection of the group shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GroupShapeLocks.NoSelection))]
  public bool? NoSelection
  {
    get => GetProperty<bool>(ref _NoSelection, GetBackstageObject()?.NoSelection);
    set => SetProperty(ref _NoSelection, value);
  }
  private bool? _NoSelection;

  /// <summary>
  ///   Disallows rotation of the group shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GroupShapeLocks.NoRotation))]
  public bool? NoRotation
  {
    get => GetProperty<bool>(ref _NoRotation, GetBackstageObject()?.NoRotation);
    set => SetProperty(ref _NoRotation, value);
  }
  private bool? _NoRotation;

  /// <summary>
  ///   Disallows changing the aspect ratio of the group shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GroupShapeLocks.NoChangeAspect))]
  public bool? NoChangeAspect
  {
    get => GetProperty<bool>(ref _NoChangeAspect, GetBackstageObject()?.NoChangeAspect);
    set => SetProperty(ref _NoChangeAspect, value);
  }
  private bool? _NoChangeAspect;

  /// <summary>
  ///   Disallows moving the group shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GroupShapeLocks.NoMove))]
  public bool? NoMove
  {
    get => GetProperty<bool>(ref _NoMove, GetBackstageObject()?.NoMove);
    set => SetProperty(ref _NoMove, value);
  }
  private bool? _NoMove;

  /// <summary>
  ///   Disallows resizing the group shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GroupShapeLocks.NoResize))]
  public bool? NoResize
  {
    get => GetProperty<bool>(ref _NoResize, GetBackstageObject()?.NoResize);
    set => SetProperty(ref _NoResize, value);
  }
  private bool? _NoResize;

  /// <summary>
  /// List of extension elements.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GroupShapeLocks.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetProperty<ExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}
