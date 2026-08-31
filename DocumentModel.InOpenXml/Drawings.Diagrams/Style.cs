namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Shape GroupStyle.
/// </summary>
[OpenXmlType(typeof(DXDD.Style))]
[DataContract]
[XmlRoot("GroupStyle", Namespace = "DocumentModel.Drawings.Diagrams")]
public partial class Style: ModelElement<DXDD.Style>
{
  /// <summary>
  ///   LineReference.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Style.LineReference))]
  public LineReference? LineReference
  {
    get => _LineReference ??= (LineReference?)GetProperty<LineReference?>(GetBackstageElement()?.LineReference);
    set => UpdateField(ref _LineReference, value, nameof(LineReference));
  }

  private LineReference? _LineReference;

  /// <summary>
  ///   FillReference.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Style.FillReference))]
  public FillReference? FillReference
  {
    get => _FillReference ??= (FillReference?)GetProperty<FillReference?>(GetBackstageElement()?.FillReference);
    set => UpdateField(ref _FillReference, value, nameof(FillReference));
  }

  private FillReference? _FillReference;

  /// <summary>
  ///   EffectReference.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Style.EffectReference))]
  public EffectReference? EffectReference
  {
    get => _EffectReference ??= (EffectReference?)GetProperty<EffectReference?>(GetBackstageElement()?.EffectReference);
    set => UpdateField(ref _EffectReference, value, nameof(EffectReference));
  }

  private EffectReference? _EffectReference;

  /// <summary>
  ///   TextFormat Reference.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Style.FontReference))]
  public FontReference? FontReference
  {
    get => _FontReference ??= (FontReference?)GetProperty<FontReference?>(GetBackstageElement()?.FontReference);
    set => UpdateField(ref _FontReference, value, nameof(FontReference));
  }

  private FontReference? _FontReference;
}