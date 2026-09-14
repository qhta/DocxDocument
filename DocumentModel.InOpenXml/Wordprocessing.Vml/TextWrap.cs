namespace DocumentModel.Wordprocessing.Vml;
/// <summary>
/// Defines text wrapping behavior for VML shapes in a Wordprocessing document.
/// This class specifies how text flows around shapes, including wrapping type, side, and positioning anchors.
/// </summary>
[OpenXmlType(typeof(DXVW.TextWrap))]
[DataContract]
[XmlRoot("TextWrap", Namespace = "DocumentModel.Wordprocessing.Vml")]
[ChildOf(typeof(DMD.GraphicData))]
[ChildOf(typeof(DMV.Arc))]
[ChildOf(typeof(DMV.Curve))]
[ChildOf(typeof(DMV.Group))]
[ChildOf(typeof(DMV.ImageFile))]
[ChildOf(typeof(DMV.Line))]
[ChildOf(typeof(DMV.Oval))]
[ChildOf(typeof(DMV.PolyLine))]
[ChildOf(typeof(DMV.Rectangle))]
[ChildOf(typeof(DMV.RoundRectangle))]
[ChildOf(typeof(DMV.Shape))]
[ChildOf(typeof(DMV.ShapeType))]
public partial class TextWrap : ModelElement<DXVW.TextWrap>
{
  /// <summary>
  /// The wrapping type applied to the shape, determining how text interacts with the object (e.g., square, tight, through).
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVW.TextWrap.Type))]
  public WrapType? Type
  {
    get => GetProperty(ref _Type, GetBackstageObject()?.Type);
    set => SetProperty(ref _Type, value);
  }
  private WrapType? _Type;

  /// <summary>
  /// The side of the shape where text wrapping occurs, specifying whether text wraps on both, left, or right sides.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVW.TextWrap.Side))]
  public WrapSideKind? Side
  {
    get => GetProperty(ref _Side, GetBackstageObject()?.Side);
    set => SetProperty(ref _Side, value);
  }
  private WrapSideKind? _Side;

  /// <summary>
  /// The horizontal positioning anchor for the wrapped shape, indicating the reference point for horizontal alignment.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVW.TextWrap.AnchorX))]
  public HorizontalAnchorType? AnchorX
  {
    get => GetProperty(ref _AnchorX, GetBackstageObject()?.AnchorX);
    set => SetProperty(ref _AnchorX, value);
  }
  private HorizontalAnchorType? _AnchorX;

  /// <summary>
  /// The vertical positioning anchor for the wrapped shape, indicating the reference point for vertical alignment.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXVW.TextWrap.AnchorY))]
  public VerticalAnchorType? AnchorY
  {
    get => GetProperty(ref _AnchorY, GetBackstageObject()?.AnchorY);
    set => SetProperty(ref _AnchorY, value);
  }
  private VerticalAnchorType? _AnchorY;
}