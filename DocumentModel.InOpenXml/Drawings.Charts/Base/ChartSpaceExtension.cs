namespace DocumentModel.Drawings.Charts;
/// <summary>
///   Defines the ChartSpaceExtension Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.Charts.PivotOptions</description></item>
/// <item><description>DocumentModel.Drawings.Charts.SketchOptions</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDC.ChartSpaceExtension))]
[DataContract]
[XmlRoot("ChartSpaceExtension", Namespace = "DocumentModel.Drawings.Charts")]
[ChildOf(typeof(ChartSpaceExtensionList))]
public partial class ChartSpaceExtension : Extension<DXDC.ChartSpaceExtension>
{
  /// <summary>
  /// Options that configure the behavior and appearance of a pivot table.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10DC.PivotOptions))]
  public PivotOptions? PivotOptions
  {
    get => GetElement(ref _PivotOptions, GetBackstageObject(), typeof(DXO10DC.PivotOptions));
    set => SetProperty(ref _PivotOptions, value);
  }
  private PivotOptions? _PivotOptions;

  /// <summary>
  /// Options that configure the behavior and appearance of a sketch.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO10DC.SketchOptions))]
  public SketchOptions? SketchOptions
  {
    get => GetElement(ref _SketchOptions, GetBackstageObject(), typeof(DXO10DC.SketchOptions));
    set => SetProperty(ref _SketchOptions, value);
  }
  private SketchOptions? _SketchOptions;

  /// <summary>
  /// Options that configure the behavior and appearance of a pivot source.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXO13DC.PivotSource))]
  public PivotSource? PivotSource
  {
    get => GetElement(ref _PivotSource, GetBackstageObject(), typeof(DXO13DC.PivotSource));
    set => SetProperty(ref _PivotSource, value);
  }
  private PivotSource? _PivotSource;
}
