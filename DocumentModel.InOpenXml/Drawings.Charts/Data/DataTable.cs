namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a data table displayed within a chart.
///   A data table shows the underlying data values in a grid format below the chart, providing a clear view of the data used to generate the chart.
///   This class allows configuration of border visibility, legend keys, and visual properties for the data table.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.ChartShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.Charts.TextProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.DataTable))]
[DataContract]
[XmlRoot("DataTable", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(PlotArea))]
public partial class DataTable: ModelElement<DXDC.DataTable>
{
  /// <summary>
  ///   Indicates whether horizontal borders are shown in the data table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.DataTable.ShowHorizontalBorder))]
  public bool? ShowHorizontalBorder
  {
    get => GetProperty<bool>(ref _ShowHorizontalBorder, GetBackstageObject()?.ShowHorizontalBorder);
    set => SetProperty(ref _ShowHorizontalBorder, value);
  }
  private bool? _ShowHorizontalBorder;

  /// <summary>
  ///   Indicates whether vertical borders are shown in the data table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.DataTable.ShowVerticalBorder))]
  public bool? ShowVerticalBorder
  {
    get => GetProperty<bool>(ref _ShowVerticalBorder, GetBackstageObject()?.ShowVerticalBorder);
    set => SetProperty(ref _ShowVerticalBorder, value);
  }
  private bool? _ShowVerticalBorder;

  /// <summary>
  ///   Indicates whether an outline border is shown around the data table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.DataTable.ShowOutlineBorder))]
  public bool? ShowOutlineBorder
  {
    get => GetProperty<bool>(ref _ShowOutlineBorder, GetBackstageObject()?.ShowOutlineBorder);
    set => SetProperty(ref _ShowOutlineBorder, value);
  }
  private bool? _ShowOutlineBorder;

  /// <summary>
  ///   Indicates whether legend keys are displayed in the data table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.DataTable.ShowKeys))]
  public bool? ShowKeys
  {
    get => GetProperty<bool>(ref _ShowKeys, GetBackstageObject()?.ShowKeys);
    set => SetProperty(ref _ShowKeys, value);
  }
  private bool? _ShowKeys;

  /// <summary>
  ///   Visual and shape properties for the data table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.DataTable.ChartShapeProperties))]
  public ChartShapeProperties? ChartShapeProperties
  {
    get => GetProperty<ChartShapeProperties>(ref _ChartShapeProperties, GetBackstageObject()?.ChartShapeProperties);
    set => SetProperty(ref _ChartShapeProperties, value);
  }
  private ChartShapeProperties? _ChartShapeProperties;

  /// <summary>
  ///   Text formatting and style properties for the data table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.DataTable.TextProperties))]
  public TextProperties? TextProperties
  {
    get => GetProperty<TextProperties>(ref _TextProperties, GetBackstageObject()?.TextProperties);
    set => SetProperty(ref _TextProperties, value);
  }
  private TextProperties? _TextProperties;

  /// <summary>
  ///   Collection of extension elements for additional data table customization.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.DataTable.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}
