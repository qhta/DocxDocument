namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Represents the title displayed for a chart axis.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.ShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.Text</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.TxPrTextBody</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.AxisTitle))]
[DataContract]
[XmlRoot("AxisTitle", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(Axis))]
public partial class AxisTitle: ModelElement<DXO16DCD.AxisTitle>
{
  /// <summary>
  /// Specifies the text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.AxisTitle.Text))]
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
  [OpenXmlProperty(nameof(DXO16DCD.AxisTitle.ShapeProperties))]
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
  [OpenXmlProperty(nameof(DXO16DCD.AxisTitle.TxPrTextBody))]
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
  [OpenXmlProperty(nameof(DXO16DCD.AxisTitle.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}
