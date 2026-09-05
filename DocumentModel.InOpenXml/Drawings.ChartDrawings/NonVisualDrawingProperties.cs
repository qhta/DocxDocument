namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the NonVisualDrawingProperties Class.
/// </summary>
[OpenXmlType(typeof(DXO10DCD.NonVisualDrawingProperties))]
[DataContract]
[XmlRoot("NonVisualDrawingProperties", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class NonVisualDrawingProperties: ModelElement<DXO10DCD.NonVisualDrawingProperties>
{
  /// <summary>
  /// Specifies the unique identifier of the element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.NonVisualDrawingProperties.Id))]
  public UInt32? Id
  {
    get => _Id ??= GetValueProperty<uint>(GetBackstageElement()?.Id);
    set => UpdateField(ref _Id, value);
  }

  private UInt32? _Id;

  /// <summary>
  /// Specifies the name.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.NonVisualDrawingProperties.Name))]
  public string? Name
  {
    get => _Name ??= GetStringProperty(GetBackstageElement()?.Name);
    set => UpdateStringField(ref _Name, value);
  }

  private string? _Name;

  /// <summary>
  /// Specifies descriptive text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.NonVisualDrawingProperties.Description))]
  public string? Description
  {
    get => _Description ??= GetStringProperty(GetBackstageElement()?.Description);
    set => UpdateStringField(ref _Description, value);
  }

  private string? _Description;

  /// <summary>
  /// Specifies the hidden.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.NonVisualDrawingProperties.Hidden))]
  public bool? Hidden
  {
    get => _Hidden ??= GetValueProperty<bool>(GetBackstageElement()?.Hidden);
    set => UpdateField(ref _Hidden, value);
  }

  private bool? _Hidden;

  /// <summary>
  /// Specifies the title.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.NonVisualDrawingProperties.Title))]
  public string? Title
  {
    get => _Title ??= GetStringProperty(GetBackstageElement()?.Title);
    set => UpdateStringField(ref _Title, value);
  }

  private string? _Title;

  /// <summary>
  /// Specifies the hyperlink on click.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.NonVisualDrawingProperties.HyperlinkOnClick))]
  public HyperlinkOnClick? HyperlinkOnClick
  {
    get => GetProperty<HyperlinkOnClick>(ref _HyperlinkOnClick, GetBackstageElement()?.HyperlinkOnClick);
    set => UpdateField(ref _HyperlinkOnClick, value);
  }

  private HyperlinkOnClick? _HyperlinkOnClick;

  /// <summary>
  /// Specifies the hyperlink on hover.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.NonVisualDrawingProperties.HyperlinkOnHover))]
  public HyperlinkOnHover? HyperlinkOnHover
  {
    get => GetProperty<HyperlinkOnHover>(ref _HyperlinkOnHover, GetBackstageElement()?.HyperlinkOnHover);
    set => UpdateField(ref _HyperlinkOnHover, value);
  }

  private HyperlinkOnHover? _HyperlinkOnHover;

  /// <summary>
  /// Specifies the non visual drawing properties extension list.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.NonVisualDrawingProperties.NonVisualDrawingPropertiesExtensionList))]
  public NonVisualDrawingPropertiesExtensionList? NonVisualDrawingPropertiesExtensionList
  {
    get => GetProperty<NonVisualDrawingPropertiesExtensionList>(ref _NonVisualDrawingPropertiesExtensionList, GetBackstageElement()
        ?.NonVisualDrawingPropertiesExtensionList);
    set => UpdateField(ref _NonVisualDrawingPropertiesExtensionList, value);
  }

  private NonVisualDrawingPropertiesExtensionList? _NonVisualDrawingPropertiesExtensionList;
}