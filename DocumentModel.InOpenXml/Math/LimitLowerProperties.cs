namespace DocumentModel.Math;

/// <summary>
///   Lower Limit Properties.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.ControlProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.LimitLowerProperties))]
[DataContract]
[XmlRoot("LimitLowerProperties", Namespace = "DocumentModel.Math")]
[ChildOf(typeof(LimitLower))]
public partial class LimitLowerProperties: ModelElement<DXM.LimitLowerProperties>
{
  /// <summary>
  ///   ControlProperties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.LimitLowerProperties.ControlProperties))]
  public ControlProperties? ControlProperties
  {
    get => GetProperty<ControlProperties>(ref _ControlProperties, GetBackstageObject()?.ControlProperties);
    set => SetProperty(ref _ControlProperties, value);
  }
  private ControlProperties? _ControlProperties;
}
