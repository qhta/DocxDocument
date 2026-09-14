namespace DocumentModel.Drawings;
/// <summary>
///   Represents a style for a shape, including references to line, fill, effect, and font formatting.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.EffectReference</description></item>
/// <item><description>DocumentModel.Drawings.FillReference</description></item>
/// <item><description>DocumentModel.Drawings.FontReference</description></item>
/// <item><description>DocumentModel.Drawings.LineReference</description></item>
/// </list>
/// </remarks>
[ChildOf(typeof(DefaultShapeDefinitionType))]
[ChildOf(typeof(LineDefault))]
[ChildOf(typeof(ShapeDefault))]
[ChildOf(typeof(TextDefault))]
public abstract partial class ShapeStyle<T> : ModelElement<T> where T : DX.OpenXmlElement
{
 /// <summary>
 ///   Reference to the line formatting for the shape.
 /// </summary>
 [DataMember]
  [OpenXmlProperty(nameof(DXD.ShapeStyle.LineReference))]
 public LineReference? LineReference
 {
   get => GetProperty(ref _LineReference, GetBackstageObject(),"LineReference");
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
   get => GetProperty(ref _FillReference, GetBackstageObject(),"FillReference");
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
   get => GetProperty(ref _EffectReference, GetBackstageObject(),"EffectReference");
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
   get => GetProperty(ref _FontReference, GetBackstageObject(),"FontReference");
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
[ChildOf(typeof(DefaultShapeDefinitionType))]
[ChildOf(typeof(LineDefault))]
[ChildOf(typeof(ShapeDefault))]
[ChildOf(typeof(TextDefault))]
public class ShapeStyle : ShapeStyle<DXD.ShapeStyle>
{
}
