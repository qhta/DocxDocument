namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Represents a category axis for a chart, including axis ID, scaling, position, gridlines, title, formatting, tick marks, labels, crossing, and extension list.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.CatAxExtensionList</description></item>
/// <item><description>DocumentModel.Drawings.Charts.ChartShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.Charts.MajorGridlines</description></item>
/// <item><description>DocumentModel.Drawings.Charts.MinorGridlines</description></item>
/// <item><description>DocumentModel.Drawings.Charts.NumberingFormat</description></item>
/// <item><description>DocumentModel.Drawings.Charts.Scaling</description></item>
/// <item><description>DocumentModel.Drawings.Charts.TextProperties</description></item>
/// <item><description>DocumentModel.Drawings.Charts.Title</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.CategoryAxis))]
[DataContract]
[XmlRoot("CategoryAxis", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(PlotArea))]
public partial class CategoryAxis : AbstractAxis<DXDC.CategoryAxis>
{
  /// <summary>
  ///   Indicates whether labels are automatically generated.
  /// </summary>
  public bool? AutoLabeled
  {
    get => GetProperty(ref _AutoLabeled);
    set => SetProperty(ref _AutoLabeled, value);
  }
  private bool? _AutoLabeled;
  /// <summary>
  ///   Alignment of the axis labels.
  /// </summary>
  public LabelAlignment? LabelAlignment
  {
    get => GetProperty(ref _LabelAlignment);
    set => SetProperty(ref _LabelAlignment, value);
  }
  private LabelAlignment? _LabelAlignment;
  /// <summary>
  ///   Offset for the axis labels.
  /// </summary>
  public UInt16? LabelOffset
  {
    get => GetProperty(ref _LabelOffset);
    set => SetProperty(ref _LabelOffset, value);
  }
  private UInt16? _LabelOffset;
  /// <summary>
  ///   Number of tick labels to skip.
  /// </summary>
  public Int32? TickLabelSkip
  {
    get => GetProperty(ref _TickLabelSkip);
    set => SetProperty(ref _TickLabelSkip, value);
  }
  private Int32? _TickLabelSkip;
  /// <summary>
  ///   Number of tick marks to skip.
  /// </summary>
  public Int32? TickMarkSkip
  {
    get => GetProperty(ref _TickMarkSkip);
    set => SetProperty(ref _TickMarkSkip, value);
  }
  private Int32? _TickMarkSkip;
  /// <summary>
  ///   Indicates whether multi-level labels are disabled.
  /// </summary>
  public bool? NoMultiLevelLabels
  {
    get => GetProperty(ref _NoMultiLevelLabels);
    set => SetProperty(ref _NoMultiLevelLabels, value);
  }
  private bool? _NoMultiLevelLabels;
  /// <summary>
  ///   Extension list for additional axis properties.
  /// </summary>
  public CatAxExtensionList? CatAxExtensionList
  {
    get => GetProperty(ref _CatAxExtensionList);
    set => SetProperty(ref _CatAxExtensionList, value);
  }
  private CatAxExtensionList? _CatAxExtensionList;
}
