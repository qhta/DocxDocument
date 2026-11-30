namespace DocumentModel.WebExtensions.UI;
/// <summary>
///   Defines the WebExtensionTaskPane Class.
/// </summary>
[DataContract]
[XmlRoot("WebExtensionTaskPane", Namespace = "DocumentModel.WebExtensions.UI")]
public partial class WebExtensionTaskPane : ModelElement
{
  /// <summary>
  ///   dockstate
  /// </summary>
  public string? DockState
  {
    get => GetProperty(ref _DockState);
    set => SetProperty(ref _DockState, value);
  }
  private string? _DockState;
  /// <summary>
  ///   visibility
  /// </summary>
  public bool? Visibility
  {
    get => GetProperty(ref _Visibility);
    set => SetProperty(ref _Visibility, value);
  }
  private bool? _Visibility;
  /// <summary>
  ///   width
  /// </summary>
  public Double? Width
  {
    get => GetProperty(ref _Width);
    set => SetProperty(ref _Width, value);
  }
  private Double? _Width;
  /// <summary>
  ///   row
  /// </summary>
  public UInt32? Row
  {
    get => GetProperty(ref _Row);
    set => SetProperty(ref _Row, value);
  }
  private UInt32? _Row;
  /// <summary>
  ///   locked
  /// </summary>
  public bool? Locked
  {
    get => GetProperty(ref _Locked);
    set => SetProperty(ref _Locked, value);
  }
  private bool? _Locked;
  /// <summary>
  ///   WebExtensionPartReference.
  /// </summary>
  public WebExtensionPartReference? WebExtensionPartReference
  {
    get => GetProperty(ref _WebExtensionPartReference);
    set => SetProperty(ref _WebExtensionPartReference, value);
  }
  private WebExtensionPartReference? _WebExtensionPartReference;
  /// <summary>
  ///   OfficeArtExtensionList.
  /// </summary>
  public DMD.OfficeArtExtensionList? OfficeArtExtensionList { [DebuggerStepThrough] get; [DebuggerStepThrough] set; }
}