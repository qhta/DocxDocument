namespace DocumentModel.Drawings;
/// <summary>
///   Defines the NonVisualDrawingProperties Class.
/// </summary>
public partial class NonVisualDrawingProperties<T> : ModelElement<T> where T : DX.OpenXmlElement
{
  /// <summary>
  ///   Application defined unique identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty("Id")]
  public UInt32? Id
  {
    get => GetProperty(ref _Id, GetBackstageElement(), "Id");
    set => SetProperty(ref _Id, value);
  }
  private UInt32? _Id;

  /// <summary>
  ///   Name compatible with Object Model (non-unique).
  /// </summary>
  [DataMember]
  [OpenXmlProperty("Name")]
  public string? Name
  {
    get => GetProperty(ref _Name, GetBackstageElement(), "Name");
    set => SetProperty(ref _Name, value);
  }
  private string? _Name;

  /// <summary>
  ///   Description of the drawing element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty("Description")]
  public string? Description
  {
    get => GetProperty(ref _Description, GetBackstageElement(), "Description");
    set => SetProperty(ref _Description, value);
  }
  private string? _Description;

  /// <summary>
  ///   Flag determining to show or hide this element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty("Hidden")]
  public bool? Hidden
  {
    get => GetProperty(ref _Hidden, GetBackstageElement(), "Hidden");
    set => SetProperty(ref _Hidden, value);
  }
  private bool? _Hidden;

  /// <summary>
  ///   Title
  /// </summary>
  [DataMember]
  [OpenXmlProperty("Title")]
  public string? Title
  {
    get => GetProperty(ref _Title, GetBackstageElement(), "Title");
    set => SetProperty(ref _Title, value);
  }
  private string? _Title;

  /// <summary>
  ///   IHyperlink associated with clicking or selecting the element..
  /// </summary>
  [DataMember]
  [OpenXmlProperty("HyperlinkOnClick")]
  public HyperlinkOnClick? HyperlinkOnClick
  {
    get => GetProperty(ref _HyperlinkOnClick, GetBackstageElement(), "HyperlinkOnClick");
    set => SetProperty(ref _HyperlinkOnClick, value);
  }
  private HyperlinkOnClick? _HyperlinkOnClick;

  /// <summary>
  ///   IHyperlink associated with hovering over the element..
  /// </summary>
  [DataMember]
  [OpenXmlProperty("HyperlinkOnHover")]
  public HyperlinkOnHover? HyperlinkOnHover
  {
    get => GetProperty(ref _HyperlinkOnHover, GetBackstageElement(), "HyperlinkOnHover");
    set => SetProperty(ref _HyperlinkOnHover, value);
  }
  private HyperlinkOnHover? _HyperlinkOnHover;

  /// <summary>
  ///   Future extension.
  /// </summary>
  [DataMember]
  [OpenXmlProperty("NonVisualDrawingPropertiesExtensionList")]
  public NonVisualDrawingPropertiesExtensionList? NonVisualDrawingPropertiesExtensionList
  {
    get => GetProperty(ref _NonVisualDrawingPropertiesExtensionList, GetBackstageElement(), "NonVisualDrawingPropertiesExtensionList");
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
public class NonVisualDrawingProperties : NonVisualDrawingProperties<DXD.NonVisualDrawingProperties>
{
}