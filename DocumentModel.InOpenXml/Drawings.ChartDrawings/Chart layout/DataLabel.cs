using DocumentModel.Drawings.Charts;

namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Represents a label that displays information for a specific data point in a chart.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.DataLabelVisibilities</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.NumberFormat</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.ShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.TxPrTextBody</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.DataLabel))]
[DataContract]
[XmlRoot("DataLabel", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(DataLabels))]
public partial class DataLabel: ModelElement<DXO16DCD.DataLabel>
{
  /// <summary>
  /// Specifies the idx.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.DataLabel.Idx))]
  public UInt32? Idx
  {
    get => GetProperty<uint>(ref _Idx, GetBackstageObject()?.Idx);
    set => SetProperty(ref _Idx, value);
  }
  private UInt32? _Idx;

  /// <summary>
  /// Specifies the pos.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.DataLabel.Pos))]
  public DataLabelPos? Pos
  {
    get => GetProperty<DataLabelPos>(ref _Pos, GetBackstageObject()?.Pos);
    set => SetProperty(ref _Pos, value);
  }
  private DataLabelPos? _Pos;

  /// <summary>
  /// Specifies the number format.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.DataLabel.NumberFormat))]
  public NumberFormat? NumberFormat
  {
    get => GetProperty<NumberFormat>(ref _NumberFormat, GetBackstageObject()?.NumberFormat);
    set => SetProperty(ref _NumberFormat, value);
  }
  private NumberFormat? _NumberFormat;

  /// <summary>
  /// Specifies the shape properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.DataLabel.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => GetProperty<ShapeProperties>(ref _ShapeProperties, GetBackstageObject()?.ShapeProperties);
    set => SetProperty(ref _ShapeProperties, value);
  }
  private ShapeProperties? _ShapeProperties;

  /// <summary>
  /// Specifies the tx pr text body.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.DataLabel.TxPrTextBody))]
  public TxPrTextBody? TxPrTextBody
  {
    get => GetProperty<TxPrTextBody>(ref _TxPrTextBody, GetBackstageObject()?.TxPrTextBody);
    set => SetProperty(ref _TxPrTextBody, value);
  }
  private TxPrTextBody? _TxPrTextBody;

  /// <summary>
  /// Specifies the data label visibilities.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.DataLabel.DataLabelVisibilities))]
  public DataLabelVisibilities? DataLabelVisibilities
  {
    get => GetProperty<DataLabelVisibilities>(ref _DataLabelVisibilities, GetBackstageObject()?.DataLabelVisibilities);
    set => SetProperty(ref _DataLabelVisibilities, value);
  }
  private DataLabelVisibilities? _DataLabelVisibilities;

  /// <summary>
  /// Specifies the separator xsd string.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.DataLabel.SeparatorXsdstring))]
  public string? SeparatorXsdString
  {
    get => GetProperty(ref _SeparatorXsdString, GetBackstageObject()?.SeparatorXsdstring);
    set => SetProperty(ref _SeparatorXsdString, value);
  }
  private string? _SeparatorXsdString;

  /// <summary>
  /// Specifies the extension list.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.DataLabel.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}
