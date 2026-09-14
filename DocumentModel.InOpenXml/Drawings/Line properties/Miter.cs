namespace DocumentModel.Drawings;
/// <summary>
///   Represents a miter line join, specifying the miter limit for the join.
/// </summary>
[OpenXmlType(typeof(DXD.Miter))]
[DataContract]
[XmlRoot("Miter", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(HiddenLineProperties))]
[ChildOf(typeof(LineProperties))]
public partial class Miter : ModelElement<DXD.Miter>
{
 /// <summary>
 ///   Miter join limit value.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.Miter.Limit))]
 public Int32? Limit
 {
   get => GetProperty(ref _Limit, GetBackstageObject()?.Limit);
   set => SetProperty(ref _Limit, value);
 }
 private Int32? _Limit;
}