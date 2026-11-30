namespace DocumentModel.Drawings;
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
[ChildOf(typeof(NonVisualGraphicFrameProperties))]
public partial class NonVisualDrawingProperties<T> : ModelElement<T> where T : DX.OpenXmlElement
{
  /// <summary>
  ///   Application defined unique identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.NonVisualDrawingProperties.Id))]
  public UInt32? Id
  {
    get => GetProperty(ref _Id);
    set => SetProperty(ref _Id, value);
  }
  private UInt32? _Id;

  /// <summary>
  ///   Name compatible with Object Model (non-unique).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.NonVisualDrawingProperties.Name))]
  public string? Name
  {
    get => GetProperty(ref _Name);
    set => SetProperty(ref _Name, value);
  }
  private string? _Name;

  /// <summary>
  ///   Description of the drawing element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.NonVisualDrawingProperties.Description))]
  public string? Description
  {
    get => GetProperty(ref _Description);
    set => SetProperty(ref _Description, value);
  }
  private string? _Description;

  /// <summary>
  ///   Flag determining to show or hide this element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.NonVisualDrawingProperties.Hidden))]
  public bool? Hidden
  {
    get => GetProperty(ref _Hidden);
    set => SetProperty(ref _Hidden, value);
  }
  private bool? _Hidden;

  /// <summary>
  ///   Title
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.NonVisualDrawingProperties.Title))]
  public string? Title
  {
    get => GetProperty(ref _Title);
    set => SetProperty(ref _Title, value);
  }
  private string? _Title;

  /// <summary>
  ///   IHyperlink associated with clicking or selecting the element..
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.NonVisualDrawingProperties.HyperlinkOnClick))]
  public HyperlinkOnClick? HyperlinkOnClick
  {
    get => GetProperty(ref _HyperlinkOnClick);
    set => SetProperty(ref _HyperlinkOnClick, value);
  }
  private HyperlinkOnClick? _HyperlinkOnClick;

  /// <summary>
  ///   IHyperlink associated with hovering over the element..
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.NonVisualDrawingProperties.HyperlinkOnHover))]
  public HyperlinkOnHover? HyperlinkOnHover
  {
    get => GetProperty(ref _HyperlinkOnHover);
    set => SetProperty(ref _HyperlinkOnHover, value);
  }
  private HyperlinkOnHover? _HyperlinkOnHover;

  /// <summary>
  ///   Future extension.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.NonVisualDrawingProperties.NonVisualDrawingPropertiesExtensionList))]
  public NonVisualDrawingPropertiesExtensionList? NonVisualDrawingPropertiesExtensionList
  {
    get => GetProperty(ref _NonVisualDrawingPropertiesExtensionList);
    set => SetProperty(ref _NonVisualDrawingPropertiesExtensionList, value);
  }
  private NonVisualDrawingPropertiesExtensionList? _NonVisualDrawingPropertiesExtensionList;
}

/// <summary>
/// Specific DXD.NonVisualDrawingProperties mapping type
/// </summary>
[OpenXmlType(typeof(DXD.NonVisualDrawingProperties))]
[DataContract]
[XmlRoot("NonVisualDrawingProperties", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(NonVisualGraphicFrameProperties))]
public partial class NonVisualDrawingProperties : NonVisualDrawingProperties<DXD.NonVisualDrawingProperties>
{
}
