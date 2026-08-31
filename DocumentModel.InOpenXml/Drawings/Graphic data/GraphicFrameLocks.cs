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
    get => _NoGrouping ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.NoGrouping);
    set => UpdateField(ref _NoGrouping, value, nameof(NoGrouping));
  }

  private bool? _NoGrouping;

  /// <summary>
  ///   Disallows selection of child shapes within the graphic frame.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GraphicFrameLocks.NoDrilldown))]
  public bool? NoDrilldown
  {
    get => _NoDrilldown ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.NoDrilldown);
    set => UpdateField(ref _NoDrilldown, value, nameof(NoDrilldown));
  }

  private bool? _NoDrilldown;

  /// <summary>
  ///   Disallows selection of the graphic frame.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GraphicFrameLocks.NoSelection))]
  public bool? NoSelection
  {
    get => _NoSelection ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.NoSelection);
    set => UpdateField(ref _NoSelection, value, nameof(NoSelection));
  }

  private bool? _NoSelection;

  /// <summary>
  ///   Disallows changing the aspect ratio of the graphic frame.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GraphicFrameLocks.NoChangeAspect))]
  public bool? NoChangeAspect
  {
    get => _NoChangeAspect ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.NoChangeAspect);
    set => UpdateField(ref _NoChangeAspect, value, nameof(NoChangeAspect));
  }

  private bool? _NoChangeAspect;

  /// <summary>
  ///   Disallows moving the graphic frame.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GraphicFrameLocks.NoMove))]
  public bool? NoMove
  {
    get => _NoMove ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.NoMove);
    set => UpdateField(ref _NoMove, value, nameof(NoMove));
  }

  private bool? _NoMove;

  /// <summary>
  ///   Disallows resizing the graphic frame.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GraphicFrameLocks.NoResize))]
  public bool? NoResize
  {
    get => _NoResize ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.NoResize);
    set => UpdateField(ref _NoResize, value, nameof(NoResize));
  }

  private bool? _NoResize;

  /// <summary>
  /// List of extensions for the graphic frame locks.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.GraphicFrameLocks.ExtensionList))]
  public ExtensionList? ExtensionList
  {
    get => _ExtensionList ??= (ExtensionList?)GetProperty<ExtensionList?>(GetBackstageElement()?.ExtensionList);
    set => UpdateField(ref _ExtensionList, value, nameof(ExtensionList));
  }

  private ExtensionList? _ExtensionList;
}