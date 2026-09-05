namespace DocumentModel.Drawings;

/// <summary>
///   Represents locking options for a group shape, restricting user actions such as grouping, ungrouping, selection, rotation, movement, and resizing.
/// </summary>
[OpenXmlType(typeof(DXD.GroupShapeLocks))]
[DataContract]
[XmlRoot("GroupShapeLocks", Namespace = "DocumentModel.Drawings")]
public partial class GroupShapeLocks: ModelElement<DXD.GroupShapeLocks>, IExtendableElement
{
  /// <summary>
  ///   Disallows grouping of shapes within the group.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GroupShapeLocks.NoGrouping))]
  public bool? NoGrouping
  {
    get => GetValueProperty<bool>(ref _NoGrouping, GetBackstageElement()?.NoGrouping);
    set => UpdateField(ref _NoGrouping, value);
  }

  private bool? _NoGrouping;

  /// <summary>
  ///   Disallows ungrouping of the group shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GroupShapeLocks.NoUngrouping))]
  public bool? NoUngrouping
  {
    get => GetValueProperty<bool>(ref _NoUngrouping, GetBackstageElement()?.NoUngrouping);
    set => UpdateField(ref _NoUngrouping, value);
  }

  private bool? _NoUngrouping;

  /// <summary>
  ///   Disallows selection of the group shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GroupShapeLocks.NoSelection))]
  public bool? NoSelection
  {
    get => GetValueProperty<bool>(ref _NoSelection, GetBackstageElement()?.NoSelection);
    set => UpdateField(ref _NoSelection, value);
  }

  private bool? _NoSelection;

  /// <summary>
  ///   Disallows rotation of the group shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GroupShapeLocks.NoRotation))]
  public bool? NoRotation
  {
    get => GetValueProperty<bool>(ref _NoRotation, GetBackstageElement()?.NoRotation);
    set => UpdateField(ref _NoRotation, value);
  }

  private bool? _NoRotation;

  /// <summary>
  ///   Disallows changing the aspect ratio of the group shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GroupShapeLocks.NoChangeAspect))]
  public bool? NoChangeAspect
  {
    get => GetValueProperty<bool>(ref _NoChangeAspect, GetBackstageElement()?.NoChangeAspect);
    set => UpdateField(ref _NoChangeAspect, value);
  }

  private bool? _NoChangeAspect;

  /// <summary>
  ///   Disallows moving the group shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GroupShapeLocks.NoMove))]
  public bool? NoMove
  {
    get => GetValueProperty<bool>(ref _NoMove, GetBackstageElement()?.NoMove);
    set => UpdateField(ref _NoMove, value);
  }

  private bool? _NoMove;

  /// <summary>
  ///   Disallows resizing the group shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GroupShapeLocks.NoResize))]
  public bool? NoResize
  {
    get => GetValueProperty<bool>(ref _NoResize, GetBackstageElement()?.NoResize);
    set => UpdateField(ref _NoResize, value);
  }

  private bool? _NoResize;

  /// <summary>
  /// List of extension elements.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GroupShapeLocks.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetProperty<ExtensionList>(ref _ExtensionList, GetBackstageElement()?.ExtensionList);
    set => UpdateField(ref _ExtensionList, value);
  }

  private ExtensionList? _ExtensionList;
}