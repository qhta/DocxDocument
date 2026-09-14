namespace DocumentModel.Drawings.Diagrams;

/// <summary>
///   Shape GroupStyle.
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
[OpenXmlType(typeof(DXDD.Style))]
[DataContract]
[XmlRoot("GroupStyle", Namespace = "DocumentModel.Drawings.Diagrams")]
[ChildOf(typeof(PropertySet))]
[ChildOf(typeof(StyleLabel))]
public partial class Style: ModelElement<DXDD.Style>
{
  /// <summary>
  ///   LineReference.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Style.LineReference))]
  public LineReference? LineReference
  {
    get => GetProperty<LineReference>(ref _LineReference, GetBackstageObject()?.LineReference);
    set => SetProperty(ref _LineReference, value);
  }
  private LineReference? _LineReference;

  /// <summary>
  ///   FillReference.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Style.FillReference))]
  public FillReference? FillReference
  {
    get => GetProperty<FillReference>(ref _FillReference, GetBackstageObject()?.FillReference);
    set => SetProperty(ref _FillReference, value);
  }
  private FillReference? _FillReference;

  /// <summary>
  ///   EffectReference.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Style.EffectReference))]
  public EffectReference? EffectReference
  {
    get => GetProperty<EffectReference>(ref _EffectReference, GetBackstageObject()?.EffectReference);
    set => SetProperty(ref _EffectReference, value);
  }
  private EffectReference? _EffectReference;

  /// <summary>
  ///   TextFormat Reference.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXDD.Style.FontReference))]
  public FontReference? FontReference
  {
    get => GetProperty<FontReference>(ref _FontReference, GetBackstageObject()?.FontReference);
    set => SetProperty(ref _FontReference, value);
  }
  private FontReference? _FontReference;
}
