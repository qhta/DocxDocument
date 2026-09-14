using DocumentModel.Drawings.Charts;

namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Represents the legend that identifies data series and categories in a chart visualization.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.ShapeProperties</description></item>
/// <item><description>DocumentModel.Drawings.ChartDrawings.TxPrTextBody</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.Legend))]
[DataContract]
[XmlRoot("Legend", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(Chart))]
public partial class Legend: ModelElement<DXO16DCD.Legend> //: ExtendableElement
{
  /// <summary>
  /// Specifies the pos.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Legend.Pos))]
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
  [OpenXmlProperty(nameof(DXO16DCD.Legend.Align))]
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
  [OpenXmlProperty(nameof(DXO16DCD.Legend.Overlay))]
  public bool? Overlay
  {
    get => GetProperty<bool>(ref _Overlay, GetBackstageObject()?.Overlay);
    set => SetProperty(ref _Overlay, value);
  }
  private bool? _Overlay;

  /// <summary>
  /// Specifies the shape properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Legend.ShapeProperties))]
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
  [OpenXmlProperty(nameof(DXO16DCD.Legend.TxPrTextBody))]
  public TxPrTextBody? TxPrTextBody
  {
    get => GetProperty<TxPrTextBody>(ref _TxPrTextBody, GetBackstageObject()?.TxPrTextBody);
    set => SetProperty(ref _TxPrTextBody, value);
  }
  private TxPrTextBody? _TxPrTextBody;
}
