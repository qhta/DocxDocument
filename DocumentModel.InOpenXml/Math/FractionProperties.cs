namespace DocumentModel.Math;

/// <summary>
///   Fraction Properties.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.ControlProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.FractionProperties))]
[DataContract]
[XmlRoot("FractionProperties", Namespace = "DocumentModel.Math")]
[ChildOf(typeof(Fraction))]
public partial class FractionProperties: ModelElement<DXM.FractionProperties>
{
  /// <summary>
  ///   Fraction type.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.FractionProperties.FractionType))]
  public FractionType? FractionType
  {
    get => GetProperty<FractionType>(ref _FractionType, GetBackstageObject()?.FractionType);
    set => SetProperty(ref _FractionType, value);
  }
  private FractionType? _FractionType;

  /// <summary>
  ///   ControlProperties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.FractionProperties.ControlProperties))]
  public ControlProperties? ControlProperties
  {
    get => GetProperty<ControlProperties>(ref _ControlProperties, GetBackstageObject()?.ControlProperties);
    set => SetProperty(ref _ControlProperties, value);
  }
  private ControlProperties? _ControlProperties;
}
