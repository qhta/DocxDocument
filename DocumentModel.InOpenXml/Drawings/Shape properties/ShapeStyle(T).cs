namespace DocumentModel.Drawings;
/// <summary>
///   Represents a style for a shape, including references to line, fill, effect, and font formatting.
/// </summary>
public abstract partial class ShapeStyle<T> : ModelElement<T> where T : DX.OpenXmlElement
{
 /// <summary>
 ///   Reference to the line formatting for the shape.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXD.ShapeStyle.LineReference))]
 public LineReference? LineReference
 {
   get => GetProperty(ref _LineReference, GetBackstageElement(),"LineReference");
   set => SetProperty(ref _LineReference, value);
 }
 private LineReference? _LineReference;

 /// <summary>
 ///   Reference to the fill formatting for the shape.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXD.ShapeStyle.FillReference))]
 public FillReference? FillReference
 {
   get => GetProperty(ref _FillReference, GetBackstageElement(),"FillReference");
   set => SetProperty(ref _FillReference, value);
 }
 private FillReference? _FillReference;

 /// <summary>
 ///   Reference to the effect formatting for the shape.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXD.ShapeStyle.EffectReference))]
 public EffectReference? EffectReference
 {
   get => GetProperty(ref _EffectReference, GetBackstageElement(),"EffectReference");
   set => SetProperty(ref _EffectReference, value);
 }
 private EffectReference? _EffectReference;

 /// <summary>
 ///   Reference to the font formatting for the shape.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXD.ShapeStyle.FontReference))]
 public FontReference? FontReference
 {
   get => GetProperty(ref _FontReference, GetBackstageElement(),"FontReference");
   set => SetProperty(ref _FontReference, value);
 }
 private FontReference? _FontReference;
}

/// <summary>
/// Specifies DXD.ShapeStyle mapping type.
/// </summary>
[OpenXmlType(typeof(DXD.ShapeStyle))]
[DataContract]
[XmlRoot("ShapeStyle", Namespace = "DocumentModel.Drawings")]
public class ShapeStyle : ShapeStyle<DXD.ShapeStyle>
{
}