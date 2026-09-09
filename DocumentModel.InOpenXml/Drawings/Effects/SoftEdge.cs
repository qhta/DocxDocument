namespace DocumentModel.Drawings;
/// <summary>
///   Represents a soft edge effect, allowing adjustment of the edge radius for a drawing element.
/// </summary>
[OpenXmlType(typeof(DXD.SoftEdge))]
[DataContract]
[XmlRoot("SoftEdge", Namespace = "DocumentModel.Drawings")]
public partial class SoftEdge : ModelElement<DXD.SoftEdge>
{
 /// <summary>
 ///   Radius of the soft edge effect.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.SoftEdge.Radius))]
 public Int64? Radius
 {
   get => GetProperty(ref _Radius, GetBackstageElement()?.Radius);
   set => SetProperty(ref _Radius, value);
 }
 private Int64? _Radius;
}