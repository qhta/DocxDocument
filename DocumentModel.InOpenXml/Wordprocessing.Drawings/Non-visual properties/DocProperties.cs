namespace DocumentModel.Wordprocessing.Drawings;


/// <summary>
/// Specifies non-visual object properties for the parent DrawingML object. These properties are specified as child elements of this element.
/// </summary>
[OpenXmlType(typeof(DXDW.DocProperties))]
[DataContract]
[XmlRoot("DocProperties", Namespace = "DocumentModel.Wordprocessing.Drawings")]
public partial class
  DocProperties : ModelElement<
  DXDW.DocProperties> //, IExtendableElement
{
  /// <summary>
  /// Application defined unique identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDW.DocProperties.Id))]
  public uint? Id
  {
    get => GetProperty(ref _Id, GetBackstageElement()?.Id);
    set => UpdateField(ref _Id, value);
  }
  private uint? _Id;

  /// <summary>
  /// Name compatible with Object Model (non-unique).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDW.DocProperties.Name))]
  public string? Name
  {
    get => GetProperty(ref _Name, GetBackstageElement()?.Name);
    set => UpdateField(ref _Name, value);
  }
  private string? _Name;

  /// <summary>
  /// Description of the drawing element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDW.DocProperties.Description))]
  public string? Description
  {
    get => GetProperty(ref _Description, GetBackstageElement()?.Description);
    set => UpdateField(ref _Description, value);
  }
  private string? _Description;

  /// <summary>
  /// Flag determining to show or hide this element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDW.DocProperties.Hidden))]
  public bool? Hidden
  {
    get => GetProperty(ref _Hidden, GetBackstageElement()?.Hidden);
    set => UpdateField(ref _Hidden, value);
  }
  private bool? _Hidden;

  /// <summary>
  /// Title
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDW.DocProperties.Title))]
  public string? Title
  {
    get => GetProperty(ref _Title, GetBackstageElement()?.Title);
    set => UpdateField(ref _Title, value);
  }
  private string? _Title;

  /// <summary>
  ///   IHyperlink associated with clicking or selecting the element..
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.NonVisualDrawingProperties.HyperlinkOnClick))]
  public DMD.HyperlinkOnClick? HyperlinkOnClick
  {
    get => GetProperty(ref _HyperlinkOnClick, GetBackstageElement(), "HyperlinkOnClick");
    set => UpdateField(ref _HyperlinkOnClick, value);
  }
  private DMD.HyperlinkOnClick? _HyperlinkOnClick;

  /// <summary>
  ///   IHyperlink associated with hovering over the element..
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.NonVisualDrawingProperties.HyperlinkOnHover))]
  public DMD.HyperlinkOnHover? HyperlinkOnHover
  {
    get => GetProperty(ref _HyperlinkOnHover, GetBackstageElement(), "HyperlinkOnHover");
    set => UpdateField(ref _HyperlinkOnHover, value);
  }
  private DMD.HyperlinkOnHover? _HyperlinkOnHover;

  /// <summary>
  ///   Future extension.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.NonVisualDrawingProperties.NonVisualDrawingPropertiesExtensionList))]
  public DMD.NonVisualDrawingPropertiesExtensionList? NonVisualDrawingPropertiesExtensionList
  {
    get => GetProperty(ref _NonVisualDrawingPropertiesExtensionList, GetBackstageElement(), "NonVisualDrawingPropertiesExtensionList");
    set => UpdateField(ref _NonVisualDrawingPropertiesExtensionList, value);
  }
  private DMD.NonVisualDrawingPropertiesExtensionList? _NonVisualDrawingPropertiesExtensionList;
}   
