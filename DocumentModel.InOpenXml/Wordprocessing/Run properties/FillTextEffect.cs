namespace DocumentModel.Wordprocessing.Drawings;

/// <summary>
/// Represents the fill text effect for a text run, providing options for no fill, solid color fill, or gradient fill.
/// This class enables advanced text fill formatting in WordprocessingML documents.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ChartDrawings.SolidColorFillProperties</description></item>
/// <item><description>DocumentModel.Drawings.GradientFillProperties</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.GradientFillProperties</description></item>
/// <item><description>DocumentModel.Wordprocessing.Drawings.SolidColorFillProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO10W.FillTextEffect))]
[DataContract]
[XmlRoot("FillTextEffect", Namespace = "DocumentModel.Wordprocessing.Drawings")]
[ChildOf(typeof(DMW.ParagraphMarkRunProperties))]
[ChildOf(typeof(DMW.PreviousParagraphMarkRunProperties))]
[ChildOf(typeof(DMW.PreviousRunProperties))]
[ChildOf(typeof(DMW.RunProperties))]
[ChildOf(typeof(DMW.TableStyleRunProperties))]
public partial class FillTextEffect: ModelElement<DXO10W.FillTextEffect>
{
  /// <summary>
  /// Indicates that no fill is applied to the text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.FillTextEffect.NoFillEmpty))]
  public bool? NoFillEmpty
  {
    get => GetProperty<bool>(ref _NoFillEmpty, GetBackstageObject()?.NoFillEmpty);
    set => SetProperty(ref _NoFillEmpty, value);
  }
  private bool? _NoFillEmpty;

  /// <summary>
  /// Solid color fill properties for the text, specifying a single color fill effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.FillTextEffect.SolidColorFillProperties))]
  public SolidColorFillProperties? SolidColorFillProperties
  {
    get => GetProperty<SolidColorFillProperties>(ref _SolidColorFillProperties, GetBackstageObject()?.SolidColorFillProperties);
    set => SetProperty(ref _SolidColorFillProperties, value);
  }
  private SolidColorFillProperties? _SolidColorFillProperties;

  /// <summary>
  /// Gradient fill properties for the text, specifying a gradient color fill effect.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO10W.FillTextEffect.GradientFillProperties))]
  public GradientFillProperties? GradientFillProperties
  {
    get => GetProperty<GradientFillProperties>(ref _GradientFillProperties, GetBackstageObject()?.GradientFillProperties);
    set => SetProperty(ref _GradientFillProperties, value);
  }
  private GradientFillProperties? _GradientFillProperties;
}
