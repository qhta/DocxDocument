namespace DocumentModel.Math;
/// <summary>
///   This element specifies a math paragraph, or display math zone, 
///   that contains one or more oMath elements that are in display mode. 
///   The oMath containers of a display math zone are not themselves considered inline math zones.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.OfficeMath</description></item>
/// <item><description>DocumentModel.Math.ParagraphProperties</description></item>
/// <item><description>DocumentModel.Math.Run</description></item>
/// <item><description>DocumentModel.Wordprocessing.BookmarkEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.BookmarkStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.CommentRangeEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.CommentRangeStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.ContentPart</description></item>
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
/// <item><description>DocumentModel.Wordprocessing.PermEnd</description></item>
/// <item><description>DocumentModel.Wordprocessing.PermStart</description></item>
/// <item><description>DocumentModel.Wordprocessing.ProofError</description></item>
/// <item><description>DocumentModel.Wordprocessing.Run</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.Paragraph))]
[XmlRoot("Paragraph", Namespace = "DocumentModel.Math")]
[DataContract]
public partial class Paragraph : ModelElementWithItems<DXM.Paragraph>, ICommonMathContent
{

  /// <summary>
  ///   Office Math Paragraph Properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.Paragraph.ParagraphProperties))]
  public ParagraphProperties? ParagraphProperties
  {
    get => GetProperty<ParagraphProperties>(ref _ParagraphProperties, GetBackstageObject()?.ParagraphProperties);
    set => SetProperty(ref _ParagraphProperties, value);
  }
  private ParagraphProperties? _ParagraphProperties;
}
