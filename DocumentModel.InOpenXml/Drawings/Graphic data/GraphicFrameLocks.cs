namespace DocumentModel.Drawings;

/// <summary>
///   Represents locking options for a graphic frame, restricting user actions such as grouping, selection, movement, and resizing.
/// </summary>
[OpenXmlType(typeof(DXD.GraphicFrameLocks))]
[DataContract]
[XmlRoot("GraphicFrameLocks", Namespace = "DocumentModel.Drawings")]
public partial class GraphicFrameLocks: ModelElement<DXD.GraphicFrameLocks>, IExtendableElement
{
  /// <summary>
  ///   Disallows grouping of the graphic frame.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GraphicFrameLocks.NoGrouping))]
  public bool? NoGrouping
  {
    get => GetValueProperty<bool>(ref _NoGrouping, GetBackstageElement()?.NoGrouping);
    set => UpdateField(ref _NoGrouping, value);
  }

  private bool? _NoGrouping;

  /// <summary>
  ///   Disallows selection of child shapes within the graphic frame.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GraphicFrameLocks.NoDrilldown))]
  public bool? NoDrilldown
  {
    get => GetValueProperty<bool>(ref _NoDrilldown, GetBackstageElement()?.NoDrilldown);
    set => UpdateField(ref _NoDrilldown, value);
  }

  private bool? _NoDrilldown;

  /// <summary>
  ///   Disallows selection of the graphic frame.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GraphicFrameLocks.NoSelection))]
  public bool? NoSelection
  {
    get => GetValueProperty<bool>(ref _NoSelection, GetBackstageElement()?.NoSelection);
    set => UpdateField(ref _NoSelection, value);
  }

  private bool? _NoSelection;

  /// <summary>
  ///   Disallows changing the aspect ratio of the graphic frame.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GraphicFrameLocks.NoChangeAspect))]
  public bool? NoChangeAspect
  {
    get => GetValueProperty<bool>(ref _NoChangeAspect, GetBackstageElement()?.NoChangeAspect);
    set => UpdateField(ref _NoChangeAspect, value);
  }

  private bool? _NoChangeAspect;

  /// <summary>
  ///   Disallows moving the graphic frame.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GraphicFrameLocks.NoMove))]
  public bool? NoMove
  {
    get => GetValueProperty<bool>(ref _NoMove, GetBackstageElement()?.NoMove);
    set => UpdateField(ref _NoMove, value);
  }

  private bool? _NoMove;

  /// <summary>
  ///   Disallows resizing the graphic frame.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GraphicFrameLocks.NoResize))]
  public bool? NoResize
  {
    get => GetValueProperty<bool>(ref _NoResize, GetBackstageElement()?.NoResize);
    set => UpdateField(ref _NoResize, value);
  }

  private bool? _NoResize;

  /// <summary>
  /// List of extensions for the graphic frame locks.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GraphicFrameLocks.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => GetProperty<ExtensionList>(ref _ExtensionList, GetBackstageElement()?.ExtensionList);
    set => UpdateField(ref _ExtensionList, value);
  }

  private ExtensionList? _ExtensionList;
}