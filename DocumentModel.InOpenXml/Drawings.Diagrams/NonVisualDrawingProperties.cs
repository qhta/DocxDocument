namespace DocumentModel.Drawings.Diagrams;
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
[OpenXmlType(typeof(DocumentFormat.OpenXml.Office2010.Drawing.Diagram.NonVisualDrawingProperties))]
[DataContract]
[XmlRoot("NonVisualDrawingProperties", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(PtExtension))]
[ChildOf(typeof(DMD.GraphicData))]
public partial class NonVisualDrawingProperties : ModelElement<DocumentFormat.OpenXml.Office2010.Drawing.Diagram.NonVisualDrawingProperties>
{
 /// <summary>
 ///   Application defined unique identifier.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DocumentFormat.OpenXml.Office2010.Drawing.Diagram.NonVisualDrawingProperties.Id))]
 public UInt32? Id
 {
   get => GetProperty<uint>(ref _Id, GetBackstageObject()?.Id);
   set => SetProperty(ref _Id, value);
 }
 private UInt32? _Id;

 /// <summary>
 ///   Name compatible with Object Model (non-unique).
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DocumentFormat.OpenXml.Office2010.Drawing.Diagram.NonVisualDrawingProperties.Name))]
 public string? Name
 {
   get => GetProperty(ref _Name, GetBackstageObject()?.Name);
   set => SetProperty(ref _Name, value);
 }
 private string? _Name;

 /// <summary>
 ///   Description of the drawing element.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DocumentFormat.OpenXml.Office2010.Drawing.Diagram.NonVisualDrawingProperties.Description))]
 public string? Description
 {
   get => GetProperty(ref _Description, GetBackstageObject()?.Description);
   set => SetProperty(ref _Description, value);
 }
 private string? _Description;

 /// <summary>
 ///   Flag determining to show or hide this element.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DocumentFormat.OpenXml.Office2010.Drawing.Diagram.NonVisualDrawingProperties.Hidden))]
 public bool? Hidden
 {
   get => GetProperty<bool>(ref _Hidden, GetBackstageObject()?.Hidden);
   set => SetProperty(ref _Hidden, value);
 }
 private bool? _Hidden;

 /// <summary>
 ///   Title
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DocumentFormat.OpenXml.Office2010.Drawing.Diagram.NonVisualDrawingProperties.Title))]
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
  [OpenXmlProperty(nameof(DocumentFormat.OpenXml.Office2010.Drawing.Diagram.NonVisualDrawingProperties.HyperlinkOnClick))]
 public HyperlinkOnClick? HyperlinkOnClick
 {
   get => GetProperty<HyperlinkOnClick>(ref _HyperlinkOnClick, GetBackstageObject()?.HyperlinkOnClick);
   set => SetProperty(ref _HyperlinkOnClick, value);
 }
 private HyperlinkOnClick? _HyperlinkOnClick;

 /// <summary>
 ///   IHyperlink associated with hovering over the element..
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DocumentFormat.OpenXml.Office2010.Drawing.Diagram.NonVisualDrawingProperties.HyperlinkOnHover))]
 public HyperlinkOnHover? HyperlinkOnHover
 {
   get => GetProperty<HyperlinkOnHover>(ref _HyperlinkOnHover, GetBackstageObject()?.HyperlinkOnHover);
   set => SetProperty(ref _HyperlinkOnHover, value);
 }
 private HyperlinkOnHover? _HyperlinkOnHover;

 /// <summary>
 ///   Future extension.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DocumentFormat.OpenXml.Office2010.Drawing.Diagram.NonVisualDrawingProperties.NonVisualDrawingPropertiesExtensionList))]
 public NonVisualDrawingPropertiesExtensionList? NonVisualDrawingPropertiesExtensionList
 {
   get => GetProperty<NonVisualDrawingPropertiesExtensionList>(ref _NonVisualDrawingPropertiesExtensionList, GetBackstageObject()?.NonVisualDrawingPropertiesExtensionList);
   set => SetProperty(ref _NonVisualDrawingPropertiesExtensionList, value);
 }
 private NonVisualDrawingPropertiesExtensionList? _NonVisualDrawingPropertiesExtensionList;
}
