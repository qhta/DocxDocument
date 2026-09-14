namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Represents the label displayed for axis units in a chart.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.ShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.Text</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.TxPrTextBody</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.AxisUnitsLabel))]
[DataContract]
[XmlRoot("AxisUnitsLabel", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(AxisUnits))]
public partial class AxisUnitsLabel: ModelElement<DXO16DCD.AxisUnitsLabel>
{
  /// <summary>
  /// Specifies the text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.AxisUnitsLabel.Text))]
  public Text? Text
  {
    get => GetProperty<Text>(ref _Text, GetBackstageObject()?.Text);
    set => SetProperty(ref _Text, value);
  }
  private Text? _Text;

  /// <summary>
  /// Specifies the shape properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.AxisUnitsLabel.ShapeProperties))]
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
  [OpenXmlProperty(nameof(DXO16DCD.AxisUnitsLabel.TxPrTextBody))]
  public TxPrTextBody? TxPrTextBody
  {
    get => GetProperty<TxPrTextBody>(ref _TxPrTextBody, GetBackstageObject()?.TxPrTextBody);
    set => SetProperty(ref _TxPrTextBody, value);
  }
  private TxPrTextBody? _TxPrTextBody;

  /// <summary>
  /// Specifies the extension list.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.AxisUnitsLabel.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}
