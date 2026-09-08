namespace DocumentModel.Drawings;
/// <summary>
///   Represents a reference to a line style, including style matrix index and color information in multiple color models.
/// </summary>
[OpenXmlType(typeof(DXD.LineReference))]
[DataContract]
[XmlRoot("LineReference", Namespace = "DocumentModel.Drawings")]
public partial class LineReference : ModelElement<DXD.LineReference>
{
 /// <summary>
 ///   Index into the style matrix for the line style.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.StyleMatrixReferenceType.Index))]
 public int? StyleMatrixIndex { get => _StyleMatrixIndex; set => UpdateField(ref _StyleMatrixIndex, value); }
 private int? _StyleMatrixIndex;

 /// <summary>
 ///   Distance color specified using the RGB color model with percentage values.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.ColorType))]
 public ColorType? Color { get => _Color; set => UpdateField(ref _Color, value); }
 private ColorType? _Color;

}