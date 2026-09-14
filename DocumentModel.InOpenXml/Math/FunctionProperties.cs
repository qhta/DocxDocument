namespace DocumentModel.Math;

/// <summary>
///   This element specifies properties such as ctrlPr that can be stored on the function apply object func.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.ControlProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.FunctionProperties))]
[DataContract]
[XmlRoot("FunctionProperties", Namespace = "DocumentModel.Math")]
[ChildOf(typeof(Function))]
public partial class FunctionProperties: ModelElement<DXM.FunctionProperties>
{
  /// <summary>
  ///   ControlProperties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.FunctionProperties.ControlProperties))]
  public ControlProperties? ControlProperties
  {
    get => GetProperty<ControlProperties>(ref _ControlProperties, GetBackstageObject()?.ControlProperties);
    set => SetProperty(ref _ControlProperties, value);
  }
  private ControlProperties? _ControlProperties;
}
