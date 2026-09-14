namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents the columns layout in a section of a Wordprocessing document.
/// This class provides properties for equal column widths, spacing, column count, and separator line, enabling advanced configuration of multi-column layouts within document sections.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Wordprocessing.TextColumn</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXW.Columns))]
[DataContract]
[XmlRoot("TextColumns", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(BaseSectionProperties<>))]
[ChildOf(typeof(PreviousSectionProperties))]
[ChildOf(typeof(SectionProperties))]
public partial class TextColumns: ModelElement<DXW.Columns>, ISectionPropertiesContent
{
  /// <summary>
  /// Indicates whether columns have equal widths.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Columns.EqualWidth))]
  public bool? EqualWidth
  {
    get => GetProperty<bool>(ref _EqualWidth, GetBackstageObject()?.EqualWidth);
    set => SetProperty(ref _EqualWidth, value);
  }
  private bool? _EqualWidth;

  /// <summary>
  /// Spacing between equal width columns, specified in twips.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Columns.Space))]
  public Twips? Space
  {
    get => GetProperty<Twips>(ref _Space, GetBackstageObject()?.Space);
    set => SetProperty(ref _Space, value);
  }
  private Twips? _Space;

  /// <summary>
  /// Number of equal width columns in the section.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Columns.ColumnCount))]
  public int? ColumnCount
  {
    get => GetProperty<int>(ref _ColumnCount, GetBackstageObject()?.ColumnCount);
    set => SetProperty(ref _ColumnCount, value);
  }
  private int? _ColumnCount;

  /// <summary>
  /// Indicates whether a line is drawn between columns.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Columns.Separator))]
  public bool? Separator
  {
    get => GetProperty<bool>(ref _Separator, GetBackstageObject()?.Separator);
    set => SetProperty(ref _Separator, value);
  }
  private bool? _Separator;
}
