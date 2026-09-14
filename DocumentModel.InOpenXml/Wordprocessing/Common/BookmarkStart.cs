namespace DocumentModel.Wordprocessing;

/// <summary>
/// Specifies the start of a bookmark within a WordprocessingML document.
/// This start marker is matched with the appropriately paired end marker by matching the value of the Id attribute from the associated bookmarkEnd element.
/// </summary>
[OpenXmlType(typeof(DXW.BookmarkStart))]
[DataContract]
[XmlRoot("BookmarkStart", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(DMM.Base))]
[ChildOf(typeof(DMM.Degree))]
[ChildOf(typeof(DMM.Denominator))]
[ChildOf(typeof(DMM.FunctionName))]
[ChildOf(typeof(DMM.Limit))]
[ChildOf(typeof(DMM.Numerator))]
[ChildOf(typeof(DMM.OfficeMath))]
[ChildOf(typeof(DMM.Paragraph))]
[ChildOf(typeof(DMM.SubArgument))]
[ChildOf(typeof(DMM.SuperArgument))]
[ChildOf(typeof(AbstractBody<>))]
[ChildOf(typeof(BidirectionalEmbedding))]
[ChildOf(typeof(BidirectionalOverride))]
[ChildOf(typeof(Comment))]
[ChildOf(typeof(CustomXmlBlock))]
[ChildOf(typeof(CustomXmlCell))]
[ChildOf(typeof(CustomXmlRow))]
[ChildOf(typeof(Hyperlink))]
[ChildOf(typeof(HyperlinkRuby))]
[ChildOf(typeof(Paragraph))]
[ChildOf(typeof(RubyBase))]
[ChildOf(typeof(RunTrackChangeType))]
[ChildOf(typeof(SdtBlock))]
[ChildOf(typeof(SdtCell))]
[ChildOf(typeof(SdtRow))]
[ChildOf(typeof(SdtRun))]
[ChildOf(typeof(SdtRunRuby))]
[ChildOf(typeof(SimpleField))]
[ChildOf(typeof(SimpleFieldRuby))]
[ChildOf(typeof(Table))]
public partial class BookmarkStart: MarkupStartRangeElement<DXW.BookmarkStart, DXW.BookmarkEnd>
{
  /// <summary>
  /// Name of the bookmark. If multiple bookmarks share the same name, only the first (by document order) is maintained; subsequent bookmarks with the same name are ignored.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.BookmarkStart.Name))]
  public string? Name
  {
    get => GetProperty(ref _Name, GetBackstageObject(), "Name");
    set => SetProperty(ref _Name, value);
  }
  private string? _Name;

  /// <summary>
  /// Zero-based index of the first column in this row that is part of the bookmark.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.BookmarkStart.ColumnFirst))]
  public Int32? ColumnFirst
  {
    get => GetProperty<int>(ref _ColumnFirst, GetBackstageObject(), "ColumnFirst");
    set => SetProperty(ref _ColumnFirst, value);
  }
  private int? _ColumnFirst;

  /// <summary>
  /// Zero-based index of the last column in this row that is part of the bookmark.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.BookmarkStart.ColumnLast))]
  public Int32? ColumnLast
  {
    get => GetProperty<int>(ref _ColumnLast, GetBackstageObject(), "ColumnLast");
    set => SetProperty(ref _ColumnLast, value);
  }
  private int? _ColumnLast;
}