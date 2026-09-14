namespace DocumentModel.Drawings;

/// <summary>
///   Represents locking options for a graphic frame, restricting user actions such as grouping, selection, movement, and resizing.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ExtensionList</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXD.GraphicFrameLocks))]
[DataContract]
[XmlRoot("GraphicFrameLocks", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(DMD.ChartDrawing.NonVisualGraphicFrameDrawingProperties))]
[ChildOf(typeof(DMWD.NonVisualGraphicFrameDrawingProperties))]
[ChildOf(typeof(DMWD.NonVisualGraphicFrameProperties))]
public partial class GraphicFrameLocks: ModelElement<DXD.GraphicFrameLocks>
{
  /// <summary>
  ///   Disallows grouping of the graphic frame.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GraphicFrameLocks.NoGrouping))]
  public bool? NoGrouping
  {
    get => GetProperty<bool>(ref _NoGrouping, GetBackstageObject()?.NoGrouping);
    set => SetProperty(ref _NoGrouping, value);
  }
  private bool? _NoGrouping;

  /// <summary>
  ///   Disallows selection of child shapes within the graphic frame.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GraphicFrameLocks.NoDrilldown))]
  public bool? NoDrilldown
  {
    get => GetProperty<bool>(ref _NoDrilldown, GetBackstageObject()?.NoDrilldown);
    set => SetProperty(ref _NoDrilldown, value);
  }
  private bool? _NoDrilldown;

  /// <summary>
  ///   Disallows selection of the graphic frame.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GraphicFrameLocks.NoSelection))]
  public bool? NoSelection
  {
    get => GetProperty<bool>(ref _NoSelection, GetBackstageObject()?.NoSelection);
    set => SetProperty(ref _NoSelection, value);
  }
  private bool? _NoSelection;

  /// <summary>
  ///   Disallows changing the aspect ratio of the graphic frame.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GraphicFrameLocks.NoChangeAspect))]
  public bool? NoChangeAspect
  {
    get => GetProperty<bool>(ref _NoChangeAspect, GetBackstageObject()?.NoChangeAspect);
    set => SetProperty(ref _NoChangeAspect, value);
  }
  private bool? _NoChangeAspect;

  /// <summary>
  ///   Disallows moving the graphic frame.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GraphicFrameLocks.NoMove))]
  public bool? NoMove
  {
    get => GetProperty<bool>(ref _NoMove, GetBackstageObject()?.NoMove);
    set => SetProperty(ref _NoMove, value);
  }
  private bool? _NoMove;

  /// <summary>
  ///   Disallows resizing the graphic frame.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GraphicFrameLocks.NoResize))]
  public bool? NoResize
  {
    get => GetProperty<bool>(ref _NoResize, GetBackstageObject()?.NoResize);
    set => SetProperty(ref _NoResize, value);
  }
  private bool? _NoResize;

  /// <summary>
  /// List of extensions for the graphic frame locks.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GraphicFrameLocks.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetProperty<ExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private ExtensionList? _ExtensionList;
}
