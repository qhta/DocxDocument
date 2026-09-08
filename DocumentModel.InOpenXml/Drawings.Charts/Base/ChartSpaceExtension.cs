namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Defines the ChartSpaceExtension Class.
/// </summary>
[OpenXmlType(typeof(DXDC.ChartSpaceExtension))]
[DataContract]
[XmlRoot("ChartSpaceExtension", Namespace = "DocumentModel.Drawings.Charts")]
public partial class ChartSpaceExtension : Extension<DXDC.ChartSpaceExtension>
{
  /// <summary>
  /// Options that configure the behavior and appearance of a pivot table.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10DC.PivotOptions))]
  public PivotOptions? PivotOptions
  {
    get => GetElement<PivotOptions?, DXO10DC.PivotOptions>(ref _PivotOptions, GetBackstageElement());
    set => UpdateField(ref _PivotOptions, value);
  }
  private PivotOptions? _PivotOptions;

  /// <summary>
  /// Options that configure the behavior and appearance of a sketch.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10DC.SketchOptions))]
  public SketchOptions? SketchOptions
  {
    get => GetElement<SketchOptions?, DXO10DC.SketchOptions>(ref _SketchOptions, GetBackstageElement());
    set => UpdateField(ref _SketchOptions, value);
  }
  private SketchOptions? _SketchOptions;

  /// <summary>
  /// Options that configure the behavior and appearance of a pivot source.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO13DC.PivotSource))]
  public PivotSource? PivotSource
  {
    get => GetElement<PivotSource?, DXO13DC.PivotSource>(ref _PivotSource, GetBackstageElement());
    set => UpdateField(ref _PivotSource, value);
  }
  private PivotSource? _PivotSource;
}