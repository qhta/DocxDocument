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
  [OpenXmlProperty("Id")]
  public UInt32? Id
  {
    get => GetProperty(ref _Id, GetBackstageObject(), "Id");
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
    get => GetProperty(ref _Name, GetBackstageObject(), "Name");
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
    get => GetProperty(ref _Description, GetBackstageObject(), "Description");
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
    get => GetProperty(ref _Hidden, GetBackstageObject(), "Hidden");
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
    get => GetProperty(ref _Title, GetBackstageObject(), "Title");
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
    get => GetProperty(ref _HyperlinkOnClick, GetBackstageObject(), "HyperlinkOnClick");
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
    get => GetProperty(ref _HyperlinkOnHover, GetBackstageObject(), "HyperlinkOnHover");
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
    get => GetProperty(ref _NonVisualDrawingPropertiesExtensionList, GetBackstageObject(), "NonVisualDrawingPropertiesExtensionList");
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
public class NonVisualDrawingProperties : NonVisualDrawingProperties<DXD.NonVisualDrawingProperties>
{
}
