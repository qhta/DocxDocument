namespace DocumentModel.Wordprocessing;

/// <summary>
/// Default table cell margin, specifying the default padding for all table cells in a table.
/// </summary>
[DataContract]
[OpenXmlType(typeof(DXW.TableCellMarginDefault))]
[XmlRoot("DefaultTableCellMargin", Namespace = "DocumentModel.Wordprocessing")]
[ChildOf(typeof(BaseTableCellProperties<>))]
[ChildOf(typeof(CurrentTableCellProperties<>))]
[ChildOf(typeof(PreviousTableCellProperties))]
[ChildOf(typeof(StyleTableCellProperties))]
[ChildOf(typeof(TableCellProperties))]
public partial class DefaultTableCellMargin : ModelElement<DXW.TableCellMarginDefault>
{

  /// <summary>
  ///   Table cell top margin, specifying the padding at the top edge of the cell.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.TopMargin))]
  public TableMeasure? TopMargin
  {
    get => GetProperty(ref _TopMargin);
    set => SetProperty(ref _TopMargin, value);
  }
  private TableMeasure? _TopMargin;

  /// <summary>
  ///   Table cell left margin, specifying the padding at the left edge of the cell.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.TableCellLeftMargin))]
  public TableMeasure? LeftMargin
  {
    get => GetProperty(ref _LeftMargin);
    set => SetProperty(ref _LeftMargin, value);
  }
  private TableMeasure? _LeftMargin;

  /// <summary>
  ///   Start margin, specifying the padding at the starting edge of the cell 
  ///   (contextual to document direction).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.StartMargin))]
  public TableMeasure? StartMargin
  {
    get => GetProperty(ref _StartMargin);
    set => SetProperty(ref _StartMargin, value);
  }
  private TableMeasure? _StartMargin;

  /// <summary>
  ///   Table cell bottom margin, specifying the padding at the bottom edge of the cell.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.BottomMargin))]
  public TableMeasure? BottomMargin
  {
    get => GetProperty(ref _BottomMargin);
    set => SetProperty(ref _BottomMargin, value);
  }
  private TableMeasure? _BottomMargin;

  /// <summary>
  ///   Table cell right margin, specifying the padding at the right edge of the cell.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.TableCellRightMargin))]
  public TableMeasure? RightMargin
  {
    get => GetProperty(ref _RightMargin);
    set => SetProperty(ref _RightMargin, value);
  }
  private TableMeasure? _RightMargin;

  /// <summary>
  ///   End margin, specifying the padding at the ending edge of the cell 
  ///   (contextual to document direction).
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXW.EndMargin))]
  public TableMeasure? EndMargin
  {
    get => GetProperty(ref _EndMargin);
    set => SetProperty(ref _EndMargin, value);
  }
  private TableMeasure? _EndMargin;
}