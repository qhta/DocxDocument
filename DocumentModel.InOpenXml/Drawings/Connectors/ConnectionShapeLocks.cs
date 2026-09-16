namespace DocumentModel.Drawings;

/// <summary>
/// Represents locking options for a connection shape, allowing restriction of various editing and formatting actions.
/// </summary>
[OpenXmlType(typeof(DXD.ConnectionShapeLocks))]
[DataContract]
[XmlRoot("ConnectionShapeLocks", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(DMD.ChartDrawing.NonVisualConnectionShapeProperties))]
[ChildOf(typeof(DMWD.NonVisualConnectorProperties))]
public partial class ConnectionShapeLocks: ModelElement<DXD.ConnectionShapeLocks>
{
  /// <summary>
  /// Gets or sets a value indicating whether grouping of the shape is disallowed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ConnectionShapeLocks.NoGrouping))]
  public bool? NoGrouping
  {
    get => GetProperty(ref _NoGrouping, GetBackstageObject()?.NoGrouping);
    set => SetProperty(ref _NoGrouping, value);
  }
  private bool? _NoGrouping;

  /// <summary>
  /// Gets or sets a value indicating whether selection of the shape is disallowed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ConnectionShapeLocks.NoSelection))]
  public bool? NoSelection
  {
    get => GetProperty(ref _NoSelection, GetBackstageObject()?.NoSelection);
    set => SetProperty(ref _NoSelection, value);
  }
  private bool? _NoSelection;

  /// <summary>
  /// Gets or sets a value indicating whether rotation of the shape is disallowed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ConnectionShapeLocks.NoRotation))]
  public bool? NoRotation
  {
    get => GetProperty(ref _NoRotation, GetBackstageObject()?.NoRotation);
    set => SetProperty(ref _NoRotation, value);
  }
  private bool? _NoRotation;

  /// <summary>
  /// Gets or sets a value indicating whether changing the aspect ratio of the shape is disallowed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ConnectionShapeLocks.NoChangeAspect))]
  public bool? NoChangeAspect
  {
    get => GetProperty(ref _NoChangeAspect, GetBackstageObject()?.NoChangeAspect);
    set => SetProperty(ref _NoChangeAspect, value);
  }
  private bool? _NoChangeAspect;

  /// <summary>
  /// Gets or sets a value indicating whether moving the shape is disallowed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ConnectionShapeLocks.NoMove))]
  public bool? NoMove
  {
    get => GetProperty(ref _NoMove, GetBackstageObject()?.NoMove);
    set => SetProperty(ref _NoMove, value);
  }
  private bool? _NoMove;

  /// <summary>
  /// Gets or sets a value indicating whether resizing the shape is disallowed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ConnectionShapeLocks.NoResize))]
  public bool? NoResize
  {
    get => GetProperty(ref _NoResize, GetBackstageObject()?.NoResize);
    set => SetProperty(ref _NoResize, value);
  }
  private bool? _NoResize;

  /// <summary>
  /// Gets or sets a value indicating whether editing the shape's points is disallowed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ConnectionShapeLocks.NoEditPoints))]
  public bool? NoEditPoints
  {
    get => GetProperty(ref _NoEditPoints, GetBackstageObject()?.NoEditPoints);
    set => SetProperty(ref _NoEditPoints, value);
  }
  private bool? _NoEditPoints;

  /// <summary>
  /// Gets or sets a value indicating whether showing adjust handles on the shape is disallowed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ConnectionShapeLocks.NoAdjustHandles))]
  public bool? NoAdjustHandles
  {
    get => GetProperty(ref _NoAdjustHandles, GetBackstageObject()?.NoAdjustHandles);
    set => SetProperty(ref _NoAdjustHandles, value);
  }
  private bool? _NoAdjustHandles;

  /// <summary>
  /// Gets or sets a value indicating whether changing the arrowheads of the connector is disallowed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ConnectionShapeLocks.NoChangeArrowheads))]
  public bool? NoChangeArrowheads
  {
    get => GetProperty(ref _NoChangeArrowheads, GetBackstageObject()?.NoChangeArrowheads);
    set => SetProperty(ref _NoChangeArrowheads, value);
  }
  private bool? _NoChangeArrowheads;

  /// <summary>
  /// Gets or sets a value indicating whether changing the shape type is disallowed.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ConnectionShapeLocks.NoChangeShapeType))]
  public bool? NoChangeShapeType
  {
    get => GetProperty(ref _NoChangeShapeType, GetBackstageObject()?.NoChangeShapeType);
    set => SetProperty(ref _NoChangeShapeType, value);
  }
  private bool? _NoChangeShapeType;

  /// <summary>
  /// Extension list for additional connector locking options.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ConnectionShapeLocks.ConnectorLockingExtensionList))]
  public ConnectorLockingExtensionList? ConnectorLockingExtensionList
  {
    get => GetProperty(ref _ConnectorLockingExtensionList, GetBackstageObject()?.ConnectorLockingExtensionList);
    set => SetProperty(ref _ConnectorLockingExtensionList, value);
  }
  private ConnectorLockingExtensionList? _ConnectorLockingExtensionList;
}
