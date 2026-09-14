namespace DocumentModel.Drawings;
/// <summary>
///   Indicates that text is not rendered in 3D scene.
/// </summary>
[OpenXmlType(typeof(DXD.FlatText))]
[DataContract]
[XmlRoot("FlatText", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(BodyProperties))]
[ChildOf(typeof(DMD.ChartsStyle.TextBodyProperties))]
[ChildOf(typeof(DMD.Diagrams.TextProperties))]
[ChildOf(typeof(DMWD.TextBodyProperties))]
public partial class FlatText : ModelElement<DXD.FlatText>
{
 /// <summary>
 ///   Z coordinate for positioning in 3D space.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXD.FlatText.Z))]
 public Int64? Z
 {
   get => GetProperty<Int64>(ref _Z, GetBackstageObject()?.Z);
   set => SetProperty(ref _Z, value);
 }
 private Int64? _Z;
}