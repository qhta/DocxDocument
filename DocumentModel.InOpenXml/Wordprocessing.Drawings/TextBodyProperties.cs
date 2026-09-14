using DocumentModel.Drawings;

namespace DocumentModel.Wordprocessing.Drawings;
/// <summary>
/// Represents the set of properties for a text body within a shape in a Wordprocessing document.
/// This class provides configuration for text layout, rotation, paragraph spacing, overflow behavior, insets, columns, anchoring, auto-fit, 3D settings, and extension data.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.ExtensionList</description></item>
/// <item><description>DocumentModel.Drawings.FlatText</description></item>
/// <item><description>DocumentModel.Drawings.NormalAutoFit</description></item>
/// <item><description>DocumentModel.Drawings.PresetTextWarp</description></item>
/// <item><description>DocumentModel.Drawings.Scene3DType</description></item>
/// <item><description>DocumentModel.Drawings.Shape3DType</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO10WDS.TextBodyProperties))]
[DataContract]
[XmlRoot("TextBodyProperties", Namespace = "DocumentModel.Wordprocessing.Drawings")]
[ChildOf(typeof(WordprocessingShape))]
public partial class TextBodyProperties : ModelElement<DXO10WDS.TextBodyProperties>
{
 /// <summary>
 /// The rotation angle applied to the text body, specified in degrees.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WDS.TextBodyProperties.Rotation))]
 public Int32? Rotation
 {
   get => GetProperty(ref _Rotation, GetBackstageObject()?.Rotation);
   set => SetProperty(ref _Rotation, value);
 }
 private Int32? _Rotation;

 /// <summary>
 /// Indicates whether paragraph spacing is used for the text body.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WDS.TextBodyProperties.UseParagraphSpacing))]
 public bool? UseParagraphSpacing
 {
   get => GetProperty(ref _UseParagraphSpacing, GetBackstageObject()?.UseParagraphSpacing);
   set => SetProperty(ref _UseParagraphSpacing, value);
 }
 private bool? _UseParagraphSpacing;

 /// <summary>
 /// Specifies the vertical overflow behavior for the text body, such as clipping or overflowing text.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WDS.TextBodyProperties.VerticalOverflow))]
 public TextVerticalOverflow? VerticalOverflow
 {
   get => GetProperty(ref _VerticalOverflow, GetBackstageObject()?.VerticalOverflow);
   set => SetProperty(ref _VerticalOverflow, value);
 }
 private TextVerticalOverflow? _VerticalOverflow;

 /// <summary>
 /// Specifies the horizontal overflow behavior for the text body, such as clipping or overflowing text.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WDS.TextBodyProperties.HorizontalOverflow))]
 public TextHorizontalOverflow? HorizontalOverflow
 {
   get => GetProperty(ref _HorizontalOverflow, GetBackstageObject()?.HorizontalOverflow);
   set => SetProperty(ref _HorizontalOverflow, value);
 }
 private TextHorizontalOverflow? _HorizontalOverflow;

 /// <summary>
 /// The vertical text orientation for the text body, such as horizontal, vertical, or stacked.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WDS.TextBodyProperties.Vertical))]
 public TextVertical? Vertical
 {
   get => GetProperty(ref _Vertical, GetBackstageObject()?.Vertical);
   set => SetProperty(ref _Vertical, value);
 }
 private TextVertical? _Vertical;

 /// <summary>
 /// The type of text wrapping applied to the text body, controlling how text flows within the shape.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WDS.TextBodyProperties.Wrap))]
 public DMD.TextWrapping? Wrap
 {
   get => GetProperty(ref _Wrap, GetBackstageObject()?.Wrap);
   set => SetProperty(ref _Wrap, value);
 }
 private DMD.TextWrapping? _Wrap;

 /// <summary>
 /// The left inset distance for the text body, specifying padding from the left edge.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WDS.TextBodyProperties.LeftInset))]
 public Int32? LeftInset
 {
   get => GetProperty(ref _LeftInset, GetBackstageObject()?.LeftInset);
   set => SetProperty(ref _LeftInset, value);
 }
 private Int32? _LeftInset;

 /// <summary>
 /// The top inset distance for the text body, specifying padding from the top edge.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WDS.TextBodyProperties.TopInset))]
 public Int32? TopInset
 {
   get => GetProperty(ref _TopInset, GetBackstageObject()?.TopInset);
   set => SetProperty(ref _TopInset, value);
 }
 private Int32? _TopInset;

 /// <summary>
 /// The right inset distance for the text body, specifying padding from the right edge.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WDS.TextBodyProperties.RightInset))]
 public Int32? RightInset
 {
   get => GetProperty(ref _RightInset, GetBackstageObject()?.RightInset);
   set => SetProperty(ref _RightInset, value);
 }
 private Int32? _RightInset;

 /// <summary>
 /// The bottom inset distance for the text body, specifying padding from the bottom edge.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WDS.TextBodyProperties.BottomInset))]
 public Int32? BottomInset
 {
   get => GetProperty(ref _BottomInset, GetBackstageObject()?.BottomInset);
   set => SetProperty(ref _BottomInset, value);
 }
 private Int32? _BottomInset;

 /// <summary>
 /// The number of columns used in the text body layout.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WDS.TextBodyProperties.ColumnCount))]
 public Int32? ColumnCount
 {
   get => GetProperty(ref _ColumnCount, GetBackstageObject()?.ColumnCount);
   set => SetProperty(ref _ColumnCount, value);
 }
 private Int32? _ColumnCount;

 /// <summary>
 /// The spacing between columns in the text body layout.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WDS.TextBodyProperties.ColumnSpacing))]
 public Int32? ColumnSpacing
 {
   get => GetProperty(ref _ColumnSpacing, GetBackstageObject()?.ColumnSpacing);
   set => SetProperty(ref _ColumnSpacing, value);
 }
 private Int32? _ColumnSpacing;

 /// <summary>
 /// Indicates whether columns are arranged right-to-left in the text body.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WDS.TextBodyProperties.RightToLeftColumns))]
 public bool? RightToLeftColumns
 {
   get => GetProperty(ref _RightToLeftColumns, GetBackstageObject()?.RightToLeftColumns);
   set => SetProperty(ref _RightToLeftColumns, value);
 }
 private bool? _RightToLeftColumns;

 /// <summary>
 /// Indicates whether the text body originates from WordArt formatting.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WDS.TextBodyProperties.FromWordArt))]
 public bool? FromWordArt
 {
   get => GetProperty(ref _FromWordArt, GetBackstageObject()?.FromWordArt);
   set => SetProperty(ref _FromWordArt, value);
 }
 private bool? _FromWordArt;

 /// <summary>
 /// The anchoring type for the text body, specifying how text is anchored within the shape.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WDS.TextBodyProperties.Anchor))]
 public TextAnchoring? Anchor
 {
   get => GetProperty(ref _Anchor, GetBackstageObject()?.Anchor);
   set => SetProperty(ref _Anchor, value);
 }
 private TextAnchoring? _Anchor;

 /// <summary>
 /// Indicates whether the anchor is centered within the text body.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WDS.TextBodyProperties.AnchorCenter))]
 public bool? AnchorCenter
 {
   get => GetProperty(ref _AnchorCenter, GetBackstageObject()?.AnchorCenter);
   set => SetProperty(ref _AnchorCenter, value);
 }
 private bool? _AnchorCenter;

 /// <summary>
 /// Indicates whether anti-aliasing is forced for the text body, improving text rendering quality.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WDS.TextBodyProperties.ForceAntiAlias))]
 public bool? ForceAntiAlias
 {
   get => GetProperty(ref _ForceAntiAlias, GetBackstageObject()?.ForceAntiAlias);
   set => SetProperty(ref _ForceAntiAlias, value);
 }
 private bool? _ForceAntiAlias;

 /// <summary>
 /// Indicates whether the text is rendered upright, regardless of rotation or orientation settings.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WDS.TextBodyProperties.UpRight))]
 public bool? UpRight
 {
   get => GetProperty(ref _UpRight, GetBackstageObject()?.UpRight);
   set => SetProperty(ref _UpRight, value);
 }
 private bool? _UpRight;

 /// <summary>
 /// Indicates whether compatible line spacing is used for the text body.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WDS.TextBodyProperties.CompatibleLineSpacing))]
 public bool? CompatibleLineSpacing
 {
   get => GetProperty(ref _CompatibleLineSpacing, GetBackstageObject()?.CompatibleLineSpacing);
   set => SetProperty(ref _CompatibleLineSpacing, value);
 }
 private bool? _CompatibleLineSpacing;

 /// <summary>
 /// Preset text wrapping settings for the text body, providing predefined wrap configurations.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.PresetTextWarp))]
 public PresetTextWarp? PresetTextWrap
 {
   get => GetElement<PresetTextWarp?, DXD.PresetTextWarp>(ref _PresetTextWrap, GetBackstageObject());
   set => SetProperty(ref _PresetTextWrap, value);
 }
 private PresetTextWarp? _PresetTextWrap;

 /// <summary>
 /// Indicates that no auto-fit is applied to the text body.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.NoAutoFit))]
 public bool? NoAutoFit
 {
   get => GetElement<bool?, DXD.NoAutoFit>(ref _NoAutoFit, GetBackstageObject());
   set => SetProperty(ref _NoAutoFit, value);
 }
 private bool? _NoAutoFit;

 /// <summary>
 /// Normal auto-fit settings for the text body, allowing text to resize automatically to fit within the shape.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.NormalAutoFit))]
 public NormalAutoFit? NormalAutoFit
 {
   get => GetElement<NormalAutoFit?, DXD.NormalAutoFit>(ref _NormalAutoFit, GetBackstageObject());
   set => SetProperty(ref _NormalAutoFit, value);
 }
 private NormalAutoFit? _NormalAutoFit;

 /// <summary>
 /// Indicates that shape auto-fit is applied to the text body, resizing the shape to fit the text.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.ShapeAutoFit))]
 public bool? ShapeAutoFit
 {
   get => GetElement<bool?, DXD.ShapeAutoFit>(ref _ShapeAutoFit, GetBackstageObject());
   set => SetProperty(ref _ShapeAutoFit, value);
 }
 private bool? _ShapeAutoFit;

 /// <summary>
 /// 3D scene settings for the text body, defining camera, lighting, and perspective.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.Scene3DType))]
 public Scene3DType? Scene3DType
 {
   get => GetElement<Scene3DType?, DXD.Scene3DType>(ref _Scene3DType, GetBackstageObject());
   set => SetProperty(ref _Scene3DType, value);
 }
 private Scene3DType? _Scene3DType;

 /// <summary>
 /// 3D shape settings for the text body, specifying extrusion, bevel, and contour properties.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.Shape3DType))]
 public Shape3DType? Shape3DType
 {
   get => GetElement<Shape3DType?, DXD.Shape3DType>(ref _Shape3DType, GetBackstageObject());
   set => SetProperty(ref _Shape3DType, value);
 }
 private Shape3DType? _Shape3DType;

 /// <summary>
 /// Flat text settings for the text body, controlling flat text rendering options.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.FlatText))]
 public FlatText? FlatText
 {
   get => GetElement<FlatText?, DXD.FlatText>(ref _FlatText, GetBackstageObject());
   set => SetProperty(ref _FlatText, value);
 }
 private FlatText? _FlatText;

 /// <summary>
 /// List of extensions for text body properties, allowing for additional metadata or custom features.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.ExtensionList))]
 public IExtensionList? ExtensionList
 {
   get => GetElement<IExtensionList?, DXD.ExtensionList>(ref _ExtensionList, GetBackstageObject());
   set => SetProperty(ref _ExtensionList, value);
 }
 private IExtensionList? _ExtensionList;
}
