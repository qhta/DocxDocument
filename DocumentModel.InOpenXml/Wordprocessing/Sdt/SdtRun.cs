namespace DocumentModel.Wordprocessing;

/// <summary>
/// Structured document tag around one or more inline-level structures (runs, DrawingML objects, fields, etc.) in the current paragraph.
/// This class represents a collection of structured document tag run content and provides properties for tag configuration and end character formatting, enabling advanced handling of inline-level structured document tags.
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
[OpenXmlType(typeof(DXW.SdtRun))]
[DataContract]
[XmlRoot("SdtRun", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DMM.Base))]
[ChildOf(typeof(DMM.Degree))]
[ChildOf(typeof(DMM.Denominator))]
[ChildOf(typeof(DMM.FunctionName))]
[ChildOf(typeof(DMM.Limit))]
[ChildOf(typeof(DMM.Numerator))]
[ChildOf(typeof(DMM.OfficeMath))]
[ChildOf(typeof(DMM.SubArgument))]
[ChildOf(typeof(DMM.SuperArgument))]
[ChildOf(typeof(BidirectionalEmbedding))]
[ChildOf(typeof(BidirectionalOverride))]
[ChildOf(typeof(Hyperlink))]
[ChildOf(typeof(Paragraph))]
[ChildOf(typeof(RunTrackChangeType))]
[ChildOf(typeof(SimpleField))]
public partial class SdtRun: ModelElement<DXW.SdtRun>, IChildItem<Paragraph>, IBidirectionalContent,
  DMM.IMathArgumentContent
{
  /// <summary>
  /// Specifies the set of properties applied to this structured document tag.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.SdtRun.SdtProperties))]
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
  [OpenXmlProperty(nameof(DXW.SdtRun.SdtEndCharProperties))]
  public SdtEndCharProperties? SdtEndCharProperties
  {
    get => GetProperty<SdtEndCharProperties>(ref _SdtEndCharProperties, GetBackstageObject()?.SdtEndCharProperties);
    set => SetProperty(ref _SdtEndCharProperties, value);
  }
  private SdtEndCharProperties? _SdtEndCharProperties;

  /// <summary>
  /// Specifies the content of the structured document tag, which can include runs, fields, and other inline-level elements. This property allows for the inclusion of various child elements that define the structure and formatting of the content within the structured document tag.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.SdtContentRun))]
  public SdtContentRun? SdtContent
  {
    get => GetProperty<SdtContentRun>(ref _SdtContent, GetBackstageObject()?.SdtContentRun);
    set => SetProperty(ref _SdtContent, value);
  }
  private SdtContentRun? _SdtContent;
}
