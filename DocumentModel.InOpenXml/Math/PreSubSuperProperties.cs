namespace DocumentModel.Math;
/// <summary>
///   This element specifies the Pre-Sub-Superscript object, 
///   which consists of a base e and a subscript and superscript placed to the left of the base, as in {_1^2}A. 
/// </summary>
[OpenXmlType(typeof(DXM.PreSubSuperProperties))]
[DataContract]
[XmlRoot("PreSubSuperProperties", Namespace = "DocumentModel.Math")]
public partial class PreSubSuperProperties : ModelElement<DXM.PreSubSuperProperties>
{
  /// <summary>
  ///   Specifies formatting of pre-sub-superscript object argument.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.PreSubSuperProperties.ControlProperties))]
  public ControlProperties? ControlProperties
  {
    get => GetProperty(ref _ControlProperties, GetBackstageElement()?.ControlProperties);
    set => UpdateField(ref _ControlProperties, value);
  }
  private ControlProperties? _ControlProperties;
}