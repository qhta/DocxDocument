namespace DocumentModel.Math;
/// <summary>
///   This element specifies the Pre-Sub-Superscript object, 
///   which consists of a base e and a subscript and superscript placed to the left of the base, as in {_1^2}A. 
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.ControlProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.PreSubSuperProperties))]
[DataContract]
[XmlRoot("PreSubSuperProperties", Namespace = "DocumentModel.Math")]
[ChildOf(typeof(PreSubSuper))]
public partial class PreSubSuperProperties : ModelElement<DXM.PreSubSuperProperties>
{
  /// <summary>
  ///   Specifies formatting of pre-sub-superscript object argument.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.PreSubSuperProperties.ControlProperties))]
  public ControlProperties? ControlProperties
  {
    get => GetProperty(ref _ControlProperties, GetBackstageObject()?.ControlProperties);
    set => SetProperty(ref _ControlProperties, value);
  }
  private ControlProperties? _ControlProperties;
}
