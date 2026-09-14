namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the NonVisualDrawingProperties Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.HyperlinkOnClick</description></item>
/// <item><description>DocumentModel.Drawings.HyperlinkOnHover</description></item>
/// <item><description>DocumentModel.Drawings.NonVisualDrawingPropertiesExtensionList</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO10DCD.NonVisualDrawingProperties))]
[DataContract]
[XmlRoot("NonVisualDrawingProperties", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(NonVisualContentPartProperties))]
public partial class NonVisualDrawingProperties: ModelElement<DXO10DCD.NonVisualDrawingProperties>
{
  /// <summary>
  /// Specifies the unique identifier of the element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.NonVisualDrawingProperties.Id))]
  public UInt32? Id
  {
    get => GetProperty<uint>(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private UInt32? _Id;

  /// <summary>
  /// Specifies the name.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.NonVisualDrawingProperties.Name))]
  public string? Name
  {
    get => GetProperty(ref _Name, GetBackstageObject()?.Name);
    set => SetProperty(ref _Name, value);
  }
  private string? _Name;

  /// <summary>
  /// Specifies descriptive text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.NonVisualDrawingProperties.Description))]
  public string? Description
  {
    get => GetProperty(ref _Description, GetBackstageObject()?.Description);
    set => SetProperty(ref _Description, value);
  }
  private string? _Description;

  /// <summary>
  /// Specifies the hidden.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.NonVisualDrawingProperties.Hidden))]
  public bool? Hidden
  {
    get => GetProperty<bool>(ref _Hidden, GetBackstageObject()?.Hidden);
    set => SetProperty(ref _Hidden, value);
  }
  private bool? _Hidden;

  /// <summary>
  /// Specifies the title.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.NonVisualDrawingProperties.Title))]
  public string? Title
  {
    get => GetProperty(ref _Title, GetBackstageObject()?.Title);
    set => SetProperty(ref _Title, value);
  }
  private string? _Title;

  /// <summary>
  /// Specifies the hyperlink on click.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.NonVisualDrawingProperties.HyperlinkOnClick))]
  public HyperlinkOnClick? HyperlinkOnClick
  {
    get => GetProperty<HyperlinkOnClick>(ref _HyperlinkOnClick, GetBackstageObject()?.HyperlinkOnClick);
    set => SetProperty(ref _HyperlinkOnClick, value);
  }
  private HyperlinkOnClick? _HyperlinkOnClick;

  /// <summary>
  /// Specifies the hyperlink on hover.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.NonVisualDrawingProperties.HyperlinkOnHover))]
  public HyperlinkOnHover? HyperlinkOnHover
  {
    get => GetProperty<HyperlinkOnHover>(ref _HyperlinkOnHover, GetBackstageObject()?.HyperlinkOnHover);
    set => SetProperty(ref _HyperlinkOnHover, value);
  }
  private HyperlinkOnHover? _HyperlinkOnHover;

  /// <summary>
  /// Specifies the non visual drawing properties extension list.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.NonVisualDrawingProperties.NonVisualDrawingPropertiesExtensionList))]
  public NonVisualDrawingPropertiesExtensionList? NonVisualDrawingPropertiesExtensionList
  {
    get => GetProperty<NonVisualDrawingPropertiesExtensionList>(ref _NonVisualDrawingPropertiesExtensionList, GetBackstageObject()
        ?.NonVisualDrawingPropertiesExtensionList);
    set => SetProperty(ref _NonVisualDrawingPropertiesExtensionList, value);
  }
  private NonVisualDrawingPropertiesExtensionList? _NonVisualDrawingPropertiesExtensionList;
}
