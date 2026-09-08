namespace DocumentModel.Drawings;
/// <summary>
///   Represents a transform effect, allowing adjustment of scaling, skew, and shift for a drawing element.
/// </summary>
[OpenXmlType(typeof(DXD.TransformEffect))]
[DataContract]
[XmlRoot("TransformEffect", Namespace = "DocumentModel.Drawings")]
public partial class TransformEffect : ModelElement<DXD.TransformEffect>
{
 /// <summary>
 ///   Horizontal scaling ratio.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.TransformEffect.HorizontalRatio))]
 public Int32? HorizontalRatio
 {
   get => GetProperty(ref _HorizontalRatio, GetBackstageElement()?.HorizontalRatio);
   set => UpdateField(ref _HorizontalRatio, value);
 }
 private Int32? _HorizontalRatio;

 /// <summary>
 ///   Vertical scaling ratio.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.TransformEffect.VerticalRatio))]
 public Int32? VerticalRatio
 {
   get => GetProperty(ref _VerticalRatio, GetBackstageElement()?.VerticalRatio);
   set => UpdateField(ref _VerticalRatio, value);
 }
 private Int32? _VerticalRatio;

 /// <summary>
 ///   Horizontal skew value.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.TransformEffect.HorizontalSkew))]
 public Int32? HorizontalSkew
 {
   get => GetProperty(ref _HorizontalSkew, GetBackstageElement()?.HorizontalSkew);
   set => UpdateField(ref _HorizontalSkew, value);
 }
 private Int32? _HorizontalSkew;

 /// <summary>
 ///   Vertical skew value.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.TransformEffect.VerticalSkew))]
 public Int32? VerticalSkew
 {
   get => GetProperty(ref _VerticalSkew, GetBackstageElement()?.VerticalSkew);
   set => UpdateField(ref _VerticalSkew, value);
 }
 private Int32? _VerticalSkew;

 /// <summary>
 ///   Horizontal shift value.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.TransformEffect.HorizontalShift))]
 public Int64? HorizontalShift
 {
   get => GetProperty(ref _HorizontalShift, GetBackstageElement()?.HorizontalShift);
   set => UpdateField(ref _HorizontalShift, value);
 }
 private Int64? _HorizontalShift;

 /// <summary>
 ///   Vertical shift value.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.TransformEffect.VerticalShift))]
 public Int64? VerticalShift
 {
   get => GetProperty(ref _VerticalShift, GetBackstageElement()?.VerticalShift);
   set => UpdateField(ref _VerticalShift, value);
 }
 private Int64? _VerticalShift;
}