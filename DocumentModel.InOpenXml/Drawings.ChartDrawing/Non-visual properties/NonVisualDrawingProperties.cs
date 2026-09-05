namespace DocumentModel.Drawings.ChartDrawing;

/// <summary>
/// Describes non-visual properties for a drawing element in chart drawings, including identifiers, names, descriptions, visibility, hyperlinks, and extension data.
/// </summary>
[OpenXmlType(typeof(DXDCD.NonVisualDrawingProperties))]
[DataContract]
[XmlRoot("NonVisualDrawingProperties", Namespace = "DocumentModel.Drawings.ChartDrawing")]
public partial class NonVisualDrawingProperties: ModelElement<DXDCD.NonVisualDrawingProperties>
{
  /// <summary>
  /// Unique identifier assigned by the application to the drawing element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.NonVisualDrawingProperties.Id))]
  public UInt32? Id
  {
    get => GetValueProperty<uint>(ref _Id, GetBackstageElement()?.Id);
    set => UpdateField(ref _Id, value);
  }

  private UInt32? _Id;

  /// <summary>
  /// Name of the drawing element, compatible with the Office object model.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.NonVisualDrawingProperties.Name))]
  public string? Name
  {
    get => GetStringProperty(ref _Name, GetBackstageElement()?.Name);
    set => UpdateStringField(ref _Name, value);
  }

  private string? _Name;

  /// <summary>
  /// Textual description of the drawing element for accessibility or documentation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.NonVisualDrawingProperties.Description))]
  public string? Description
  {
    get => GetStringProperty(ref _Description, GetBackstageElement()?.Description);
    set => UpdateStringField(ref _Description, value);
  }

  private string? _Description;

  /// <summary>
  /// Indicates whether the drawing element is hidden from view.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.NonVisualDrawingProperties.Hidden))]
  public bool? Hidden
  {
    get => GetValueProperty<bool>(ref _Hidden, GetBackstageElement()?.Hidden);
    set => UpdateField(ref _Hidden, value);
  }

  private bool? _Hidden;

  /// <summary>
  /// Title of the drawing element, used for display or accessibility.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.NonVisualDrawingProperties.Title))]
  public string? Title
  {
    get => GetStringProperty(ref _Title, GetBackstageElement()?.Title);
    set => UpdateStringField(ref _Title, value);
  }

  private string? _Title;

  /// <summary>
  /// Hyperlink information for click or selection actions on the drawing element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.NonVisualDrawingProperties.HyperlinkOnClick))]
  public HyperlinkOnClick? HyperlinkOnClick
  {
    get => GetProperty<HyperlinkOnClick>(ref _HyperlinkOnClick, GetBackstageElement()?.HyperlinkOnClick);
    set => UpdateField(ref _HyperlinkOnClick, value);
  }

  private HyperlinkOnClick? _HyperlinkOnClick;

  /// <summary>
  /// Hyperlink information for mouse hover actions on the drawing element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.NonVisualDrawingProperties.HyperlinkOnHover))]
  public HyperlinkOnHover? HyperlinkOnHover
  {
    get => GetProperty<HyperlinkOnHover>(ref _HyperlinkOnHover, GetBackstageElement()?.HyperlinkOnHover);
    set => UpdateField(ref _HyperlinkOnHover, value);
  }

  private HyperlinkOnHover? _HyperlinkOnHover;

  /// <summary>
  /// Extension list for future or custom non-visual drawing properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.NonVisualDrawingProperties.NonVisualDrawingPropertiesExtensionList))]
  public NonVisualDrawingPropertiesExtensionList? NonVisualDrawingPropertiesExtensionList
  {
    get => GetProperty<NonVisualDrawingPropertiesExtensionList>(ref _NonVisualDrawingPropertiesExtensionList, GetBackstageElement()
        ?.NonVisualDrawingPropertiesExtensionList);
    set => UpdateField(ref _NonVisualDrawingPropertiesExtensionList, value);
  }

  private NonVisualDrawingPropertiesExtensionList? _NonVisualDrawingPropertiesExtensionList;
}