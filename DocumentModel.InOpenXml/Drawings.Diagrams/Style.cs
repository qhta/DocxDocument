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
    get => GetProperty<LineReference>(ref _LineReference, GetBackstageElement()?.LineReference);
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
    get => GetProperty<FillReference>(ref _FillReference, GetBackstageElement()?.FillReference);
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
    get => GetProperty<EffectReference>(ref _EffectReference, GetBackstageElement()?.EffectReference);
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
    get => GetProperty<FontReference>(ref _FontReference, GetBackstageElement()?.FontReference);
    set => UpdateField(ref _FontReference, value, nameof(FontReference));
  }

  private FontReference? _FontReference;
}