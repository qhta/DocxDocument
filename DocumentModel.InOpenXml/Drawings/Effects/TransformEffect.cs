namespace DocumentModel.Drawings;
/// <summary>
///   Represents a transform effect, allowing adjustment of scaling, skew, and shift for a drawing element.
/// </summary>
[OpenXmlType(typeof(DXD.TransformEffect))]
[DataContract]
[XmlRoot("TransformEffect", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(EffectContainer))]
[ChildOf(typeof(EffectContainerType))]
[ChildOf(typeof(EffectDag))]
public partial class TransformEffect : ModelElement<DXD.TransformEffect>
{
 /// <summary>
 ///   Horizontal scaling ratio.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.TransformEffect.HorizontalRatio))]
 public Int32? HorizontalRatio
 {
   get => GetProperty(ref _HorizontalRatio, GetBackstageObject()?.HorizontalRatio);
   set => SetProperty(ref _HorizontalRatio, value);
 }
 private Int32? _HorizontalRatio;

 /// <summary>
 ///   Vertical scaling ratio.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.TransformEffect.VerticalRatio))]
 public Int32? VerticalRatio
 {
   get => GetProperty(ref _VerticalRatio, GetBackstageObject()?.VerticalRatio);
   set => SetProperty(ref _VerticalRatio, value);
 }
 private Int32? _VerticalRatio;

 /// <summary>
 ///   Horizontal skew value.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.TransformEffect.HorizontalSkew))]
 public Int32? HorizontalSkew
 {
   get => GetProperty(ref _HorizontalSkew, GetBackstageObject()?.HorizontalSkew);
   set => SetProperty(ref _HorizontalSkew, value);
 }
 private Int32? _HorizontalSkew;

 /// <summary>
 ///   Vertical skew value.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.TransformEffect.VerticalSkew))]
 public Int32? VerticalSkew
 {
   get => GetProperty(ref _VerticalSkew, GetBackstageObject()?.VerticalSkew);
   set => SetProperty(ref _VerticalSkew, value);
 }
 private Int32? _VerticalSkew;

 /// <summary>
 ///   Horizontal shift value.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.TransformEffect.HorizontalShift))]
 public Int64? HorizontalShift
 {
   get => GetProperty(ref _HorizontalShift, GetBackstageObject()?.HorizontalShift);
   set => SetProperty(ref _HorizontalShift, value);
 }
 private Int64? _HorizontalShift;

 /// <summary>
 ///   Vertical shift value.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.TransformEffect.VerticalShift))]
 public Int64? VerticalShift
 {
   get => GetProperty(ref _VerticalShift, GetBackstageObject()?.VerticalShift);
   set => SetProperty(ref _VerticalShift, value);
 }
 private Int64? _VerticalShift;
}