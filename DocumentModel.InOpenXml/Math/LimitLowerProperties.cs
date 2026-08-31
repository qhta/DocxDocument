namespace DocumentModel.Math;

/// <summary>
///   Lower Limit Properties.
/// </summary>
[OpenXmlType(typeof(DXM.LimitLowerProperties))]
[DataContract]
[XmlRoot("LimitLowerProperties", Namespace = "DocumentModel.Math")]
public partial class LimitLowerProperties: ModelElement<DXM.LimitLowerProperties>
{
  /// <summary>
  ///   ControlProperties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.LimitLowerProperties.ControlProperties))]
  public ControlProperties? ControlProperties
  {
    get => _ControlProperties ??= (ControlProperties?)GetProperty<ControlProperties?>(GetBackstageElement()?.ControlProperties);
    set => UpdateField(ref _ControlProperties, value, nameof(ControlProperties));
  }

  private ControlProperties? _ControlProperties;
}