namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the ShapeProperties Class.
/// </summary>
/// <remarks>
/// Possible child DocumentModel classes:
/// <list type="bullet">
/// <item><description>DocumentModel.Drawings.BlipFill</description></item>
/// <item><description>DocumentModel.Drawings.CustomGeometry</description></item>
/// <item><description>DocumentModel.Drawings.EffectDag</description></item>
/// <item><description>DocumentModel.Drawings.EffectList</description></item>
/// <item><description>DocumentModel.Drawings.GradientFill</description></item>
/// <item><description>DocumentModel.Drawings.GroupFill</description></item>
/// <item><description>DocumentModel.Drawings.NoFill</description></item>
/// <item><description>DocumentModel.Drawings.PatternFill</description></item>
/// <item><description>DocumentModel.Drawings.PresetGeometry</description></item>
/// <item><description>DocumentModel.Drawings.Scene3DType</description></item>
/// <item><description>DocumentModel.Drawings.Shape3DType</description></item>
/// <item><description>DocumentModel.Drawings.SolidFill</description></item>
/// <item><description>DocumentModel.Drawings.Transform2D</description></item>
/// </list>
/// </remarks>
[OpenXmlType(typeof(DXO16DCD.ShapeProperties))]
[DataContract]
[XmlRoot("ShapeProperties", Namespace = "DocumentModel.Drawings.ChartDrawings")]
[ChildOf(typeof(Axis))]
[ChildOf(typeof(AxisTitle))]
[ChildOf(typeof(AxisUnitsLabel))]
[ChildOf(typeof(ChartSpace))]
[ChildOf(typeof(ChartTitle))]
[ChildOf(typeof(DataLabel))]
[ChildOf(typeof(DataLabels))]
[ChildOf(typeof(DataPoint))]
[ChildOf(typeof(FormatOverride))]
[ChildOf(typeof(Legend))]
[ChildOf(typeof(MajorGridlinesGridlines))]
[ChildOf(typeof(MinorGridlinesGridlines))]
[ChildOf(typeof(OpenXmlGridlinesElement))]
[ChildOf(typeof(PlotArea))]
[ChildOf(typeof(PlotSurface))]
[ChildOf(typeof(Series))]
public partial class ShapeProperties: ModelElement<DXO16DCD.ShapeProperties>
{
  /// <summary>
  /// Specifies the black white mode.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ShapeProperties.BlackWhiteMode))]
  public BlackWhiteMode? BlackWhiteMode
  {
    get => GetProperty(ref _BlackWhiteMode, GetBackstageObject()?.BlackWhiteMode);
    set => SetProperty(ref _BlackWhiteMode, value);
  }
  private BlackWhiteMode? _BlackWhiteMode;

  /// <summary>
  /// Specifies the transform2d.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ShapeProperties.Transform2D))]
  public Drawings.Transform2D? Transform2D
  {
    get => GetProperty(ref _Transform2D, GetBackstageObject()?.Transform2D);
    set => SetProperty(ref _Transform2D, value);
  }
  private Drawings.Transform2D? _Transform2D;

  /// <summary>
  /// Specifies the custom geometry.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.CustomGeometry))]
  public CustomGeometry? CustomGeometry
  {
    get => GetElement(ref _CustomGeometry, GetBackstageObject(), typeof(DXD.CustomGeometry));
    set => SetProperty(ref _CustomGeometry, value);
  }
  private CustomGeometry? _CustomGeometry;

  /// <summary>
  /// Specifies the preset geometry.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.PresetGeometry))]
  public PresetGeometry? PresetGeometry
  {
    get => GetElement(ref _PresetGeometry, GetBackstageObject(), typeof(DXD.PresetGeometry));
    set => SetProperty(ref _PresetGeometry, value);
  }
  private PresetGeometry? _PresetGeometry;

  /// <summary>
  /// Specifies the fill.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.BlipFill))]
  [OpenXmlElement(typeof(DXD.GradientFill))]
  [OpenXmlElement(typeof(DXD.GroupFill))]
  [OpenXmlElement(typeof(DXD.NoFill))]
  [OpenXmlElement(typeof(DXD.PatternFill))]
  [OpenXmlElement(typeof(DXD.SolidFill))]
  public Fill? Fill
  {
    get => GetElement(ref _Fill, GetBackstageObject(), 
      typeof(DXD.BlipFill),
      typeof(DXD.GradientFill),
      typeof(DXD.GroupFill),
      typeof(DXD.NoFill),
      typeof(DXD.PatternFill),
      typeof(DXD.SolidFill));
    set => SetProperty(ref _Fill, value);
  }
  private Fill? _Fill;

  /// <summary>
  /// Specifies the outline.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Outline))]
  public Outline? Outline
  {
    get => GetElement(ref _Outline, GetBackstageObject(), typeof(DXD.Outline));
    set => SetProperty(ref _Outline, value);
  }
  private Outline? _Outline;

  /// <summary>
  /// Specifies the effect list.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.EffectList))]
  public EffectList? EffectList
  {
    get => GetElement(ref _EffectList, GetBackstageObject(), typeof(DXD.EffectList));
    set => SetProperty(ref _EffectList, value);
  }
  private EffectList? _EffectList;

  /// <summary>
  /// Specifies the effect dag.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.EffectDag))]
  public EffectDag? EffectDag
  {
    get => GetElement(ref _EffectDag, GetBackstageObject(), typeof(DXD.EffectDag));
    set => SetProperty(ref _EffectDag, value);
  }
  private EffectDag? _EffectDag;

  /// <summary>
  /// Specifies the scene3d type.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Scene3DType))]
  public Scene3DType? Scene3DType
  {
    get => GetElement(ref _Scene3DType, GetBackstageObject(), typeof(DXD.Scene3DType));
    set => SetProperty(ref _Scene3DType, value);
  }
  private Scene3DType? _Scene3DType;

  /// <summary>
  /// Specifies the shape3d type.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Shape3DType))]
  public Shape3DType? Shape3DType
  {
    get => GetElement(ref _Shape3DType, GetBackstageObject(), typeof(DXD.Shape3DType));
    set => SetProperty(ref _Shape3DType, value);
  }
  private Shape3DType? _Shape3DType;

  /// <summary>
  /// Specifies the shape properties extension list.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ShapePropertiesExtensionList))]
  public ShapePropertiesExtensionList? ShapePropertiesExtensionList
  {
    get => GetElement(ref _ShapePropertiesExtensionList, GetBackstageObject(), typeof(DXD.ShapePropertiesExtensionList));
    set => SetProperty(ref _ShapePropertiesExtensionList, value);
  }
  private ShapePropertiesExtensionList? _ShapePropertiesExtensionList;
}

