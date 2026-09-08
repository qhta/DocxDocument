using DocumentModel.Drawings;

namespace DocumentModel.Wordprocessing.Drawings;
/// <summary>
/// Represents the set of properties for a text body within a shape in a Wordprocessing document.
/// This class provides configuration for text layout, rotation, paragraph spacing, overflow behavior, insets, columns, anchoring, auto-fit, 3D settings, and extension data.
/// </summary>
[OpenXmlType(typeof(DXO10WDS.TextBodyProperties))]
[DataContract]
[XmlRoot("TextBodyProperties", Namespace = "DocumentModel.Wordprocessing.Drawings")]
public partial class TextBodyProperties : ModelElement<DXO10WDS.TextBodyProperties>
{
 /// <summary>
 /// The rotation angle applied to the text body, specified in degrees.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WDS.TextBodyProperties.Rotation))]
 public Int32? Rotation { get => _Rotation; set => UpdateField(ref _Rotation, value); }
 private Int32? _Rotation;

 /// <summary>
 /// Indicates whether paragraph spacing is used for the text body.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WDS.TextBodyProperties.UseParagraphSpacing))]
 public bool? UseParagraphSpacing { get => _UseParagraphSpacing; set => UpdateField(ref _UseParagraphSpacing, value); }
 private bool? _UseParagraphSpacing;

 /// <summary>
 /// Specifies the vertical overflow behavior for the text body, such as clipping or overflowing text.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WDS.TextBodyProperties.VerticalOverflow))]
 public TextVerticalOverflow? VerticalOverflow { get => _VerticalOverflow; set => UpdateField(ref _VerticalOverflow, value); }
 private TextVerticalOverflow? _VerticalOverflow;

 /// <summary>
 /// Specifies the horizontal overflow behavior for the text body, such as clipping or overflowing text.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WDS.TextBodyProperties.HorizontalOverflow))]
 public TextHorizontalOverflow? HorizontalOverflow { get => _HorizontalOverflow; set => UpdateField(ref _HorizontalOverflow, value); }
 private TextHorizontalOverflow? _HorizontalOverflow;

 /// <summary>
 /// The vertical text orientation for the text body, such as horizontal, vertical, or stacked.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WDS.TextBodyProperties.Vertical))]
 public TextVertical? Vertical { get => _Vertical; set => UpdateField(ref _Vertical, value); }
 private TextVertical? _Vertical;

 /// <summary>
 /// The type of text wrapping applied to the text body, controlling how text flows within the shape.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WDS.TextBodyProperties.Wrap))]
 public TextWrapping? Wrap { get => _Wrap; set => UpdateField(ref _Wrap, value); }
 private TextWrapping? _Wrap;

 /// <summary>
 /// The left inset distance for the text body, specifying padding from the left edge.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WDS.TextBodyProperties.LeftInset))]
 public Int32? LeftInset { get => _LeftInset; set => UpdateField(ref _LeftInset, value); }
 private Int32? _LeftInset;

 /// <summary>
 /// The top inset distance for the text body, specifying padding from the top edge.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WDS.TextBodyProperties.TopInset))]
 public Int32? TopInset { get => _TopInset; set => UpdateField(ref _TopInset, value); }
 private Int32? _TopInset;

 /// <summary>
 /// The right inset distance for the text body, specifying padding from the right edge.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WDS.TextBodyProperties.RightInset))]
 public Int32? RightInset { get => _RightInset; set => UpdateField(ref _RightInset, value); }
 private Int32? _RightInset;

 /// <summary>
 /// The bottom inset distance for the text body, specifying padding from the bottom edge.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WDS.TextBodyProperties.BottomInset))]
 public Int32? BottomInset { get => _BottomInset; set => UpdateField(ref _BottomInset, value); }
 private Int32? _BottomInset;

 /// <summary>
 /// The number of columns used in the text body layout.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WDS.TextBodyProperties.ColumnCount))]
 public Int32? ColumnCount { get => _ColumnCount; set => UpdateField(ref _ColumnCount, value); }
 private Int32? _ColumnCount;

 /// <summary>
 /// The spacing between columns in the text body layout.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WDS.TextBodyProperties.ColumnSpacing))]
 public Int32? ColumnSpacing { get => _ColumnSpacing; set => UpdateField(ref _ColumnSpacing, value); }
 private Int32? _ColumnSpacing;

 /// <summary>
 /// Indicates whether columns are arranged right-to-left in the text body.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WDS.TextBodyProperties.RightToLeftColumns))]
 public bool? RightToLeftColumns { get => _RightToLeftColumns; set => UpdateField(ref _RightToLeftColumns, value); }
 private bool? _RightToLeftColumns;

 /// <summary>
 /// Indicates whether the text body originates from WordArt formatting.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WDS.TextBodyProperties.FromWordArt))]
 public bool? FromWordArt { get => _FromWordArt; set => UpdateField(ref _FromWordArt, value); }
 private bool? _FromWordArt;

 /// <summary>
 /// The anchoring type for the text body, specifying how text is anchored within the shape.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WDS.TextBodyProperties.Anchor))]
 public TextAnchoring? Anchor { get => _Anchor; set => UpdateField(ref _Anchor, value); }
 private TextAnchoring? _Anchor;

 /// <summary>
 /// Indicates whether the anchor is centered within the text body.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WDS.TextBodyProperties.AnchorCenter))]
 public bool? AnchorCenter { get => _AnchorCenter; set => UpdateField(ref _AnchorCenter, value); }
 private bool? _AnchorCenter;

 /// <summary>
 /// Indicates whether anti-aliasing is forced for the text body, improving text rendering quality.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WDS.TextBodyProperties.ForceAntiAlias))]
 public bool? ForceAntiAlias { get => _ForceAntiAlias; set => UpdateField(ref _ForceAntiAlias, value); }
 private bool? _ForceAntiAlias;

 /// <summary>
 /// Indicates whether the text is rendered upright, regardless of rotation or orientation settings.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WDS.TextBodyProperties.UpRight))]
 public bool? UpRight { get => _UpRight; set => UpdateField(ref _UpRight, value); }
 private bool? _UpRight;

 /// <summary>
 /// Indicates whether compatible line spacing is used for the text body.
 /// </summary>
 [DataMember]
 [OpenXmlProperty(nameof(DXO10WDS.TextBodyProperties.CompatibleLineSpacing))]
 public bool? CompatibleLineSpacing { get => _CompatibleLineSpacing; set => UpdateField(ref _CompatibleLineSpacing, value); }
 private bool? _CompatibleLineSpacing;

 /// <summary>
 /// Preset text wrapping settings for the text body, providing predefined wrap configurations.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.PresetTextWarp))]
 public PresetTextWarp? PresetTextWrap { get => _PresetTextWrap; set => UpdateField(ref _PresetTextWrap, value); }
 private PresetTextWarp? _PresetTextWrap;

 /// <summary>
 /// Indicates that no auto-fit is applied to the text body.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.NoAutoFit))]
 public bool? NoAutoFit { get => _NoAutoFit; set => UpdateField(ref _NoAutoFit, value); }
 private bool? _NoAutoFit;

 /// <summary>
 /// Normal auto-fit settings for the text body, allowing text to resize automatically to fit within the shape.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.NormalAutoFit))]
 public NormalAutoFit? NormalAutoFit { get => _NormalAutoFit; set => UpdateField(ref _NormalAutoFit, value); }
 private NormalAutoFit? _NormalAutoFit;

 /// <summary>
 /// Indicates that shape auto-fit is applied to the text body, resizing the shape to fit the text.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.ShapeAutoFit))]
 public bool? ShapeAutoFit { get => _ShapeAutoFit; set => UpdateField(ref _ShapeAutoFit, value); }
 private bool? _ShapeAutoFit;

 /// <summary>
 /// 3D scene settings for the text body, defining camera, lighting, and perspective.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.Scene3DType))]
 public Scene3DType? Scene3DType { get => _Scene3DType; set => UpdateField(ref _Scene3DType, value); }
 private Scene3DType? _Scene3DType;

 /// <summary>
 /// 3D shape settings for the text body, specifying extrusion, bevel, and contour properties.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.Shape3DType))]
 public Shape3DType? Shape3DType { get => _Shape3DType; set => UpdateField(ref _Shape3DType, value); }
 private Shape3DType? _Shape3DType;

 /// <summary>
 /// Flat text settings for the text body, controlling flat text rendering options.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.FlatText))]
 public FlatText? FlatText { get => _FlatText; set => UpdateField(ref _FlatText, value); }
 private FlatText? _FlatText;

 /// <summary>
 /// List of extensions for text body properties, allowing for additional metadata or custom features.
 /// </summary>
 [DataMember]
 [OpenXmlElement(typeof(DXD.ExtensionList))]
 public IExtensionList? ExtensionList { get => _ExtensionList; set => UpdateField(ref _ExtensionList, value); }
 private IExtensionList? _ExtensionList;
}