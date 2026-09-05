namespace DocumentModel.Drawings.ChartsStyle;

/// <summary>
/// Describes the properties for formatting and layout of text bodies in chart elements, including rotation, overflow, insets, columns, anchoring, and 3D effects.
/// </summary>
[OpenXmlType(typeof(DXO13DCS.TextBodyProperties))]
[DataContract]
[XmlRoot("TextBodyProperties", Namespace = "DocumentModel.Drawings.ChartsStyle")]
public partial class TextBodyProperties: ModelElement<DXO13DCS.TextBodyProperties>
{
  /// <summary>
  /// Rotation angle applied to the text body.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextBodyProperties.Rotation))]
  public Int32? Rotation
  {
    get => GetValueProperty<int>(ref _Rotation, GetBackstageElement()?.Rotation);
    set => UpdateField(ref _Rotation, value);
  }

  private Int32? _Rotation;

  /// <summary>
  /// Indicates whether paragraph spacing is used between paragraphs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextBodyProperties.UseParagraphSpacing))]
  public bool? UseParagraphSpacing
  {
    get => GetValueProperty<bool>(ref _UseParagraphSpacing, GetBackstageElement()?.UseParagraphSpacing);
    set => UpdateField(ref _UseParagraphSpacing, value);
  }

  private bool? _UseParagraphSpacing;

  /// <summary>
  /// Vertical overflow behavior for text that exceeds the text box height.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextBodyProperties.VerticalOverflow))]
  public TextVerticalOverflow? VerticalOverflow
  {
    get => GetValueProperty<TextVerticalOverflow>(ref _VerticalOverflow, GetBackstageElement()?.VerticalOverflow);
    set => UpdateField(ref _VerticalOverflow, value);
  }

  private TextVerticalOverflow? _VerticalOverflow;

  /// <summary>
  /// Horizontal overflow behavior for text that exceeds the text box width.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextBodyProperties.HorizontalOverflow))]
  public TextHorizontalOverflow? HorizontalOverflow
  {
    get => GetValueProperty<TextHorizontalOverflow>(ref _HorizontalOverflow, GetBackstageElement()?.HorizontalOverflow);
    set => UpdateField(ref _HorizontalOverflow, value);
  }

  private TextHorizontalOverflow? _HorizontalOverflow;

  /// <summary>
  /// Vertical text orientation setting.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextBodyProperties.Vertical))]
  public TextVertical? Vertical
  {
    get => GetValueProperty<TextVertical>(ref _Vertical, GetBackstageElement()?.Vertical);
    set => UpdateField(ref _Vertical, value);
  }

  private TextVertical? _Vertical;

  /// <summary>
  /// Wrapping type for text within the text body.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextBodyProperties.Wrap))]
  public DMW.TextWrapping? Wrap
  {
    get => GetValueProperty<DMW.TextWrapping>(ref _Wrap, GetBackstageElement()?.Wrap);
    set => UpdateField(ref _Wrap, value);
  }

  private DMW.TextWrapping? _Wrap;

  /// <summary>
  /// Left inset distance between the text and the text box edge.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextBodyProperties.LeftInset))]
  public Int32? LeftInset
  {
    get => GetValueProperty<int>(ref _LeftInset, GetBackstageElement()?.LeftInset);
    set => UpdateField(ref _LeftInset, value);
  }

  private Int32? _LeftInset;

  /// <summary>
  /// Top inset distance between the text and the text box edge.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextBodyProperties.TopInset))]
  public Int32? TopInset
  {
    get => GetValueProperty<int>(ref _TopInset, GetBackstageElement()?.TopInset);
    set => UpdateField(ref _TopInset, value);
  }

  private Int32? _TopInset;

  /// <summary>
  /// Right inset distance between the text and the text box edge.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextBodyProperties.RightInset))]
  public Int32? RightInset
  {
    get => GetValueProperty<int>(ref _RightInset, GetBackstageElement()?.RightInset);
    set => UpdateField(ref _RightInset, value);
  }

  private Int32? _RightInset;

  /// <summary>
  /// Bottom inset distance between the text and the text box edge.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextBodyProperties.BottomInset))]
  public Int32? BottomInset
  {
    get => GetValueProperty<int>(ref _BottomInset, GetBackstageElement()?.BottomInset);
    set => UpdateField(ref _BottomInset, value);
  }

  private Int32? _BottomInset;

  /// <summary>
  /// Number of columns in the text body.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextBodyProperties.ColumnCount))]
  public Int32? ColumnCount
  {
    get => GetValueProperty<int>(ref _ColumnCount, GetBackstageElement()?.ColumnCount);
    set => UpdateField(ref _ColumnCount, value);
  }

  private Int32? _ColumnCount;

  /// <summary>
  /// Space between columns in the text body.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextBodyProperties.ColumnSpacing))]
  public Int32? ColumnSpacing
  {
    get => GetValueProperty<int>(ref _ColumnSpacing, GetBackstageElement()?.ColumnSpacing);
    set => UpdateField(ref _ColumnSpacing, value);
  }

  private Int32? _ColumnSpacing;

  /// <summary>
  /// Indicates if columns are arranged right-to-left.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextBodyProperties.RightToLeftColumns))]
  public bool? RightToLeftColumns
  {
    get => GetValueProperty<bool>(ref _RightToLeftColumns, GetBackstageElement()?.RightToLeftColumns);
    set => UpdateField(ref _RightToLeftColumns, value);
  }

  private bool? _RightToLeftColumns;

  /// <summary>
  /// Indicates if the text body is derived from WordArt.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextBodyProperties.FromWordArt))]
  public bool? FromWordArt
  {
    get => GetValueProperty<bool>(ref _FromWordArt, GetBackstageElement()?.FromWordArt);
    set => UpdateField(ref _FromWordArt, value);
  }

  private bool? _FromWordArt;

  /// <summary>
  /// Anchoring type for the text body within the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextBodyProperties.Anchor))]
  public TextAnchoring? Anchor
  {
    get => GetValueProperty<TextAnchoring>(ref _Anchor, GetBackstageElement()?.Anchor);
    set => UpdateField(ref _Anchor, value);
  }

  private TextAnchoring? _Anchor;

  /// <summary>
  /// Indicates if the anchor is centered within the text body.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextBodyProperties.AnchorCenter))]
  public bool? AnchorCenter
  {
    get => GetValueProperty<bool>(ref _AnchorCenter, GetBackstageElement()?.AnchorCenter);
    set => UpdateField(ref _AnchorCenter, value);
  }

  private bool? _AnchorCenter;

  /// <summary>
  /// Indicates if anti-aliasing is forced for the text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextBodyProperties.ForceAntiAlias))]
  public bool? ForceAntiAlias
  {
    get => GetValueProperty<bool>(ref _ForceAntiAlias, GetBackstageElement()?.ForceAntiAlias);
    set => UpdateField(ref _ForceAntiAlias, value);
  }

  private bool? _ForceAntiAlias;

  /// <summary>
  /// Indicates if the text is rendered upright.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextBodyProperties.UpRight))]
  public bool? UpRight
  {
    get => GetValueProperty<bool>(ref _UpRight, GetBackstageElement()?.UpRight);
    set => UpdateField(ref _UpRight, value);
  }

  private bool? _UpRight;

  /// <summary>
  /// Indicates if compatible line spacing is used.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextBodyProperties.CompatibleLineSpacing))]
  public bool? CompatibleLineSpacing
  {
    get => GetValueProperty<bool>(ref _CompatibleLineSpacing, GetBackstageElement()?.CompatibleLineSpacing);
    set => UpdateField(ref _CompatibleLineSpacing, value);
  }

  private bool? _CompatibleLineSpacing;

  /// <summary>
  /// Preset text shape wrapping option.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.PresetTextWarp))]
  public PresetTextWrap? PresetTextWrap
  {
    get => GetElement<PresetTextWrap, DXD.PresetTextWarp>(ref _PresetTextWrap, GetBackstageElement());
    set => UpdateField(ref _PresetTextWrap, value);
  }

  private PresetTextWrap? _PresetTextWrap;

  /// <summary>
  /// Indicates if auto-fit is disabled for the text body.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.NoAutoFit))]
  public bool? NoAutoFit
  {
    get => GetElement<bool?, DXD.NoAutoFit>(ref _NoAutoFit, GetBackstageElement());
    set => UpdateField(ref _NoAutoFit, value);
  }

  private bool? _NoAutoFit;

  /// <summary>
  /// Normal auto-fit settings for the text body.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.NormalAutoFit))]
  public NormalAutoFit? NormalAutoFit
  {
    get => GetElement<NormalAutoFit, DXD.NormalAutoFit>(ref _NormalAutoFit, GetBackstageElement());
    set => UpdateField(ref _NormalAutoFit, value);
  }

  private NormalAutoFit? _NormalAutoFit;

  /// <summary>
  /// Indicates if shape auto-fit is enabled for the text body.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ShapeAutoFit))]
  public bool? ShapeAutoFit
  {
    get => GetElement<bool?, DXD.ShapeAutoFit>(ref _ShapeAutoFit, GetBackstageElement());
    set => UpdateField(ref _ShapeAutoFit, value);
  }

  private bool? _ShapeAutoFit;

  /// <summary>
  /// 3D scene type applied to the text body.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Scene3DType))]
  public Scene3DType? Scene3DType
  {
    get => GetElement<Scene3DType, DXD.Scene3DType>(ref _Scene3DType, GetBackstageElement());
    set => UpdateField(ref _Scene3DType, value);
  }

  private Scene3DType? _Scene3DType;

  /// <summary>
  /// 3D shape type applied to the text body.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Shape3DType))]
  public Shape3DType? Shape3DType
  {
    get => GetElement<Shape3DType, DXD.Shape3DType>(ref _Shape3DType, GetBackstageElement());
    set => UpdateField(ref _Shape3DType, value);
  }

  private Shape3DType? _Shape3DType;

  /// <summary>
  /// Flat text formatting for the text body.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.FlatText))]
  public FlatText? FlatText
  {
    get => GetElement<FlatText, DXD.FlatText>(ref _FlatText, GetBackstageElement());
    set => UpdateField(ref _FlatText, value);
  }

  private FlatText? _FlatText;

  /// <summary>
  /// Extension list for additional text body properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetElement<IExtensionList, DXD.ExtensionList>(ref _ExtensionList, GetBackstageElement());
    set => UpdateField(ref _ExtensionList, value);
  }

  private IExtensionList? _ExtensionList;
}