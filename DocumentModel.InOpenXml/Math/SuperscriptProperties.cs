namespace DocumentModel.Math;
/// <summary>
///   This element specifies properties such as ctrlPr that can be stored on the Superscript object.
/// </summary>
[OpenXmlType(typeof(DXM.SuperscriptProperties))]
[DataContract]
[XmlRoot("SuperscriptProperties", Namespace = "DocumentModel.Math")]
public partial class SuperscriptProperties : ModelElement<DXM.SuperscriptProperties>
{
 /// <summary>
 ///   Specifies formatting of Superscript object argument.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXM.SuperscriptProperties.ControlProperties))]
 public ControlProperties? ControlProperties
 {
   get => GetProperty(ref _ControlProperties, GetBackstageElement()?.ControlProperties);
   set => SetProperty(ref _ControlProperties, value);
 }
 private ControlProperties? _ControlProperties;
}