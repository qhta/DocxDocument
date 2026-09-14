namespace DocumentModel.Math;

/// <summary>
///   Upper Limit Properties.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.ControlProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.LimitUpperProperties))]
[DataContract]
[XmlRoot("LimitUpperProperties", Namespace = "DocumentModel.Math")]
[ChildOf(typeof(LimitUpper))]
public partial class LimitUpperProperties: ModelElement<DXM.LimitUpperProperties>
{
  /// <summary>
  ///   ControlProperties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.LimitUpperProperties.ControlProperties))]
  public ControlProperties? ControlProperties
  {
    get => GetProperty<ControlProperties>(ref _ControlProperties, GetBackstageObject()?.ControlProperties);
    set => SetProperty(ref _ControlProperties, value);
  }
  private ControlProperties? _ControlProperties;
}
