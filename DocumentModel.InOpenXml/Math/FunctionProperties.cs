namespace DocumentModel.Math;

/// <summary>
///   This element specifies properties such as ctrlPr that can be stored on the function apply object func.
/// </summary>
[OpenXmlType(typeof(DXM.FunctionProperties))]
[DataContract]
[XmlRoot("FunctionProperties", Namespace = "DocumentModel.Math")]
public partial class FunctionProperties: ModelElement<DXM.FunctionProperties>
{
  /// <summary>
  ///   ControlProperties.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.FunctionProperties.ControlProperties))]
  public ControlProperties? ControlProperties
  {
    get => _ControlProperties ??= (ControlProperties?)GetProperty<ControlProperties?>(GetBackstageElement()?.ControlProperties);
    set => UpdateField(ref _ControlProperties, value, nameof(ControlProperties));
  }

  private ControlProperties? _ControlProperties;
}