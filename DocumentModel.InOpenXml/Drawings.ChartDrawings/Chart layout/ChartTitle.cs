using DocumentModel.Drawings.Charts;

namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Represents the title displayed for a chart with positioning and formatting options.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.ShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.Text</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.TxPrTextBody</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.ChartTitle))]
[DataContract]
[XmlRoot("ChartTitle", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(Chart))]
public partial class ChartTitle: ModelElement<DXO16DCD.ChartTitle>
{
  /// <summary>
  /// Specifies the pos.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ChartTitle.Pos))]
  public SidePos? Pos
  {
    get => GetProperty<SidePos>(ref _Pos, GetBackstageObject()?.Pos);
    set => SetProperty(ref _Pos, value);
  }
  private SidePos? _Pos;

  /// <summary>
  /// Specifies the align.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ChartTitle.Align))]
  public PosAlign? Align
  {
    get => GetProperty<PosAlign>(ref _Align, GetBackstageObject()?.Align);
    set => SetProperty(ref _Align, value);
  }
  private PosAlign? _Align;

  /// <summary>
  /// Specifies the overlay.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ChartTitle.Overlay))]
  public bool? Overlay
  {
    get => GetProperty<bool>(ref _Overlay, GetBackstageObject()?.Overlay);
    set => SetProperty(ref _Overlay, value);
  }
  private bool? _Overlay;

  /// <summary>
  /// Specifies the text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ChartTitle.Text))]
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
  [OpenXmlProperty(nameof(DXO16DCD.ChartTitle.ShapeProperties))]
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
  [OpenXmlProperty(nameof(DXO16DCD.ChartTitle.TxPrTextBody))]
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
  [OpenXmlProperty(nameof(DXO16DCD.ChartTitle.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetProperty<IExtensionList>(ref _ExtensionList, GetBackstageObject()?.ExtensionList);
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}
