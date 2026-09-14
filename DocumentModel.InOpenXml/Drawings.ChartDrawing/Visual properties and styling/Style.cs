namespace DocumentModel.Drawings.ChartDrawing;

/// <summary>
/// Describes style settings for a shape in chart drawings, including references to line, fill, effect, and font formatting.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.EffectReference</description></item>
/// <item><description>DocumentModel.Drawings.FillReference</description></item>
/// <item><description>DocumentModel.Drawings.FontReference</description></item>
/// <item><description>DocumentModel.Drawings.LineReference</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXDCD.Style))]
[DataContract]
[XmlRoot("GroupStyle", Namespace = "DocumentModel.Drawings.ChartDrawing")]
[ChildOf(typeof(ConnectionShape))]
[ChildOf(typeof(Picture))]
[ChildOf(typeof(Shape))]
public partial class Style: ModelElement<DXDCD.Style>
{
  /// <summary>
  /// Reference to the line formatting applied to the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.Style.LineReference))]
  public LineReference? LineReference
  {
    get => GetProperty<LineReference>(ref _LineReference, GetBackstageObject()?.LineReference);
    set => SetProperty(ref _LineReference, value);
  }
  private LineReference? _LineReference;

  /// <summary>
  /// Reference to the fill formatting applied to the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.Style.FillReference))]
  public FillReference? FillReference
  {
    get => GetProperty<FillReference>(ref _FillReference, GetBackstageObject()?.FillReference);
    set => SetProperty(ref _FillReference, value);
  }
  private FillReference? _FillReference;

  /// <summary>
  /// Reference to the effect formatting applied to the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.Style.EffectReference))]
  public EffectReference? EffectReference
  {
    get => GetProperty<EffectReference>(ref _EffectReference, GetBackstageObject()?.EffectReference);
    set => SetProperty(ref _EffectReference, value);
  }
  private EffectReference? _EffectReference;

  /// <summary>
  /// Reference to the font formatting applied to the shape's text content.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.Style.FontReference))]
  public FontReference? FontReference
  {
    get => GetProperty<FontReference>(ref _FontReference, GetBackstageObject()?.FontReference);
    set => SetProperty(ref _FontReference, value);
  }
  private FontReference? _FontReference;
}
