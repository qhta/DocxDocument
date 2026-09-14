namespace DocumentModel.Drawings.ChartsStyle;

/// <summary>
/// Describes the properties for formatting and layout of text bodies in chart elements, including rotation, overflow, insets, columns, anchoring, and 3D effects.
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
    get => GetProperty<int>(ref _Rotation, GetBackstageObject()?.Rotation);
    set => SetProperty(ref _Rotation, value);
  }
  private Int32? _Rotation;

  /// <summary>
  /// Indicates whether paragraph spacing is used between paragraphs.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextBodyProperties.UseParagraphSpacing))]
  public bool? UseParagraphSpacing
  {
    get => GetProperty<bool>(ref _UseParagraphSpacing, GetBackstageObject()?.UseParagraphSpacing);
    set => SetProperty(ref _UseParagraphSpacing, value);
  }
  private bool? _UseParagraphSpacing;

  /// <summary>
  /// Vertical overflow behavior for text that exceeds the text box height.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextBodyProperties.VerticalOverflow))]
  public TextVerticalOverflow? VerticalOverflow
  {
    get => GetProperty<TextVerticalOverflow>(ref _VerticalOverflow, GetBackstageObject()?.VerticalOverflow);
    set => SetProperty(ref _VerticalOverflow, value);
  }
  private TextVerticalOverflow? _VerticalOverflow;

  /// <summary>
  /// Horizontal overflow behavior for text that exceeds the text box width.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextBodyProperties.HorizontalOverflow))]
  public TextHorizontalOverflow? HorizontalOverflow
  {
    get => GetProperty<TextHorizontalOverflow>(ref _HorizontalOverflow, GetBackstageObject()?.HorizontalOverflow);
    set => SetProperty(ref _HorizontalOverflow, value);
  }
  private TextHorizontalOverflow? _HorizontalOverflow;

  /// <summary>
  /// Vertical text orientation setting.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextBodyProperties.Vertical))]
  public TextVertical? Vertical
  {
    get => GetProperty<TextVertical>(ref _Vertical, GetBackstageObject()?.Vertical);
    set => SetProperty(ref _Vertical, value);
  }
  private TextVertical? _Vertical;

  /// <summary>
  /// Wrapping type for text within the text body.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextBodyProperties.Wrap))]
  public DMD.TextWrapping? Wrap
  {
    get => GetProperty<DMD.TextWrapping>(ref _Wrap, GetBackstageObject()?.Wrap);
    set => SetProperty(ref _Wrap, value);
  }
  private DMD.TextWrapping? _Wrap;

  /// <summary>
  /// Left inset distance between the text and the text box edge.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextBodyProperties.LeftInset))]
  public Int32? LeftInset
  {
    get => GetProperty<int>(ref _LeftInset, GetBackstageObject()?.LeftInset);
    set => SetProperty(ref _LeftInset, value);
  }
  private Int32? _LeftInset;

  /// <summary>
  /// Top inset distance between the text and the text box edge.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextBodyProperties.TopInset))]
  public Int32? TopInset
  {
    get => GetProperty<int>(ref _TopInset, GetBackstageObject()?.TopInset);
    set => SetProperty(ref _TopInset, value);
  }
  private Int32? _TopInset;

  /// <summary>
  /// Right inset distance between the text and the text box edge.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextBodyProperties.RightInset))]
  public Int32? RightInset
  {
    get => GetProperty<int>(ref _RightInset, GetBackstageObject()?.RightInset);
    set => SetProperty(ref _RightInset, value);
  }
  private Int32? _RightInset;

  /// <summary>
  /// Bottom inset distance between the text and the text box edge.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextBodyProperties.BottomInset))]
  public Int32? BottomInset
  {
    get => GetProperty<int>(ref _BottomInset, GetBackstageObject()?.BottomInset);
    set => SetProperty(ref _BottomInset, value);
  }
  private Int32? _BottomInset;

  /// <summary>
  /// Number of columns in the text body.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextBodyProperties.ColumnCount))]
  public Int32? ColumnCount
  {
    get => GetProperty<int>(ref _ColumnCount, GetBackstageObject()?.ColumnCount);
    set => SetProperty(ref _ColumnCount, value);
  }
  private Int32? _ColumnCount;

  /// <summary>
  /// Space between columns in the text body.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextBodyProperties.ColumnSpacing))]
  public Int32? ColumnSpacing
  {
    get => GetProperty<int>(ref _ColumnSpacing, GetBackstageObject()?.ColumnSpacing);
    set => SetProperty(ref _ColumnSpacing, value);
  }
  private Int32? _ColumnSpacing;

  /// <summary>
  /// Indicates if columns are arranged right-to-left.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextBodyProperties.RightToLeftColumns))]
  public bool? RightToLeftColumns
  {
    get => GetProperty<bool>(ref _RightToLeftColumns, GetBackstageObject()?.RightToLeftColumns);
    set => SetProperty(ref _RightToLeftColumns, value);
  }
  private bool? _RightToLeftColumns;

  /// <summary>
  /// Indicates if the text body is derived from WordArt.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextBodyProperties.FromWordArt))]
  public bool? FromWordArt
  {
    get => GetProperty<bool>(ref _FromWordArt, GetBackstageObject()?.FromWordArt);
    set => SetProperty(ref _FromWordArt, value);
  }
  private bool? _FromWordArt;

  /// <summary>
  /// Anchoring type for the text body within the shape.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextBodyProperties.Anchor))]
  public TextAnchoring? Anchor
  {
    get => GetProperty<TextAnchoring>(ref _Anchor, GetBackstageObject()?.Anchor);
    set => SetProperty(ref _Anchor, value);
  }
  private TextAnchoring? _Anchor;

  /// <summary>
  /// Indicates if the anchor is centered within the text body.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextBodyProperties.AnchorCenter))]
  public bool? AnchorCenter
  {
    get => GetProperty<bool>(ref _AnchorCenter, GetBackstageObject()?.AnchorCenter);
    set => SetProperty(ref _AnchorCenter, value);
  }
  private bool? _AnchorCenter;

  /// <summary>
  /// Indicates if anti-aliasing is forced for the text.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextBodyProperties.ForceAntiAlias))]
  public bool? ForceAntiAlias
  {
    get => GetProperty<bool>(ref _ForceAntiAlias, GetBackstageObject()?.ForceAntiAlias);
    set => SetProperty(ref _ForceAntiAlias, value);
  }
  private bool? _ForceAntiAlias;

  /// <summary>
  /// Indicates if the text is rendered upright.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextBodyProperties.UpRight))]
  public bool? UpRight
  {
    get => GetProperty<bool>(ref _UpRight, GetBackstageObject()?.UpRight);
    set => SetProperty(ref _UpRight, value);
  }
  private bool? _UpRight;

  /// <summary>
  /// Indicates if compatible line spacing is used.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO13DCS.TextBodyProperties.CompatibleLineSpacing))]
  public bool? CompatibleLineSpacing
  {
    get => GetProperty<bool>(ref _CompatibleLineSpacing, GetBackstageObject()?.CompatibleLineSpacing);
    set => SetProperty(ref _CompatibleLineSpacing, value);
  }
  private bool? _CompatibleLineSpacing;

  /// <summary>
  /// Preset text shape wrapping option.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.PresetTextWarp))]
  public PresetTextWarp? PresetTextWrap
  {
    get => GetElement<PresetTextWarp, DXD.PresetTextWarp>(ref _PresetTextWrap, GetBackstageObject());
    set => SetProperty(ref _PresetTextWrap, value);
  }
  private PresetTextWarp? _PresetTextWrap;

  /// <summary>
  /// Indicates if auto-fit is disabled for the text body.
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
  /// Normal auto-fit settings for the text body.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.NormalAutoFit))]
  public NormalAutoFit? NormalAutoFit
  {
    get => GetElement<NormalAutoFit, DXD.NormalAutoFit>(ref _NormalAutoFit, GetBackstageObject());
    set => SetProperty(ref _NormalAutoFit, value);
  }
  private NormalAutoFit? _NormalAutoFit;

  /// <summary>
  /// Indicates if shape auto-fit is enabled for the text body.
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
  /// 3D scene type applied to the text body.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Scene3DType))]
  public Scene3DType? Scene3DType
  {
    get => GetElement<Scene3DType, DXD.Scene3DType>(ref _Scene3DType, GetBackstageObject());
    set => SetProperty(ref _Scene3DType, value);
  }
  private Scene3DType? _Scene3DType;

  /// <summary>
  /// 3D shape type applied to the text body.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Shape3DType))]
  public Shape3DType? Shape3DType
  {
    get => GetElement<Shape3DType, DXD.Shape3DType>(ref _Shape3DType, GetBackstageObject());
    set => SetProperty(ref _Shape3DType, value);
  }
  private Shape3DType? _Shape3DType;

  /// <summary>
  /// Flat text formatting for the text body.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.FlatText))]
  public FlatText? FlatText
  {
    get => GetElement<FlatText, DXD.FlatText>(ref _FlatText, GetBackstageObject());
    set => SetProperty(ref _FlatText, value);
  }
  private FlatText? _FlatText;

  /// <summary>
  /// Extension list for additional text body properties.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ExtensionList))]
  public IExtensionList? ExtensionList
  {
    get => GetElement<IExtensionList, DXD.ExtensionList>(ref _ExtensionList, GetBackstageObject());
    set => SetProperty(ref _ExtensionList, value);
  }
  private IExtensionList? _ExtensionList;
}
