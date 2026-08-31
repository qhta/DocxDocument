namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the NonVisualInkContentPartProperties Class.
/// </summary>
[OpenXmlType(typeof(DXO10DCD.NonVisualInkContentPartProperties))]
[DataContract]
[XmlRoot("NonVisualInkContentPartProperties", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class NonVisualInkContentPartProperties: ModelElement<DXO10DCD.NonVisualInkContentPartProperties>
{
  /// <summary>
  /// Specifies the is comment.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.NonVisualInkContentPartProperties.IsComment))]
  public bool? IsComment
  {
    get => _IsComment ??= (bool?)GetProperty<bool?>(GetBackstageElement()?.IsComment);
    set => UpdateField(ref _IsComment, value, nameof(IsComment));
  }

  private bool? _IsComment;

  /// <summary>
  /// Specifies the content part locks.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.NonVisualInkContentPartProperties.ContentPartLocks))]
  public ContentPartLocks? ContentPartLocks
  {
    get => _ContentPartLocks ??= (ContentPartLocks?)GetProperty<ContentPartLocks?>(GetBackstageElement()?.ContentPartLocks);
    set => UpdateField(ref _ContentPartLocks, value, nameof(ContentPartLocks));
  }

  private ContentPartLocks? _ContentPartLocks;

  /// <summary>
  /// Specifies the office art extension list.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.NonVisualInkContentPartProperties.OfficeArtExtensionList))]
  public OfficeArtExtensionList? OfficeArtExtensionList
  {
    get => _OfficeArtExtensionList ??=
      (OfficeArtExtensionList?)GetProperty<OfficeArtExtensionList?>(GetBackstageElement()?.OfficeArtExtensionList);
    set => UpdateField(ref _OfficeArtExtensionList, value, nameof(OfficeArtExtensionList));
  }

  private OfficeArtExtensionList? _OfficeArtExtensionList;
}