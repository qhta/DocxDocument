namespace DocumentModel.Drawings;

/// <summary>
/// Represents locking options for a connection shape, allowing restriction of various editing and formatting actions.
/// </summary>
[OpenXmlType(typeof(DXD.ConnectionShapeLocks))]
[DataContract]
[XmlRoot("ConnectionShapeLocks", Namespace = "DocumentModel.Drawings")]
public partial class ConnectionShapeLocks: ModelElement<DXD.ConnectionShapeLocks>
{
  /// <summary>
  /// Gets or sets a value indicating whether grouping of the shape is disallowed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ConnectionShapeLocks.NoGrouping))]
  public bool? NoGrouping
  {
    get => GetValueProperty<bool>(ref _NoGrouping, GetBackstageElement()?.NoGrouping);
    set => UpdateField(ref _NoGrouping, value);
  }

  private bool? _NoGrouping;

  /// <summary>
  /// Gets or sets a value indicating whether selection of the shape is disallowed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ConnectionShapeLocks.NoSelection))]
  public bool? NoSelection
  {
    get => GetValueProperty<bool>(ref _NoSelection, GetBackstageElement()?.NoSelection);
    set => UpdateField(ref _NoSelection, value);
  }

  private bool? _NoSelection;

  /// <summary>
  /// Gets or sets a value indicating whether rotation of the shape is disallowed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ConnectionShapeLocks.NoRotation))]
  public bool? NoRotation
  {
    get => GetValueProperty<bool>(ref _NoRotation, GetBackstageElement()?.NoRotation);
    set => UpdateField(ref _NoRotation, value);
  }

  private bool? _NoRotation;

  /// <summary>
  /// Gets or sets a value indicating whether changing the aspect ratio of the shape is disallowed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ConnectionShapeLocks.NoChangeAspect))]
  public bool? NoChangeAspect
  {
    get => GetValueProperty<bool>(ref _NoChangeAspect, GetBackstageElement()?.NoChangeAspect);
    set => UpdateField(ref _NoChangeAspect, value);
  }

  private bool? _NoChangeAspect;

  /// <summary>
  /// Gets or sets a value indicating whether moving the shape is disallowed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ConnectionShapeLocks.NoMove))]
  public bool? NoMove
  {
    get => GetValueProperty<bool>(ref _NoMove, GetBackstageElement()?.NoMove);
    set => UpdateField(ref _NoMove, value);
  }

  private bool? _NoMove;

  /// <summary>
  /// Gets or sets a value indicating whether resizing the shape is disallowed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ConnectionShapeLocks.NoResize))]
  public bool? NoResize
  {
    get => GetValueProperty<bool>(ref _NoResize, GetBackstageElement()?.NoResize);
    set => UpdateField(ref _NoResize, value);
  }

  private bool? _NoResize;

  /// <summary>
  /// Gets or sets a value indicating whether editing the shape's points is disallowed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ConnectionShapeLocks.NoEditPoints))]
  public bool? NoEditPoints
  {
    get => GetValueProperty<bool>(ref _NoEditPoints, GetBackstageElement()?.NoEditPoints);
    set => UpdateField(ref _NoEditPoints, value);
  }

  private bool? _NoEditPoints;

  /// <summary>
  /// Gets or sets a value indicating whether showing adjust handles on the shape is disallowed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ConnectionShapeLocks.NoAdjustHandles))]
  public bool? NoAdjustHandles
  {
    get => GetValueProperty<bool>(ref _NoAdjustHandles, GetBackstageElement()?.NoAdjustHandles);
    set => UpdateField(ref _NoAdjustHandles, value);
  }

  private bool? _NoAdjustHandles;

  /// <summary>
  /// Gets or sets a value indicating whether changing the arrowheads of the connector is disallowed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ConnectionShapeLocks.NoChangeArrowheads))]
  public bool? NoChangeArrowheads
  {
    get => GetValueProperty<bool>(ref _NoChangeArrowheads, GetBackstageElement()?.NoChangeArrowheads);
    set => UpdateField(ref _NoChangeArrowheads, value);
  }

  private bool? _NoChangeArrowheads;

  /// <summary>
  /// Gets or sets a value indicating whether changing the shape type is disallowed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ConnectionShapeLocks.NoChangeShapeType))]
  public bool? NoChangeShapeType
  {
    get => GetValueProperty<bool>(ref _NoChangeShapeType, GetBackstageElement()?.NoChangeShapeType);
    set => UpdateField(ref _NoChangeShapeType, value);
  }

  private bool? _NoChangeShapeType;

  /// <summary>
  /// Extension list for additional connector locking options.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ConnectionShapeLocks.ConnectorLockingExtensionList))]
  public ConnectorLockingExtensionList? ConnectorLockingExtensionList
  {
    get => GetProperty<ConnectorLockingExtensionList>(ref _ConnectorLockingExtensionList, GetBackstageElement()?.ConnectorLockingExtensionList);
    set => UpdateField(ref _ConnectorLockingExtensionList, value);
  }

  private ConnectorLockingExtensionList? _ConnectorLockingExtensionList;
}