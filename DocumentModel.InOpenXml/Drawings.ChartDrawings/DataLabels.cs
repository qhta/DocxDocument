using DocumentModel.Drawings.Charts;

namespace DocumentModel.Drawings.ChartDrawings;
/// <summary>
///   Represents the collection of data labels and their default settings for a chart series or chart.
/// </summary>
/// <remarks>
///   This class defines the data labels configuration that applies
///   to a series or entire chart, providing both default formatting settings and individual label definitions.
///   The DataLabels class serves as a container that establishes default properties (position, number formatting,
///   styling, text formatting, visibility, and separator) that apply to all labels in the series unless overridden
///   by individual <see cref = "DataLabel"/> definitions. This hierarchical approach enables efficient label management
///   where common formatting is defined once at the series level, while specific data points can have customized
///   labels through the <see cref = "Items"/> collection or suppressed labels through the <see cref = "HiddenDataLabels"/>
///   collection. This structure supports various labeling strategies: showing labels for all data points with uniform
///   formatting, showing labels for select data points with custom formatting, or any combination thereof. The default
///   settings reduce redundancy and simplify label management for charts with many data points, while the individual
///   label collections provide flexibility for emphasizing or suppressing specific values.
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.DataLabels))]
[DataContract]
[XmlRoot("DataLabels", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class DataLabels : ModelElementCollection<DataLabel, DXO16DCD.DataLabels, DXO16DCD.DataLabel>
{
  /// <summary>
  /// Specifies the pos.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.DataLabels.Pos))]
  public DataLabelPos? Pos
  {
    get => GetProperty(ref _Pos, GetBackstageElement()?.Pos);
    set => UpdateField(ref _Pos, value);
  }
  private DataLabelPos? _Pos;

  /// <summary>
  /// Specifies the number format.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.DataLabels.NumberFormat))]
  public NumberFormat? NumberFormat
  {
    get => GetProperty(ref _NumberFormat, GetBackstageElement()?.NumberFormat);
    set => UpdateField(ref _NumberFormat, value);
  }
  private NumberFormat? _NumberFormat;

  /// <summary>
  /// Specifies the shape properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.DataLabels.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => GetProperty(ref _ShapeProperties, GetBackstageElement()?.ShapeProperties);
    set => UpdateField(ref _ShapeProperties, value);
  }
  private ShapeProperties? _ShapeProperties;

  /// <summary>
  /// Specifies the tx pr text body.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.DataLabels.TxPrTextBody))]
  public TxPrTextBody? TxPrTextBody
  {
    get => GetProperty(ref _TxPrTextBody, GetBackstageElement()?.TxPrTextBody);
    set => UpdateField(ref _TxPrTextBody, value);
  }
  private TxPrTextBody? _TxPrTextBody;

  /// <summary>
  /// Specifies the data label visibilities.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.DataLabels.DataLabelVisibilities))]
  public DataLabelVisibilities? DataLabelVisibilities
  {
    get => GetProperty(ref _DataLabelVisibilities, GetBackstageElement()?.DataLabelVisibilities);
    set => UpdateField(ref _DataLabelVisibilities, value);
  }
  private DataLabelVisibilities? _DataLabelVisibilities;

  /// <summary>
  /// Specifies the separator.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.DataLabels.SeparatorXsdstring))]
  public string? Separator
  {
    get => GetProperty(ref _Separator, GetBackstageElement()?.SeparatorXsdstring);
    set => UpdateField(ref _Separator, value);
  }
  private string? _Separator;

  /// <summary>
  /// Specifies the hidden data labels.
  /// </summary>
  [OpenXmlElementCollection(typeof(DXO16DCD.DataLabelHidden))]
  public HiddenDataLabels? HiddenDataLabels
  {
    get => _HiddenDataLabels;
    set => UpdateField(ref _HiddenDataLabels, value);
  }
  private HiddenDataLabels? _HiddenDataLabels;

  /// <summary>
  /// Specifies the extension list.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO16DCD.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetElement<IExtensionList?, DXO16DCD.ExtensionList>(ref _ExtensionList, GetBackstageElement());
    set => UpdateField(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}