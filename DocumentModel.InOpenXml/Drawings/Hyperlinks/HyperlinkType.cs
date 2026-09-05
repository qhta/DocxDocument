namespace DocumentModel.Drawings;

/// <summary>
///   Represents a hyperlink in a DrawingML object, including relationship information, navigation behavior, tooltip, and optional sound or extension data.
///   Enables linking shapes, images, or other drawing elements to external or internal targets with advanced navigation and interaction options.
/// </summary>
[OpenXmlType(typeof(DXD.HyperlinkType))]
[DataContract]
[XmlRoot("HyperlinkType", Namespace = "DocumentModel.Drawings")]
public partial class HyperlinkType: ModelElement<DXD.HyperlinkType>, IExtendableHyperlinkElement
{
  /// <summary>
  ///   Relationship identifier used to resolve the target URI for the hyperlink.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.HyperlinkType.Id))]
  public string? Id
  {
    get => GetStringProperty(ref _Id, GetBackstageElement()?.Id);
    set => UpdateStringField(ref _Id, value);
  }

  private string? _Id;

  /// <summary>
  ///   Stores the URL if it is invalid and a relationship cannot be created; <c>r:id</c> will point to a NULL relationship.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.HyperlinkType.InvalidUrl))]
  public string? InvalidUrl
  {
    get => GetStringProperty(ref _InvalidUrl, GetBackstageElement()?.InvalidUrl);
    set => UpdateStringField(ref _InvalidUrl, value);
  }

  private string? _InvalidUrl;

  /// <summary>
  ///   Action to take when the hyperlink is activated; may require <c>r:id</c> to specify an action target (e.g., run a macro or script).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.HyperlinkType.Action))]
  public string? Action
  {
    get => GetStringProperty(ref _Action, GetBackstageElement()?.Action);
    set => UpdateStringField(ref _Action, value);
  }

  private string? _Action;

  /// <summary>
  ///   Target frame or window for navigating to the hyperlink URI (e.g., <c>_blank</c>, <c>_self</c>).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.HyperlinkType.TargetFrame))]
  public string? TargetFrame
  {
    get => GetStringProperty(ref _TargetFrame, GetBackstageElement()?.TargetFrame);
    set => UpdateStringField(ref _TargetFrame, value);
  }

  private string? _TargetFrame;

  /// <summary>
  ///   Tooltip text to display when hovering over the hyperlink.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.HyperlinkType.Tooltip))]
  public string? Tooltip
  {
    get => GetStringProperty(ref _Tooltip, GetBackstageElement()?.Tooltip);
    set => UpdateStringField(ref _Tooltip, value);
  }

  private string? _Tooltip;

  /// <summary>
  ///   Indicates whether to add this hyperlink's URI to the navigation history.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.HyperlinkType.History))]
  public bool? History
  {
    get => GetValueProperty<bool>(ref _History, GetBackstageElement()?.History);
    set => UpdateField(ref _History, value);
  }

  private bool? _History;

  /// <summary>
  ///   Indicates whether to highlight the hyperlink when the associated shape is clicked.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.HyperlinkType.HighlightClick))]
  public bool? HighlightClick
  {
    get => GetValueProperty<bool>(ref _HighlightClick, GetBackstageElement()?.HighlightClick);
    set => UpdateField(ref _HighlightClick, value);
  }

  private bool? _HighlightClick;

  /// <summary>
  ///   Indicates whether to stop any previous sound when the hyperlink is clicked.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.HyperlinkType.EndSound))]
  public bool? EndSound
  {
    get => GetValueProperty<bool>(ref _EndSound, GetBackstageElement()?.EndSound);
    set => UpdateField(ref _EndSound, value);
  }

  private bool? _EndSound;

  /// <summary>
  ///   Embedded sound to play when the hyperlink is activated.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.HyperlinkType.HyperlinkSound))]
  public EmbeddedWavAudioFileType? HyperlinkSound
  {
    get => GetProperty<EmbeddedWavAudioFileType>(ref _HyperlinkSound, GetBackstageElement()?.HyperlinkSound);
    set => UpdateField(ref _HyperlinkSound, value);
  }

  private EmbeddedWavAudioFileType? _HyperlinkSound;

  /// <summary>
  ///   List of extension elements for the hyperlink, supporting extensibility and application-specific hyperlink data.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.HyperlinkType.HyperlinkExtensionList))]
  public HyperlinkExtensionList? HyperlinkExtensionList
  {
    get => GetProperty<HyperlinkExtensionList>(ref _HyperlinkExtensionList, GetBackstageElement()?.HyperlinkExtensionList);
    set => UpdateField(ref _HyperlinkExtensionList, value);
  }

  private HyperlinkExtensionList? _HyperlinkExtensionList;
}