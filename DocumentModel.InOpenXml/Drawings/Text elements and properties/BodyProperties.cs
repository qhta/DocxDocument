namespace DocumentModel.Drawings;
/// <summary>
/// Represents the properties of a text body in a drawing, including layout, overflow, wrapping, insets, columns, anchoring, and 3D effects.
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
[OpenXmlType(typeof(DXD.BodyProperties))]
[DataContract]
[XmlRoot("BodyProperties", Namespace = "DocumentModel.Drawings")]
[ChildOf(typeof(DMD.ChartDrawing.TextBody))]
[ChildOf(typeof(DMD.ChartDrawings.RichTextBody))]
[ChildOf(typeof(DMD.ChartDrawings.TextBodyType))]
[ChildOf(typeof(DMD.ChartDrawings.TxPrTextBody))]
[ChildOf(typeof(DMD.Charts.RichText))]
[ChildOf(typeof(DMD.Charts.TextBodyType))]
[ChildOf(typeof(DMD.Charts.TextProperties))]
[ChildOf(typeof(DefaultShapeDefinitionType))]
[ChildOf(typeof(DMD.Diagrams.TextBody))]
[ChildOf(typeof(LineDefault))]
[ChildOf(typeof(DMDO.TextBody))]
[ChildOf(typeof(ShapeDefault))]
[ChildOf(typeof(TextDefault))]
public partial class BodyProperties : ModelElement<DXD.BodyProperties>
{
 /// <summary>
 /// Rotation of the text body.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.BodyProperties.Rotation))]
 public Int32? Rotation
 {
   get => GetProperty(ref _Rotation, GetBackstageObject()?.Rotation);
   set => SetProperty(ref _Rotation, value);
 }
 private Int32? _Rotation;

 /// <summary>
 /// Gets or sets a value indicating whether paragraph spacing is used.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.BodyProperties.UseParagraphSpacing))]
 public bool? UseParagraphSpacing
 {
   get => GetProperty(ref _UseParagraphSpacing, GetBackstageObject()?.UseParagraphSpacing);
   set => SetProperty(ref _UseParagraphSpacing, value);
 }
 private bool? _UseParagraphSpacing;

 /// <summary>
 /// Vertical overflow behavior for text.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.BodyProperties.VerticalOverflow))]
 public TextVerticalOverflow? VerticalOverflow
 {
   get => GetProperty(ref _VerticalOverflow, GetBackstageObject()?.VerticalOverflow);
   set => SetProperty(ref _VerticalOverflow, value);
 }
 private TextVerticalOverflow? _VerticalOverflow;

 /// <summary>
 /// Horizontal overflow behavior for text.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.BodyProperties.HorizontalOverflow))]
 public TextHorizontalOverflow? HorizontalOverflow
 {
   get => GetProperty(ref _HorizontalOverflow, GetBackstageObject()?.HorizontalOverflow);
   set => SetProperty(ref _HorizontalOverflow, value);
 }
 private TextHorizontalOverflow? _HorizontalOverflow;

 /// <summary>
 /// Vertical text orientation.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.BodyProperties.Vertical))]
 public TextVertical? Vertical
 {
   get => GetProperty(ref _Vertical, GetBackstageObject()?.Vertical);
   set => SetProperty(ref _Vertical, value);
 }
 private TextVertical? _Vertical;

 /// <summary>
 /// Text wrapping type.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.BodyProperties.Wrap))]
 public DMD.TextWrapping? Wrap
 {
   get => GetProperty(ref _Wrap, GetBackstageObject()?.Wrap);
   set => SetProperty(ref _Wrap, value);
 }
 private DMD.TextWrapping? _Wrap;

 /// <summary>
 /// Left inset of the text body.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.BodyProperties.LeftInset))]
 public Int32? LeftInset
 {
   get => GetProperty(ref _LeftInset, GetBackstageObject()?.LeftInset);
   set => SetProperty(ref _LeftInset, value);
 }
 private Int32? _LeftInset;

 /// <summary>
 /// Top inset of the text body.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.BodyProperties.TopInset))]
 public Int32? TopInset
 {
   get => GetProperty(ref _TopInset, GetBackstageObject()?.TopInset);
   set => SetProperty(ref _TopInset, value);
 }
 private Int32? _TopInset;

 /// <summary>
 /// Right inset of the text body.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.BodyProperties.RightInset))]
 public Int32? RightInset
 {
   get => GetProperty(ref _RightInset, GetBackstageObject()?.RightInset);
   set => SetProperty(ref _RightInset, value);
 }
 private Int32? _RightInset;

 /// <summary>
 /// Bottom inset of the text body.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.BodyProperties.BottomInset))]
 public Int32? BottomInset
 {
   get => GetProperty(ref _BottomInset, GetBackstageObject()?.BottomInset);
   set => SetProperty(ref _BottomInset, value);
 }
 private Int32? _BottomInset;

 /// <summary>
 /// Number of columns in the text body.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.BodyProperties.ColumnCount))]
 public Int32? ColumnCount
 {
   get => GetProperty(ref _ColumnCount, GetBackstageObject()?.ColumnCount);
   set => SetProperty(ref _ColumnCount, value);
 }
 private Int32? _ColumnCount;

 /// <summary>
 /// Space between columns.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.BodyProperties.ColumnSpacing))]
 public Int32? ColumnSpacing
 {
   get => GetProperty(ref _ColumnSpacing, GetBackstageObject()?.ColumnSpacing);
   set => SetProperty(ref _ColumnSpacing, value);
 }
 private Int32? _ColumnSpacing;

 /// <summary>
 /// Gets or sets a value indicating whether columns are right-to-left.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.BodyProperties.RightToLeftColumns))]
 public bool? RightToLeftColumns
 {
   get => GetProperty(ref _RightToLeftColumns, GetBackstageObject()?.RightToLeftColumns);
   set => SetProperty(ref _RightToLeftColumns, value);
 }
 private bool? _RightToLeftColumns;

 /// <summary>
 /// Gets or sets a value indicating whether the text body is from WordArt.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.BodyProperties.FromWordArt))]
 public bool? FromWordArt
 {
   get => GetProperty(ref _FromWordArt, GetBackstageObject()?.FromWordArt);
   set => SetProperty(ref _FromWordArt, value);
 }
 private bool? _FromWordArt;

 /// <summary>
 /// Text anchor type.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.BodyProperties.Anchor))]
 public TextAnchoring? Anchor
 {
   get => GetProperty(ref _Anchor, GetBackstageObject()?.Anchor);
   set => SetProperty(ref _Anchor, value);
 }
 private TextAnchoring? _Anchor;

 /// <summary>
 /// Gets or sets a value indicating whether the anchor is centered.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.BodyProperties.AnchorCenter))]
 public bool? AnchorCenter
 {
   get => GetProperty(ref _AnchorCenter, GetBackstageObject()?.AnchorCenter);
   set => SetProperty(ref _AnchorCenter, value);
 }
 private bool? _AnchorCenter;

 /// <summary>
 /// Gets or sets a value indicating whether anti-aliasing is forced.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.BodyProperties.ForceAntiAlias))]
 public bool? ForceAntiAlias
 {
   get => GetProperty(ref _ForceAntiAlias, GetBackstageObject()?.ForceAntiAlias);
   set => SetProperty(ref _ForceAntiAlias, value);
 }
 private bool? _ForceAntiAlias;

 /// <summary>
 /// Gets or sets a value indicating whether the text is upright.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.BodyProperties.UpRight))]
 public bool? UpRight
 {
   get => GetProperty(ref _UpRight, GetBackstageObject()?.UpRight);
   set => SetProperty(ref _UpRight, value);
 }
 private bool? _UpRight;

 /// <summary>
 /// Gets or sets a value indicating whether compatible line spacing is used.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.BodyProperties.CompatibleLineSpacing))]
 public bool? CompatibleLineSpacing
 {
   get => GetProperty(ref _CompatibleLineSpacing, GetBackstageObject()?.CompatibleLineSpacing);
   set => SetProperty(ref _CompatibleLineSpacing, value);
 }
 private bool? _CompatibleLineSpacing;

 /// <summary>
 /// Preset text wrap type.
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
 /// Gets or sets a value indicating whether auto-fit is disabled.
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
 /// Normal auto-fit settings.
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
 /// Gets or sets a value indicating whether shape auto-fit is enabled.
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
 /// Gets or sets the 3D scene type for the text body.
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
 /// Gets or sets the 3D shape type for the text body.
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
 /// Flat text properties.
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
 /// List of extensions for additional properties.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.ExtensionList))]
 public ExtensionList? ExtensionList
 {
   get => GetElement<ExtensionList?, DXD.ExtensionList>(ref _ExtensionList, GetBackstageObject());
   set => SetProperty(ref _ExtensionList, value);
 }
 private ExtensionList? _ExtensionList;
}
