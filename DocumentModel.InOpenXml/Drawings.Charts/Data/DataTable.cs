namespace DocumentModel.Drawings.Charts;

/// <summary>
///   Represents a data table displayed within a chart.
///   A data table shows the underlying data values in a grid format below the chart, providing a clear view of the data used to generate the chart.
///   This class allows configuration of border visibility, legend keys, and visual properties for the data table.
/// </summary>
[OpenXmlType(typeof(DXDC.DataTable))]
[DataContract]
[XmlRoot("DataTable", Namespace = "DocumentModel.Drawings.Charts")]
public partial class DataTable: ModelElement<DXDC.DataTable>
{
  /// <summary>
  ///   Indicates whether horizontal borders are shown in the data table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.DataTable.ShowHorizontalBorder))]
  public bool? ShowHorizontalBorder
  {
    get => GetValueProperty<bool>(ref _ShowHorizontalBorder, GetBackstageElement()?.ShowHorizontalBorder);
    set => UpdateField(ref _ShowHorizontalBorder, value);
  }

  private bool? _ShowHorizontalBorder;

  /// <summary>
  ///   Indicates whether vertical borders are shown in the data table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.DataTable.ShowVerticalBorder))]
  public bool? ShowVerticalBorder
  {
    get => GetValueProperty<bool>(ref _ShowVerticalBorder, GetBackstageElement()?.ShowVerticalBorder);
    set => UpdateField(ref _ShowVerticalBorder, value);
  }

  private bool? _ShowVerticalBorder;

  /// <summary>
  ///   Indicates whether an outline border is shown around the data table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.DataTable.ShowOutlineBorder))]
  public bool? ShowOutlineBorder
  {
    get => GetValueProperty<bool>(ref _ShowOutlineBorder, GetBackstageElement()?.ShowOutlineBorder);
    set => UpdateField(ref _ShowOutlineBorder, value);
  }

  private bool? _ShowOutlineBorder;

  /// <summary>
  ///   Indicates whether legend keys are displayed in the data table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.DataTable.ShowKeys))]
  public bool? ShowKeys
  {
    get => GetValueProperty<bool>(ref _ShowKeys, GetBackstageElement()?.ShowKeys);
    set => UpdateField(ref _ShowKeys, value);
  }

  private bool? _ShowKeys;

  /// <summary>
  ///   Visual and shape properties for the data table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.DataTable.ChartShapeProperties))]
  public ChartShapeProperties? ChartShapeProperties
  {
    get => GetProperty<ChartShapeProperties>(ref _ChartShapeProperties, GetBackstageElement()?.ChartShapeProperties);
    set => UpdateField(ref _ChartShapeProperties, value);
  }

  private ChartShapeProperties? _ChartShapeProperties;

  /// <summary>
  ///   Text formatting and style properties for the data table.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.DataTable.TextProperties))]
  public TextProperties? TextProperties
  {
    get => GetProperty<TextProperties>(ref _TextProperties, GetBackstageElement()?.TextProperties);
    set => UpdateField(ref _TextProperties, value);
  }

  private TextProperties? _TextProperties;

  /// <summary>
  ///   Collection of extension elements for additional data table customization.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDC.DataTable.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageElement()?.ExtensionList);
    set => UpdateField(ref _ExtensionList, value);
  }

  private IExtensionList? _ExtensionList;
}