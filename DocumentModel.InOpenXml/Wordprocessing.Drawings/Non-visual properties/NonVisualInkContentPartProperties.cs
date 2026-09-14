using DocumentModel.Drawings;

namespace DocumentModel.Wordprocessing.Drawings;
/// <summary>
/// Represents non-visual properties for an ink content part in a Wordprocessing document.
/// This class provides configuration for comment status, content part locks, and extension data, enabling control over editing restrictions and extensibility for ink content parts.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ContentPartLocks</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO10W.NonVisualInkContentPartProperties))]
[DataContract]
[XmlRoot("NonVisualInkContentPartProperties", Namespace = "DocumentModel.Wordprocessing.Drawings")]
[ChildOf(typeof(WordNonVisualContentPartShapeProperties))]
public partial class NonVisualInkContentPartProperties : ModelElement<DXO10W.NonVisualInkContentPartProperties>
{
 /// <summary>
 /// Indicates whether the ink content part is associated with a comment, distinguishing it from other ink elements.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXO10W.NonVisualInkContentPartProperties.IsComment))]
 public bool? IsComment
 {
   get => GetProperty(ref _IsComment, GetBackstageObject()?.IsComment);
   set => SetProperty(ref _IsComment, value);
 }
 private bool? _IsComment;

 /// <summary>
 /// The set of locks applied to the content part, restricting modifications or interactions as defined by the document.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXO10W.NonVisualInkContentPartProperties.ContentPartLocks))]
 public ContentPartLocks? ContentPartLocks
 {
   get => GetProperty(ref _ContentPartLocks, GetBackstageObject()?.ContentPartLocks);
   set => SetProperty(ref _ContentPartLocks, value);
 }
 private ContentPartLocks? _ContentPartLocks;

 /// <summary>
 /// List of OfficeArt extensions associated with the ink content part, allowing for additional metadata or custom features.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXO10W.NonVisualInkContentPartProperties.OfficeArtExtensionList))]
 public OfficeArtExtensionList? OfficeArtExtensionList
 {
   get => GetProperty(ref _OfficeArtExtensionList, GetBackstageObject()?.OfficeArtExtensionList);
   set => SetProperty(ref _OfficeArtExtensionList, value);
 }
 private OfficeArtExtensionList? _OfficeArtExtensionList;
}
