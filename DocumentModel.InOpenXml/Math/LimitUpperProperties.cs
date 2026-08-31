namespace DocumentModel.Math;

/// <summary>
///   Upper Limit Properties.
/// </summary>
[OpenXmlType(typeof(DXM.LimitUpperProperties))]
[DataContract]
[XmlRoot("LimitUpperProperties", Namespace = "DocumentModel.Math")]
public partial class LimitUpperProperties: ModelElement<DXM.LimitUpperProperties>
{
  /// <summary>
  ///   ControlProperties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.LimitUpperProperties.ControlProperties))]
  public ControlProperties? ControlProperties
  {
    get => _ControlProperties ??= (ControlProperties?)GetProperty<ControlProperties?>(GetBackstageElement()?.ControlProperties);
    set => UpdateField(ref _ControlProperties, value, nameof(ControlProperties));
  }

  private ControlProperties? _ControlProperties;
}