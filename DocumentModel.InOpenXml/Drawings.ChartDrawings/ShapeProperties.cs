namespace DocumentModel.Drawings.ChartDrawings;

/// <summary>
///   Defines the ShapeProperties Class.
/// </summary>
[OpenXmlType(typeof(DXO16DCD.ShapeProperties))]
[DataContract]
[XmlRoot("ShapeProperties", Namespace = "DocumentModel.Drawings.ChartDrawings")]
public partial class ShapeProperties: ModelElement<DXO16DCD.ShapeProperties>
{
  /// <summary>
  /// Specifies the black white mode.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ShapeProperties.BlackWhiteMode))]
  public BlackWhiteMode? BlackWhiteMode
  {
    get => GetProperty<BlackWhiteMode>(ref _BlackWhiteMode, GetBackstageElement()?.BlackWhiteMode);
    set => UpdateField(ref _BlackWhiteMode, value);
  }
  private BlackWhiteMode? _BlackWhiteMode;

  /// <summary>
  /// Specifies the transform2d.
  /// </summary>
  [DataMember]
  [OpenXmlProperty(nameof(DXO16DCD.ShapeProperties.Transform2D))]
  public Drawings.Transform2D? Transform2D
  {
    get => GetProperty<Drawings.Transform2D>(ref _Transform2D, GetBackstageElement()?.Transform2D);
    set => UpdateField(ref _Transform2D, value);
  }
  private Drawings.Transform2D? _Transform2D;

  /// <summary>
  /// Specifies the custom geometry.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.CustomGeometry))]
  public CustomGeometry? CustomGeometry
  {
    get => GetElement<CustomGeometry?, DXD.CustomGeometry>(ref _CustomGeometry, GetBackstageElement());
    set => UpdateField(ref _CustomGeometry, value);
  }
  private CustomGeometry? _CustomGeometry;

  /// <summary>
  /// Specifies the preset geometry.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.PresetGeometry))]
  public PresetGeometry? PresetGeometry
  {
    get => GetElement<PresetGeometry?, DXD.PresetGeometry>(ref _PresetGeometry, GetBackstageElement());
    set => UpdateField(ref _PresetGeometry, value);
  }
  private PresetGeometry? _PresetGeometry;

  /// <summary>
  /// Specifies the fill.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Fill))]
  public Fill? Fill
  {
    get => GetElement<Fill?, DXD.Fill>(ref _Fill, GetBackstageElement());
    set => UpdateField(ref _Fill, value);
  }
  private Fill? _Fill;

  /// <summary>
  /// Specifies the outline.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Outline))]
  public LineProperties? Outline
  {
    get => GetElement<LineProperties?, DXD.Outline>(ref _Outline, GetBackstageElement());
    set => UpdateField(ref _Outline, value);
  }
  private LineProperties? _Outline;

  /// <summary>
  /// Specifies the effect list.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.EffectList))]
  public EffectList? EffectList
  {
    get => GetElement<EffectList?, DXD.EffectList>(ref _EffectList, GetBackstageElement());
    set => UpdateField(ref _EffectList, value);
  }
  private EffectList? _EffectList;

  /// <summary>
  /// Specifies the effect dag.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.EffectDag))]
  public EffectDag? EffectDag
  {
    get => GetElement<EffectDag?, DXD.EffectDag>(ref _EffectDag, GetBackstageElement());
    set => UpdateField(ref _EffectDag, value);
  }
  private EffectDag? _EffectDag;

  /// <summary>
  /// Specifies the scene3d type.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Scene3DType))]
  public Scene3DType? Scene3DType
  {
    get => GetElement<Scene3DType?, DXD.Scene3DType>(ref _Scene3DType, GetBackstageElement());
    set => UpdateField(ref _Scene3DType, value);
  }
  private Scene3DType? _Scene3DType;

  /// <summary>
  /// Specifies the shape3d type.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.Shape3DType))]
  public Shape3DType? Shape3DType
  {
    get => GetElement<Shape3DType?, DXD.Shape3DType>(ref _Shape3DType, GetBackstageElement());
    set => UpdateField(ref _Shape3DType, value);
  }
  private Shape3DType? _Shape3DType;

  /// <summary>
  /// Specifies the shape properties extension list.
  /// </summary>
  [DataMember]
  [OpenXmlElement(typeof(DXD.ShapePropertiesExtensionList))]
  public ShapePropertiesExtensionList? ShapePropertiesExtensionList
  {
    get => GetElement<ShapePropertiesExtensionList?, DXD.ShapePropertiesExtensionList>(ref _ShapePropertiesExtensionList, GetBackstageElement());
    set => UpdateField(ref _ShapePropertiesExtensionList, value);
  }
  private ShapePropertiesExtensionList? _ShapePropertiesExtensionList;
}