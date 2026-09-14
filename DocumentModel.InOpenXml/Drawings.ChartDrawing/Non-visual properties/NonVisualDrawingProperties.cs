namespace DocumentModel.Drawings.ChartDrawing;

/// <summary>
/// Describes non-visual properties for a drawing element in chart drawings, including identifiers, names, descriptions, visibility, hyperlinks, and extension data.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.HyperlinkOnClick</description></item>
/// <item><description>DocumentModel.Drawings.HyperlinkOnHover</description></item>
/// <item><description>DocumentModel.Drawings.NonVisualDrawingPropertiesExtensionList</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDCD.NonVisualDrawingProperties))]
[DataContract]
[XmlRoot("NonVisualDrawingProperties", Namespace = "DocumentModel.Drawings.ChartDrawing")]
[ChildOf(typeof(NonVisualConnectorShapeDrawingProperties))]
[ChildOf(typeof(NonVisualGraphicFrameProperties))]
[ChildOf(typeof(NonVisualGroupShapeProperties))]
[ChildOf(typeof(NonVisualPictureProperties))]
[ChildOf(typeof(NonVisualShapeProperties))]
public partial class NonVisualDrawingProperties: ModelElement<DXDCD.NonVisualDrawingProperties>
{
  /// <summary>
  /// Unique identifier assigned by the application to the drawing element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.NonVisualDrawingProperties.Id))]
  public UInt32? Id
  {
    get => GetProperty<uint>(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private UInt32? _Id;

  /// <summary>
  /// Name of the drawing element, compatible with the Office object model.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.NonVisualDrawingProperties.Name))]
  public string? Name
  {
    get => GetProperty(ref _Name, GetBackstageObject()?.Name);
    set => SetProperty(ref _Name, value);
  }
  private string? _Name;

  /// <summary>
  /// Textual description of the drawing element for accessibility or documentation.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.NonVisualDrawingProperties.Description))]
  public string? Description
  {
    get => GetProperty(ref _Description, GetBackstageObject()?.Description);
    set => SetProperty(ref _Description, value);
  }
  private string? _Description;

  /// <summary>
  /// Indicates whether the drawing element is hidden from view.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.NonVisualDrawingProperties.Hidden))]
  public bool? Hidden
  {
    get => GetProperty<bool>(ref _Hidden, GetBackstageObject()?.Hidden);
    set => SetProperty(ref _Hidden, value);
  }
  private bool? _Hidden;

  /// <summary>
  /// Title of the drawing element, used for display or accessibility.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.NonVisualDrawingProperties.Title))]
  public string? Title
  {
    get => GetProperty(ref _Title, GetBackstageObject()?.Title);
    set => SetProperty(ref _Title, value);
  }
  private string? _Title;

  /// <summary>
  /// Hyperlink information for click or selection actions on the drawing element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.NonVisualDrawingProperties.HyperlinkOnClick))]
  public HyperlinkOnClick? HyperlinkOnClick
  {
    get => GetProperty<HyperlinkOnClick>(ref _HyperlinkOnClick, GetBackstageObject()?.HyperlinkOnClick);
    set => SetProperty(ref _HyperlinkOnClick, value);
  }
  private HyperlinkOnClick? _HyperlinkOnClick;

  /// <summary>
  /// Hyperlink information for mouse hover actions on the drawing element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.NonVisualDrawingProperties.HyperlinkOnHover))]
  public HyperlinkOnHover? HyperlinkOnHover
  {
    get => GetProperty<HyperlinkOnHover>(ref _HyperlinkOnHover, GetBackstageObject()?.HyperlinkOnHover);
    set => SetProperty(ref _HyperlinkOnHover, value);
  }
  private HyperlinkOnHover? _HyperlinkOnHover;

  /// <summary>
  /// Extension list for future or custom non-visual drawing properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.NonVisualDrawingProperties.NonVisualDrawingPropertiesExtensionList))]
  public NonVisualDrawingPropertiesExtensionList? NonVisualDrawingPropertiesExtensionList
  {
    get => GetProperty<NonVisualDrawingPropertiesExtensionList>(ref _NonVisualDrawingPropertiesExtensionList, GetBackstageObject()
        ?.NonVisualDrawingPropertiesExtensionList);
    set => SetProperty(ref _NonVisualDrawingPropertiesExtensionList, value);
  }
  private NonVisualDrawingPropertiesExtensionList? _NonVisualDrawingPropertiesExtensionList;
}
