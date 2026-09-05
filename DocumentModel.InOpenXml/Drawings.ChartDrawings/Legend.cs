using DocumentModel.Drawings.Charts;

namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Represents the legend that identifies data series and categories in a chart visualization.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.Legend))]
[DataContract]
[XmlRoot("Legend", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class Legend: ModelElement<DXO16DCD.Legend> //: ExtendableElement
{
  /// <summary>
  /// Specifies the pos.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Legend.Pos))]
  public SidePos? Pos
  {
    get => GetValueProperty<SidePos>(ref _Pos, GetBackstageElement()?.Pos);
    set => UpdateField(ref _Pos, value);
  }

  private SidePos? _Pos;

  /// <summary>
  /// Specifies the align.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Legend.Align))]
  public PosAlign? Align
  {
    get => GetValueProperty<PosAlign>(ref _Align, GetBackstageElement()?.Align);
    set => UpdateField(ref _Align, value);
  }

  private PosAlign? _Align;

  /// <summary>
  /// Specifies the overlay.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Legend.Overlay))]
  public bool? Overlay
  {
    get => GetValueProperty<bool>(ref _Overlay, GetBackstageElement()?.Overlay);
    set => UpdateField(ref _Overlay, value);
  }

  private bool? _Overlay;

  /// <summary>
  /// Specifies the shape properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Legend.ShapeProperties))]
  public ShapeProperties? ShapeProperties
  {
    get => GetProperty<ShapeProperties>(ref _ShapeProperties, GetBackstageElement()?.ShapeProperties);
    set => UpdateField(ref _ShapeProperties, value);
  }

  private ShapeProperties? _ShapeProperties;

  /// <summary>
  /// Specifies the tx pr text body.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.Legend.TxPrTextBody))]
  public TxPrTextBody? TxPrTextBody
  {
    get => GetProperty<TxPrTextBody>(ref _TxPrTextBody, GetBackstageElement()?.TxPrTextBody);
    set => UpdateField(ref _TxPrTextBody, value);
  }

  private TxPrTextBody? _TxPrTextBody;
}