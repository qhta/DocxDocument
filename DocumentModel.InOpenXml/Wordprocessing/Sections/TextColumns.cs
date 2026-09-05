namespace DocumentModel.Wordprocessing;

/// <summary>
/// Represents the columns layout in a section of a Wordprocessing document.
/// This class provides properties for equal column widths, spacing, column count, and separator line, enabling advanced configuration of multi-column layouts within document sections.
/// </summary>
[OpenXmlType(typeof(DXW.Columns))]
[DataContract]
[XmlRoot("TextColumns", Namespace = "DocumentModel.Wordprocessing")]
public partial class TextColumns: ModelElement<DXW.Columns>, ISectionPropertiesContent
{
  /// <summary>
  /// Indicates whether columns have equal widths.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Columns.EqualWidth))]
  public bool? EqualWidth
  {
    get => GetValueProperty<bool>(ref _EqualWidth, GetBackstageElement()?.EqualWidth);
    set => UpdateField(ref _EqualWidth, value);
  }

  private bool? _EqualWidth;

  /// <summary>
  /// Spacing between equal width columns, specified in twips.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Columns.Space))]
  public Twips? Space
  {
    get => GetProperty<Twips>(ref _Space, GetBackstageElement()?.Space);
    set => UpdateField(ref _Space, value);
  }

  private Twips? _Space;

  /// <summary>
  /// Number of equal width columns in the section.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Columns.ColumnCount))]
  public int? ColumnCount
  {
    get => GetValueProperty<int>(ref _ColumnCount, GetBackstageElement()?.ColumnCount);
    set => UpdateField(ref _ColumnCount, value);
  }

  private int? _ColumnCount;

  /// <summary>
  /// Indicates whether a line is drawn between columns.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXW.Columns.Separator))]
  public bool? Separator
  {
    get => GetValueProperty<bool>(ref _Separator, GetBackstageElement()?.Separator);
    set => UpdateField(ref _Separator, value);
  }

  private bool? _Separator;
}