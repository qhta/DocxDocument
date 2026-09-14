namespace DocumentModel.Math;
/// <summary>
///   This element specifies properties of the Sub-Superscript object, including the alignment of scripts.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Math.ControlProperties</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXM.SubSuperscriptProperties))]
[DataContract]
[XmlRoot("SubSuperscriptProperties", Namespace = "DocumentModel.Math")]
[ChildOf(typeof(SubSuperscript))]
public partial class SubSuperscriptProperties : ModelElement<DXM.SubSuperscriptProperties>
{
  /// <summary>
  ///   This element specifies the alignment of scripts in the subscript/superscript function. 
  ///   When 1 or true, subscripts and superscripts are aligned to each other. 
  ///   When 0 or false, they are kerned to the shape of the base. 
  ///   If this element is omitted, scripts are not aligned. 
  ///   In other words, when the element is absent, the default is for the sub-superscript object 
  ///   to not align the superscript and subscript with each other
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.SubSuperscriptProperties.AlignScripts))]
  public bool? AlignScripts
  {
    get => GetProperty(ref _AlignScripts, GetBackstageObject()?.AlignScripts);
    set => SetProperty(ref _AlignScripts, value);
  }
  private bool? _AlignScripts;

  /// <summary>
  ///   Specifies formatting of SubSuperscript object argument.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXM.SubSuperscriptProperties.ControlProperties))]
  public ControlProperties? ControlProperties
  {
    get => GetProperty(ref _ControlProperties, GetBackstageObject()?.ControlProperties);
    set => SetProperty(ref _ControlProperties, value);
  }
  private ControlProperties? _ControlProperties;
}
