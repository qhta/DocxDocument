namespace DocumentModel.Wordprocessing;

/// <summary>
/// Specifies the start of a bookmark within a WordprocessingML document.
/// This start marker is matched with the appropriately paired end marker by matching the value of the Id attribute from the associated bookmarkEnd element.
/// </summary>
[OpenXmlType(typeof(DXW.BookmarkStart))]
[DataContract]
[XmlRoot("BookmarkStart", Namespace = "DocumentModel.Wordprocessing")]
public partial class BookmarkStart: MarkupStartRangeElement<DXW.BookmarkStart, DXW.BookmarkEnd>
{
  /// <summary>
  /// Name of the bookmark. If multiple bookmarks share the same name, only the first (by document order) is maintained; subsequent bookmarks with the same name are ignored.
  /// </summary>
  [DataMember]
  public string? Name
  {
    get => _Name ??= (string?)GetProperty<string?>(GetBackstageElement(), "Name");
    set => UpdateField(ref _Name, value, nameof(Name));
  }
  private string? _Name;

  /// <summary>
  /// Zero-based index of the first column in this row that is part of the bookmark.
  /// </summary>
  [DataMember]
  public Int32? ColumnFirst
  {
    get => _ColumnFirst ??= (int?)GetProperty<int?>(GetBackstageElement(), "ColumnFirst");
    set => UpdateField(ref _ColumnFirst, value, nameof(ColumnFirst));
  }
  private int? _ColumnFirst;

  /// <summary>
  /// Zero-based index of the last column in this row that is part of the bookmark.
  /// </summary>
  [DataMember]
  public Int32? ColumnLast
  {
    get => _ColumnLast ??= (int?)GetProperty<int?>(GetBackstageElement(), "ColumnLast");
    set => UpdateField(ref _ColumnLast, value, nameof(ColumnLast));
  }
  private int? _ColumnLast;
}