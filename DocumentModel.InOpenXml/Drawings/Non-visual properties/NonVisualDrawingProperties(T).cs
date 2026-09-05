namespace DocumentModel.Drawings;
/// <summary>
///   Defines the NonVisualDrawingProperties Class.
/// </summary>
[OpenXmlType(typeof(DXD.NonVisualDrawingProperties))]
public partial class NonVisualDrawingProperties<T> : ModelElement<T> where T : DX.OpenXmlElement
{
 /// <summary>
 ///   Application defined unique identifier.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXD.NonVisualDrawingProperties.Id))]
 public UInt32? Id { get => _Id; set => UpdateField(ref _Id, value); }
 private UInt32? _Id;

 /// <summary>
 ///   Name compatible with Object Model (non-unique).
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXD.NonVisualDrawingProperties.Name))]
 public string? Name { get => _Name; set => UpdateStringField(ref _Name, value); }
 private string? _Name;

 /// <summary>
 ///   Description of the drawing element.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXD.NonVisualDrawingProperties.Description))]
 public string? Description { get => _Description; set => UpdateStringField(ref _Description, value); }
 private string? _Description;

 /// <summary>
 ///   Flag determining to show or hide this element.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXD.NonVisualDrawingProperties.Hidden))]
 public bool? Hidden { get => _Hidden; set => UpdateField(ref _Hidden, value); }
 private bool? _Hidden;

 /// <summary>
 ///   Title
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXD.NonVisualDrawingProperties.Title))]
 public string? Title { get => _Title; set => UpdateStringField(ref _Title, value); }
 private string? _Title;

 /// <summary>
 ///   IHyperlink associated with clicking or selecting the element..
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXD.NonVisualDrawingProperties.HyperlinkOnClick))]
 public HyperlinkOnClick? HyperlinkOnClick { get => _HyperlinkOnClick; set => UpdateField(ref _HyperlinkOnClick, value); }
 private HyperlinkOnClick? _HyperlinkOnClick;

 /// <summary>
 ///   IHyperlink associated with hovering over the element..
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXD.NonVisualDrawingProperties.HyperlinkOnHover))]
 public HyperlinkOnHover? HyperlinkOnHover { get => _HyperlinkOnHover; set => UpdateField(ref _HyperlinkOnHover, value); }
 private HyperlinkOnHover? _HyperlinkOnHover;

 /// <summary>
 ///   Future extension.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXD.NonVisualDrawingProperties.NonVisualDrawingPropertiesExtensionList))]
 public NonVisualDrawingPropertiesExtensionList? NonVisualDrawingPropertiesExtensionList { get => _NonVisualDrawingPropertiesExtensionList; set => UpdateField(ref _NonVisualDrawingPropertiesExtensionList, value); }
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