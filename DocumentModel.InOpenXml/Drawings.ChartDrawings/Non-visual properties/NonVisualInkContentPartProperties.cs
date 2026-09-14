namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the NonVisualInkContentPartProperties Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ContentPartLocks</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO10DCD.NonVisualInkContentPartProperties))]
[DataContract]
[XmlRoot("NonVisualInkContentPartProperties", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(NonVisualContentPartProperties))]
public partial class NonVisualInkContentPartProperties: ModelElement<DXO10DCD.NonVisualInkContentPartProperties>
{
  /// <summary>
  /// Specifies the is comment.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.NonVisualInkContentPartProperties.IsComment))]
  public bool? IsComment
  {
    get => GetProperty<bool>(ref _IsComment, GetBackstageObject()?.IsComment);
    set => SetProperty(ref _IsComment, value);
  }
  private bool? _IsComment;

  /// <summary>
  /// Specifies the content part locks.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.NonVisualInkContentPartProperties.ContentPartLocks))]
  public ContentPartLocks? ContentPartLocks
  {
    get => GetProperty<ContentPartLocks>(ref _ContentPartLocks, GetBackstageObject()?.ContentPartLocks);
    set => SetProperty(ref _ContentPartLocks, value);
  }
  private ContentPartLocks? _ContentPartLocks;

  /// <summary>
  /// Specifies the office art extension list.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10DCD.NonVisualInkContentPartProperties.OfficeArtExtensionList))]
  public OfficeArtExtensionList? OfficeArtExtensionList
  {
    get => GetProperty<OfficeArtExtensionList>(ref _OfficeArtExtensionList, GetBackstageObject()?.OfficeArtExtensionList);
    set => SetProperty(ref _OfficeArtExtensionList, value);
  }
  private OfficeArtExtensionList? _OfficeArtExtensionList;
}
