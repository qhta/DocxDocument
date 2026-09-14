namespace DocumentModel.Wordprocessing.Drawings;


/// <summary>
/// Specifies non-visual object properties for the parent DrawingML object. These properties are specified as child elements of this element.
/// </summary>
[OpenXmlType(typeof(DXDW.DocProperties))]
[DataContract]
[XmlRoot("DocProperties", Namespace = "DocumentModel.Wordprocessing.Drawings")]
[ChildOf(typeof(Anchor))]
[ChildOf(typeof(Inline))]
public partial class
  DocProperties : ModelElement<
  DXDW.DocProperties> //
{
  /// <summary>
  /// Application defined unique identifier.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDW.DocProperties.Id))]
  public uint? Id
  {
    get => GetProperty(ref _Id, GetBackstageObject()?.Id);
    set => SetProperty(ref _Id, value);
  }
  private uint? _Id;

  /// <summary>
  /// Name compatible with Object Model (non-unique).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDW.DocProperties.Name))]
  public string? Name
  {
    get => GetProperty(ref _Name, GetBackstageObject()?.Name);
    set => SetProperty(ref _Name, value);
  }
  private string? _Name;

  /// <summary>
  /// Description of the drawing element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDW.DocProperties.Description))]
  public string? Description
  {
    get => GetProperty(ref _Description, GetBackstageObject()?.Description);
    set => SetProperty(ref _Description, value);
  }
  private string? _Description;

  /// <summary>
  /// Flag determining to show or hide this element.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDW.DocProperties.Hidden))]
  public bool? Hidden
  {
    get => GetProperty(ref _Hidden, GetBackstageObject()?.Hidden);
    set => SetProperty(ref _Hidden, value);
  }
  private bool? _Hidden;

  /// <summary>
  /// Title
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDW.DocProperties.Title))]
  public string? Title
  {
    get => GetProperty(ref _Title, GetBackstageObject()?.Title);
    set => SetProperty(ref _Title, value);
  }
  private string? _Title;

  /// <summary>
  ///   IHyperlink associated with clicking or selecting the element..
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.NonVisualDrawingProperties.HyperlinkOnClick))]
  public DMD.HyperlinkOnClick? HyperlinkOnClick
  {
    get => GetProperty(ref _HyperlinkOnClick, GetBackstageObject(), "HyperlinkOnClick");
    set => SetProperty(ref _HyperlinkOnClick, value);
  }
  private DMD.HyperlinkOnClick? _HyperlinkOnClick;

  /// <summary>
  ///   IHyperlink associated with hovering over the element..
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.NonVisualDrawingProperties.HyperlinkOnHover))]
  public DMD.HyperlinkOnHover? HyperlinkOnHover
  {
    get => GetProperty(ref _HyperlinkOnHover, GetBackstageObject(), "HyperlinkOnHover");
    set => SetProperty(ref _HyperlinkOnHover, value);
  }
  private DMD.HyperlinkOnHover? _HyperlinkOnHover;

  /// <summary>
  ///   Future extension.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXD.NonVisualDrawingProperties.NonVisualDrawingPropertiesExtensionList))]
  public DMD.NonVisualDrawingPropertiesExtensionList? NonVisualDrawingPropertiesExtensionList
  {
    get => GetProperty(ref _NonVisualDrawingPropertiesExtensionList, GetBackstageObject(), "NonVisualDrawingPropertiesExtensionList");
    set => SetProperty(ref _NonVisualDrawingPropertiesExtensionList, value);
  }
  private DMD.NonVisualDrawingPropertiesExtensionList? _NonVisualDrawingPropertiesExtensionList;
}   
