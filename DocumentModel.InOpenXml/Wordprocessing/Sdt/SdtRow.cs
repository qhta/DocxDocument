namespace DocumentModel.Wordprocessing;

/// <summary>
/// Specifies the presence of a structured document tag around a single table row.
/// This class represents a collection of structured document tag row content and provides properties for tag configuration and end character formatting, enabling advanced handling of structured document tags for table rows.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.BookmarkEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.BookmarkStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.CommentRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.CommentRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlConflictDeletionRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlConflictDeletionRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlConflictInsertionRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlConflictInsertionRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlDelRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlDelRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlInsRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlInsRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlMoveFromRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlMoveFromRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlMoveToRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.CustomXmlMoveToRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.MoveFromRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.MoveFromRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.MoveToRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.MoveToRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.SdtEndCharProperties</description></item>
/// <item><description>DocumentModel.Wordprocessing.SdtProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.SdtRow))]
[DataContract]
[XmlRoot("SdtRow", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(CustomXmlRow))]
[ChildOf(typeof(Table))]
public partial class SdtRow: ModelElement<DXW.SdtRow>, IChildItem<Table>, ISdtRowContent
{
  /// <summary>
  /// Specifies the set of properties applied to this structured document tag.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.SdtRow.SdtProperties))]
  public SdtProperties? SdtProperties
  {
    get => GetProperty<SdtProperties>(ref _SdtProperties, GetBackstageObject()?.SdtProperties);
    set => SetProperty(ref _SdtProperties, value);
  }
  private SdtProperties? _SdtProperties;

  /// <summary>
  /// Specifies the properties applied to the physical character that delimits the end of a structured document tag.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.SdtRow.SdtEndCharProperties))]
  public SdtEndCharProperties? SdtEndCharProperties
  {
    get => GetProperty<SdtEndCharProperties>(ref _SdtEndCharProperties, GetBackstageObject()?.SdtEndCharProperties);
    set => SetProperty(ref _SdtEndCharProperties, value);
  }
  private SdtEndCharProperties? _SdtEndCharProperties;
}
