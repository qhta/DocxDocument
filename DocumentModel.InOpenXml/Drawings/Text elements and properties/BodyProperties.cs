namespace DocumentModel.Drawings;
/// <summary>
/// Represents the properties of a text body in a drawing, including layout, overflow, wrapping, insets, columns, anchoring, and 3D effects.
/// </summary>
[OpenXmlType(typeof(DXD.BodyProperties))]
[DataContract]
[XmlRoot("BodyProperties", Namespace = "DocumentModel.Drawings")]
public partial class BodyProperties : ModelElement<DXD.BodyProperties>, IExtendableElement
{
 /// <summary>
 /// Rotation of the text body.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXD.BodyProperties.Rotation))]
 public Int32? Rotation
 {
   get => GetProperty(ref _Rotation, GetBackstageElement()?.Rotation);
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
   get => GetProperty(ref _UseParagraphSpacing, GetBackstageElement()?.UseParagraphSpacing);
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
   get => GetProperty(ref _VerticalOverflow, GetBackstageElement()?.VerticalOverflow);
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
   get => GetProperty(ref _HorizontalOverflow, GetBackstageElement()?.HorizontalOverflow);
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
   get => GetProperty(ref _Vertical, GetBackstageElement()?.Vertical);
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
   get => GetProperty(ref _Wrap, GetBackstageElement()?.Wrap);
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
   get => GetProperty(ref _LeftInset, GetBackstageElement()?.LeftInset);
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
   get => GetProperty(ref _TopInset, GetBackstageElement()?.TopInset);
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
   get => GetProperty(ref _RightInset, GetBackstageElement()?.RightInset);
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
   get => GetProperty(ref _BottomInset, GetBackstageElement()?.BottomInset);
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
   get => GetProperty(ref _ColumnCount, GetBackstageElement()?.ColumnCount);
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
   get => GetProperty(ref _ColumnSpacing, GetBackstageElement()?.ColumnSpacing);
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
   get => GetProperty(ref _RightToLeftColumns, GetBackstageElement()?.RightToLeftColumns);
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
   get => GetProperty(ref _FromWordArt, GetBackstageElement()?.FromWordArt);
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
   get => GetProperty(ref _Anchor, GetBackstageElement()?.Anchor);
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
   get => GetProperty(ref _AnchorCenter, GetBackstageElement()?.AnchorCenter);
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
   get => GetProperty(ref _ForceAntiAlias, GetBackstageElement()?.ForceAntiAlias);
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
   get => GetProperty(ref _UpRight, GetBackstageElement()?.UpRight);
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
   get => GetProperty(ref _CompatibleLineSpacing, GetBackstageElement()?.CompatibleLineSpacing);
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
   get => GetElement<PresetTextWarp?, DXD.PresetTextWarp>(ref _PresetTextWrap, GetBackstageElement());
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
   get => GetElement<bool?, DXD.NoAutoFit>(ref _NoAutoFit, GetBackstageElement());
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
   get => GetElement<NormalAutoFit?, DXD.NormalAutoFit>(ref _NormalAutoFit, GetBackstageElement());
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
   get => GetElement<bool?, DXD.ShapeAutoFit>(ref _ShapeAutoFit, GetBackstageElement());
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
   get => GetElement<Scene3DType?, DXD.Scene3DType>(ref _Scene3DType, GetBackstageElement());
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
   get => GetElement<Shape3DType?, DXD.Shape3DType>(ref _Shape3DType, GetBackstageElement());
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
   get => GetElement<FlatText?, DXD.FlatText>(ref _FlatText, GetBackstageElement());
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
   get => GetElement<ExtensionList?, DXD.ExtensionList>(ref _ExtensionList, GetBackstageElement());
   set => SetProperty(ref _ExtensionList, value);
 }
 private ExtensionList? _ExtensionList;
}