namespace DocumentModel.Drawings.ChartDrawing;

/// <summary>
/// Describes style settings for a shape in chart drawings, including references to line, fill, effect, and font formatting.
/// </summary>
[OpenXmlType(typeof(DXDCD.Style))]
[DataContract]
[XmlRoot("GroupStyle", Namespace = "DocumentModel.Drawings.ChartDrawing")]
public partial class Style: ModelElement<DXDCD.Style>
{
  /// <summary>
  /// Reference to the line formatting applied to the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.Style.LineReference))]
  public LineReference? LineReference
  {
    get => _LineReference ??= (LineReference?)GetProperty<LineReference?>(GetBackstageElement()?.LineReference);
    set => UpdateField(ref _LineReference, value, nameof(LineReference));
  }

  private LineReference? _LineReference;

  /// <summary>
  /// Reference to the fill formatting applied to the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.Style.FillReference))]
  public FillReference? FillReference
  {
    get => _FillReference ??= (FillReference?)GetProperty<FillReference?>(GetBackstageElement()?.FillReference);
    set => UpdateField(ref _FillReference, value, nameof(FillReference));
  }

  private FillReference? _FillReference;

  /// <summary>
  /// Reference to the effect formatting applied to the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.Style.EffectReference))]
  public EffectReference? EffectReference
  {
    get => _EffectReference ??= (EffectReference?)GetProperty<EffectReference?>(GetBackstageElement()?.EffectReference);
    set => UpdateField(ref _EffectReference, value, nameof(EffectReference));
  }

  private EffectReference? _EffectReference;

  /// <summary>
  /// Reference to the font formatting applied to the shape's text content.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDCD.Style.FontReference))]
  public FontReference? FontReference
  {
    get => _FontReference ??= (FontReference?)GetProperty<FontReference?>(GetBackstageElement()?.FontReference);
    set => UpdateField(ref _FontReference, value, nameof(FontReference));
  }

  private FontReference? _FontReference;
}