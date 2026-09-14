namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the ValueColors Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.ValueColors))]
[DataContract]
[XmlRoot("ValueColors", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(Series))]
public partial class ValueColors: ModelElement<DXO16DCD.ValueColors>
{
  /// <summary>
  /// Specifies the min color solid color fill properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ValueColors.MinColorSolidColorFillProperties))]
  public SolidColorFillProperties? MinColorSolidColorFillProperties
  {
    get => GetProperty<SolidColorFillProperties>(ref _MinColorSolidColorFillProperties, GetBackstageObject()?.MinColorSolidColorFillProperties);
    set => SetProperty(ref _MinColorSolidColorFillProperties, value);
  }
  private SolidColorFillProperties? _MinColorSolidColorFillProperties;

  /// <summary>
  /// Specifies the mid color solid color fill properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ValueColors.MidColorSolidColorFillProperties))]
  public SolidColorFillProperties? MidColorSolidColorFillProperties
  {
    get => GetProperty<SolidColorFillProperties>(ref _MidColorSolidColorFillProperties, GetBackstageObject()?.MidColorSolidColorFillProperties);
    set => SetProperty(ref _MidColorSolidColorFillProperties, value);
  }
  private SolidColorFillProperties? _MidColorSolidColorFillProperties;

  /// <summary>
  /// Specifies the max color solid color fill properties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ValueColors.MaxColorSolidColorFillProperties))]
  public SolidColorFillProperties? MaxColorSolidColorFillProperties
  {
    get => GetProperty<SolidColorFillProperties>(ref _MaxColorSolidColorFillProperties, GetBackstageObject()?.MaxColorSolidColorFillProperties);
    set => SetProperty(ref _MaxColorSolidColorFillProperties, value);
  }
  private SolidColorFillProperties? _MaxColorSolidColorFillProperties;
}