namespace DocumentModel.Drawings.Diagrams;
/// <summary>
///   Defines the NonVisualDrawingProperties Class.
/// </summary>
[OpenXmlType(typeof(DocumentFormat.OpenXml.Office2010.Drawing.Diagram.NonVisualDrawingProperties))]
[DataContract]
[XmlRoot("NonVisualDrawingProperties", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class NonVisualDrawingProperties : ModelElement<DocumentFormat.OpenXml.Office2010.Drawing.Diagram.NonVisualDrawingProperties>
{
 /// <summary>
 ///   Application defined unique identifier.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DocumentFormat.OpenXml.Office2010.Drawing.Diagram.NonVisualDrawingProperties.Id))]
 public UInt32? Id { get => _Id ??= GetValueProperty<uint>(GetBackstageElement()?.Id); set => UpdateField(ref _Id, value); }
 private UInt32? _Id;

 /// <summary>
 ///   Name compatible with Object Model (non-unique).
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DocumentFormat.OpenXml.Office2010.Drawing.Diagram.NonVisualDrawingProperties.Name))]
 public string? Name { get => _Name ??= GetStringProperty(GetBackstageElement()?.Name); set => UpdateStringField(ref _Name, value); }
 private string? _Name;

 /// <summary>
 ///   Description of the drawing element.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DocumentFormat.OpenXml.Office2010.Drawing.Diagram.NonVisualDrawingProperties.Description))]
 public string? Description { get => _Description ??= GetStringProperty(GetBackstageElement()?.Description); set => UpdateStringField(ref _Description, value); }
 private string? _Description;

 /// <summary>
 ///   Flag determining to show or hide this element.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DocumentFormat.OpenXml.Office2010.Drawing.Diagram.NonVisualDrawingProperties.Hidden))]
 public bool? Hidden { get => _Hidden ??= GetValueProperty<bool>(GetBackstageElement()?.Hidden); set => UpdateField(ref _Hidden, value); }
 private bool? _Hidden;

 /// <summary>
 ///   Title
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DocumentFormat.OpenXml.Office2010.Drawing.Diagram.NonVisualDrawingProperties.Title))]
 public string? Title { get => _Title ??= GetStringProperty(GetBackstageElement()?.Title); set => UpdateStringField(ref _Title, value); }
 private string? _Title;

 /// <summary>
 ///   IHyperlink associated with clicking or selecting the element..
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DocumentFormat.OpenXml.Office2010.Drawing.Diagram.NonVisualDrawingProperties.HyperlinkOnClick))]
 public HyperlinkOnClick? HyperlinkOnClick { get => GetProperty<HyperlinkOnClick>(ref _HyperlinkOnClick, GetBackstageElement()?.HyperlinkOnClick); set => UpdateField(ref _HyperlinkOnClick, value); }
 private HyperlinkOnClick? _HyperlinkOnClick;

 /// <summary>
 ///   IHyperlink associated with hovering over the element..
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DocumentFormat.OpenXml.Office2010.Drawing.Diagram.NonVisualDrawingProperties.HyperlinkOnHover))]
 public HyperlinkOnHover? HyperlinkOnHover { get => GetProperty<HyperlinkOnHover>(ref _HyperlinkOnHover, GetBackstageElement()?.HyperlinkOnHover); set => UpdateField(ref _HyperlinkOnHover, value); }
 private HyperlinkOnHover? _HyperlinkOnHover;

 /// <summary>
 ///   Future extension.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DocumentFormat.OpenXml.Office2010.Drawing.Diagram.NonVisualDrawingProperties.NonVisualDrawingPropertiesExtensionList))]
 public NonVisualDrawingPropertiesExtensionList? NonVisualDrawingPropertiesExtensionList { get => GetProperty<NonVisualDrawingPropertiesExtensionList>(ref _NonVisualDrawingPropertiesExtensionList, GetBackstageElement()?.NonVisualDrawingPropertiesExtensionList); set => UpdateField(ref _NonVisualDrawingPropertiesExtensionList, value); }
 private NonVisualDrawingPropertiesExtensionList? _NonVisualDrawingPropertiesExtensionList;
}