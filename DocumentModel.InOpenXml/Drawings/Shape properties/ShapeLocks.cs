namespace DocumentModel.Drawings;

/// <summary>
///   Represents locking options for a shape, restricting user actions such as grouping, selection, rotation, resizing, and editing.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ExtensionList</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.ShapeLocks))]
[DataContract]
[XmlRoot("ShapeLocks", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(DMD.ChartDrawing.NonVisualShapeDrawingProperties))]
[ChildOf(typeof(NonVisualDrawingShapeProperties<>))]
[ChildOf(typeof(DMDO.NonVisualDrawingShapeProperties))]
[ChildOf(typeof(DMWD.NonVisualDrawingShapeProperties))]
public partial class ShapeLocks: ModelElement<DXD.ShapeLocks>
{
  /// <summary>
  ///   Disallows grouping of the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ShapeLocks.NoGrouping))]
  public bool? NoGrouping
  {
    get => GetProperty<bool>(ref _NoGrouping, GetBackstageObject()?.NoGrouping);
    set => SetProperty(ref _NoGrouping, value);
  }
  private bool? _NoGrouping;

  /// <summary>
  ///   Disallows selection of the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ShapeLocks.NoSelection))]
  public bool? NoSelection
  {
    get => GetProperty<bool>(ref _NoSelection, GetBackstageObject()?.NoSelection);
    set => SetProperty(ref _NoSelection, value);
  }
  private bool? _NoSelection;

  /// <summary>
  ///   Disallows rotation of the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ShapeLocks.NoRotation))]
  public bool? NoRotation
  {
    get => GetProperty<bool>(ref _NoRotation, GetBackstageObject()?.NoRotation);
    set => SetProperty(ref _NoRotation, value);
  }
  private bool? _NoRotation;

  /// <summary>
  ///   Disallows changing the aspect ratio of the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ShapeLocks.NoChangeAspect))]
  public bool? NoChangeAspect
  {
    get => GetProperty<bool>(ref _NoChangeAspect, GetBackstageObject()?.NoChangeAspect);
    set => SetProperty(ref _NoChangeAspect, value);
  }
  private bool? _NoChangeAspect;

  /// <summary>
  ///   Disallows moving the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ShapeLocks.NoMove))]
  public bool? NoMove
  {
    get => GetProperty<bool>(ref _NoMove, GetBackstageObject()?.NoMove);
    set => SetProperty(ref _NoMove, value);
  }
  private bool? _NoMove;

  /// <summary>
  ///   Disallows resizing the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ShapeLocks.NoResize))]
  public bool? NoResize
  {
    get => GetProperty<bool>(ref _NoResize, GetBackstageObject()?.NoResize);
    set => SetProperty(ref _NoResize, value);
  }
  private bool? _NoResize;

  /// <summary>
  ///   Disallows editing the points of the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ShapeLocks.NoEditPoints))]
  public bool? NoEditPoints
  {
    get => GetProperty<bool>(ref _NoEditPoints, GetBackstageObject()?.NoEditPoints);
    set => SetProperty(ref _NoEditPoints, value);
  }
  private bool? _NoEditPoints;

  /// <summary>
  ///   Disallows showing adjustment handles on the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ShapeLocks.NoAdjustHandles))]
  public bool? NoAdjustHandles
  {
    get => GetProperty<bool>(ref _NoAdjustHandles, GetBackstageObject()?.NoAdjustHandles);
    set => SetProperty(ref _NoAdjustHandles, value);
  }
  private bool? _NoAdjustHandles;

  /// <summary>
  ///   Disallows changing arrowheads on the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ShapeLocks.NoChangeArrowheads))]
  public bool? NoChangeArrowheads
  {
    get => GetProperty<bool>(ref _NoChangeArrowheads, GetBackstageObject()?.NoChangeArrowheads);
    set => SetProperty(ref _NoChangeArrowheads, value);
  }
  private bool? _NoChangeArrowheads;

  /// <summary>
  ///   Disallows changing the shape type.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ShapeLocks.NoChangeShapeType))]
  public bool? NoChangeShapeType
  {
    get => GetProperty<bool>(ref _NoChangeShapeType, GetBackstageObject()?.NoChangeShapeType);
    set => SetProperty(ref _NoChangeShapeType, value);
  }
  private bool? _NoChangeShapeType;

  /// <summary>
  ///   Disallows editing the shape's text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ShapeLocks.NoTextEdit))]
  public bool? NoTextEdit
  {
    get => GetProperty<bool>(ref _NoTextEdit, GetBackstageObject()?.NoTextEdit);
    set => SetProperty(ref _NoTextEdit, value);
  }
  private bool? _NoTextEdit;

  /// <summary>
  /// List of extension elements.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.ShapeLocks.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetProperty<ExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}
