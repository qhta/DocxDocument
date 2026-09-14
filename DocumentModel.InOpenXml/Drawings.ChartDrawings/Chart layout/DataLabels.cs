using DocumentModel.Drawings.Charts;

namespace DocumentModel.Drawings.ChartDrawings;
/// <summary>
///   Represents the collection of data labels and their default settings for a chart series or chart.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.DataLabel</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.DataLabelHidden</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.DataLabelVisibilities</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.NumberFormat</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.ShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.TxPrTextBody</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.DataLabels))]
[DataContract]
[XmlRoot("DataLabels", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(Series))]
public partial class DataLabels : ModelElementCollection<DataLabel, DXO16DCD.DataLabels, DXO16DCD.DataLabel>
{
  /// <summary>
  /// Specifies the pos.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.DataLabels.Pos))]
  public DataLabelPos? Pos
  {
    get => GetProperty(ref _Pos, GetBackstageObject()?.Pos);
    set => SetProperty(ref _Pos, value);
  }
  private DataLabelPos? _Pos;

  /// <summary>
  /// Specifies the number format.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.DataLabels.NumberFormat))]
  public NumberFormat? NumberFormat
  {
    get => GetProperty(ref _NumberFormat, GetBackstageObject()?.NumberFormat);
    set => SetProperty(ref _NumberFormat, value);
  }
  private NumberFormat? _NumberFormat;

  /// <summary>
  /// Specifies the shape properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.DataLabels.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => GetProperty(ref _ShapeProperties, GetBackstageObject()?.ShapeProperties);
    set => SetProperty(ref _ShapeProperties, value);
  }
  private ShapeProperties? _ShapeProperties;

  /// <summary>
  /// Specifies the tx pr text body.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.DataLabels.TxPrTextBody))]
  public TxPrTextBody? TxPrTextBody
  {
    get => GetProperty(ref _TxPrTextBody, GetBackstageObject()?.TxPrTextBody);
    set => SetProperty(ref _TxPrTextBody, value);
  }
  private TxPrTextBody? _TxPrTextBody;

  /// <summary>
  /// Specifies the data label visibilities.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.DataLabels.DataLabelVisibilities))]
  public DataLabelVisibilities? DataLabelVisibilities
  {
    get => GetProperty(ref _DataLabelVisibilities, GetBackstageObject()?.DataLabelVisibilities);
    set => SetProperty(ref _DataLabelVisibilities, value);
  }
  private DataLabelVisibilities? _DataLabelVisibilities;

  /// <summary>
  /// Specifies the separator.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.DataLabels.SeparatorXsdstring))]
  public string? Separator
  {
    get => GetProperty(ref _Separator, GetBackstageObject()?.SeparatorXsdstring);
    set => SetProperty(ref _Separator, value);
  }
  private string? _Separator;

  /// <summary>
  /// Specifies the hidden data labels.
  /// </summary>
  [OpenXmlElementCollection(typeof(DXO16DCD.DataLabelHidden))]
  public HiddenDataLabels? HiddenDataLabels
  {
    get => _HiddenDataLabels;
    set => SetProperty(ref _HiddenDataLabels, value);
  }
  private HiddenDataLabels? _HiddenDataLabels;

  /// <summary>
  /// Specifies the extension list.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetElement<IExtensionList?, DXO16DCD.ExtensionList>(ref _ExtensionList, GetBackstageObject());
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}
