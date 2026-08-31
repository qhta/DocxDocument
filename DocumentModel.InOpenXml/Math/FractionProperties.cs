namespace DocumentModel.Math;

/// <summary>
///   Fraction Properties.
/// </summary>
[OpenXmlType(typeof(DXM.FractionProperties))]
[DataContract]
[XmlRoot("FractionProperties", Namespace = "DocumentModel.Math")]
public partial class FractionProperties: ModelElement<DXM.FractionProperties>
{
  /// <summary>
  ///   Fraction type.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.FractionProperties.FractionType))]
  public FractionType? FractionType
  {
    get => _FractionType ??= (FractionType?)GetProperty<FractionType?>(GetBackstageElement()?.FractionType);
    set => UpdateField(ref _FractionType, value, nameof(FractionType));
  }

  private FractionType? _FractionType;

  /// <summary>
  ///   ControlProperties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.FractionProperties.ControlProperties))]
  public ControlProperties? ControlProperties
  {
    get => _ControlProperties ??= (ControlProperties?)GetProperty<ControlProperties?>(GetBackstageElement()?.ControlProperties);
    set => UpdateField(ref _ControlProperties, value, nameof(ControlProperties));
  }

  private ControlProperties? _ControlProperties;
}